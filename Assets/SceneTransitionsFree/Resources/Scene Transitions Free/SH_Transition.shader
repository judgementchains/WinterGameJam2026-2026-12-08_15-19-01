// Covers the rect with _Color as _Progress goes 0 -> 1, in the pattern picked by _Style. Every pixel
// gets a threshold v in 0..1 and is covered once progress passes it; the thresholds beside it tell
// which way the cover's rim faces, for its bevel. A UI shader: on a RawImage, or through Graphics.Blit.
Shader "Scene Transitions Free/Transition"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Progress ("Progress", Range(0, 1)) = 0
        // 0 fade, 1 dither, 2 wipe, 3 diamonds, 4 circles, 5 iris, 6 clock, 7 blinds, 8 checker, 9 noise,
        // 10 spiral, 11 curtain, 12 zigzag, 13 shards, 14 bars, 15 hexagons, 16 tiles, 17 mask, 18 triangles,
        // 19 waves, 20 rays, 21 box, 22 interlace, 23 rings, 24 bubbles, 25 pinwheel
        [IntRange] _Style ("Style", Range(0, 25)) = 0
        _Color ("Color", Color) = (0, 0, 0, 1)
        _Softness ("Softness", Range(0, 0.5)) = 0.04
        // Direction of travel in degrees: 0 = left to right, 90 = bottom to top.
        _Angle ("Angle", Range(-180, 180)) = 0
        // Pattern cells across the rect's height.
        _Cells ("Cells", Range(1, 64)) = 10
        // Where iris, clock, spiral, rays, box, rings and pinwheel close to, in UV (y up).
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
        // Runs the pattern backwards: iris opens, curtain splits, wipe starts at the other side.
        [ToggleUI] _Flip ("Flip", Float) = 0
        // Snaps the pattern to blocks of this many screen pixels, for pixel-art games. 0 = smooth.
        [IntRange] _PixelSize ("Pixel Size", Range(0, 32)) = 0
        _Seed ("Seed", Float) = 0
        // Greyscale rule image for the mask style: black covers first, white last.
        [NoScaleOffset] _Mask ("Mask", 2D) = "white" {}
        // The cover's leading edge lit in Edge Color, this wide in the pattern's 0..1 (0.03 a thin rim).
        _Edge ("Edge", Range(0, 0.2)) = 0
        _EdgeColor ("Edge Color", Color) = (1, 1, 1, 0.6)
        // How dark the shadow the cover casts on the scene just ahead of it.
        _Shadow ("Shadow", Range(0, 1)) = 0
        // Straight from one picture to the next: _MainTex (the old frame) shows where the pattern has not
        // reached, the scene behind where it has, and fade crossfades. Edge and shadow fall on the old frame.
        [ToggleUI] _Direct ("Direct", Float) = 0
        // Shading in the moving cover, 0 flat: its rim bevelled, lit from the top left, and each piece of
        // the styles made of pieces (tiles, shards, slats, bars, checks, a curtain's folds) turned its own way.
        _Relief ("Relief", Range(0, 1)) = 0.5

        [HideInInspector] _StencilComp ("Stencil Comparison", Float) = 8
        [HideInInspector] _Stencil ("Stencil ID", Float) = 0
        [HideInInspector] _StencilOp ("Stencil Operation", Float) = 0
        [HideInInspector] _StencilWriteMask ("Stencil Write Mask", Float) = 255
        [HideInInspector] _StencilReadMask ("Stencil Read Mask", Float) = 255
        [HideInInspector] _ColorMask ("Color Mask", Float) = 15
    }

    SubShader
    {
        Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" "PreviewType" = "Plane" }
        Stencil
        {
            Ref [_Stencil]
            Comp [_StencilComp]
            Pass [_StencilOp]
            ReadMask [_StencilReadMask]
            WriteMask [_StencilWriteMask]
        }
        Cull Off
        ZWrite Off
        ZTest [unity_GUIZTestMode]
        Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha  // alpha adds up: an opaque screen stays opaque
        ColorMask [_ColorMask]

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 3.5
            #include "UnityCG.cginc"
            #include "TransitionCommon.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 texcoord : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float4 pos : SV_POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _Mask, _MainTex;
            float4 _Color, _Center, _EdgeColor;
            float _Progress, _Style, _Softness, _Angle, _Cells, _Flip, _PixelSize, _Seed, _Edge, _Shadow, _Direct, _Relief;

            v2f vert(appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.texcoord;
                return o;
            }

            float sweep(float2 q, float2 dir, float aspect)
            {
                float extent = 0.5 * (abs(dir.x) * aspect + abs(dir.y));
                return saturate(dot(q, dir) / extent * 0.5 + 0.5);
            }

            // Each cell's bubble grows over its neighbours' cells too: one cell's alone squares off at its edges.
            float bubbles(float2 g)
            {
                float2 id = floor(g);
                float v = 1.0;
                for (int y = -1; y <= 1; y++) {
                    for (int x = -1; x <= 1; x++) {
                        float2 n = id + float2(x, y);
                        float2 jitter = float2(tr_hash(n + _Seed), tr_hash(n + _Seed + 7.3)) - 0.5;
                        float local = length(g - n - 0.5 - jitter * 0.4) * 1.6;
                        local = x == 0 && y == 0 ? min(local, 1.0) : local;  // its own cell covered by the end
                        v = min(v, (tr_hash(n + _Seed + 19.1) * 0.55 + local * 0.45) * 1.15);  // the last gap closing at the end
                    }
                }
                return v;
            }

            // A square piece's bevel, f its 0..1 position across it: lit on its top and left, shaded on the
            // bottom and right.
            float bevel(float2 f, float w)
            {
                float2 lo = smoothstep(w, 0.0, f);
                float2 hi = smoothstep(1.0 - w, 1.0, f);
                return max(lo.x, lo.y) * 0.5 - max(hi.x, hi.y) * 0.5;
            }

            // The threshold at uv, y down from the top; `facet` the turn of the piece there, -0.5..0.5,
            // where the style has pieces.
            float pattern(float2 uv, float2 px, float aspect, int style, out float facet)
            {
                facet = 0.0;
                float2 q = (uv - 0.5) * float2(aspect, 1.0);
                float a = radians(-_Angle);
                float2 dir = float2(cos(a), sin(a));
                float2 perp = float2(-dir.y, dir.x);
                float2 c = (float2(_Center.x, 1.0 - _Center.y) - 0.5) * float2(aspect, 1.0);
                float2 d = q - c;
                float2 far = max(abs(float2(-0.5 * aspect, -0.5) - c), abs(float2(0.5 * aspect, 0.5) - c));
                float v = 0.0;

                if (style == 1) {  // dither
                    float dot_px = max(_PixelSize, 1.0 / (px.y * _Cells * 8.0));
                    v = tr_bayer8(uv / (px * dot_px)) + 1.0 / 128.0;
                } else if (style == 2) {  // wipe
                    v = sweep(q, dir, aspect);
                } else if (style == 3 || style == 4) {  // diamonds, circles
                    float2 g = q * _Cells;
                    float2 id = floor(g) + 0.5;
                    float2 f = g - id;
                    float local = style == 3 ? abs(f.x) + abs(f.y) : length(f) * 1.4142;
                    v = sweep(id / _Cells, dir, aspect) * 0.5 + local * 0.5;
                } else if (style == 5) {  // iris
                    v = 1.0 - length(d) / length(far);
                } else if (style == 17) {  // mask
                    v = tex2Dlod(_Mask, float4(uv.x, 1.0 - uv.y, 0.0, 0.0)).r;
                }
                if (_Flip > 0.5)
                    v = 1.0 - v;
                return clamp(v, 0.0, 1.0);
            }

            float4 frag(v2f i) : SV_Target
            {
                float2 uv = float2(i.uv.x, 1.0 - i.uv.y);
                float2 px = float2(abs(ddx(uv.x)), abs(ddy(uv.y)));
                float aspect = px.y / px.x;
                float2 next = px;  // to the samples beside it, for the rim's direction: a pixel, or a block
                if (_PixelSize >= 1.0)
                {
                    next = px * _PixelSize;
                    uv = (floor(uv / next) + 0.5) * next;
                }
                int style = (int)round(_Style);
                float facet;
                float v = pattern(uv, px, aspect, style, facet);

                float s = max(_Softness, 0.001);
                float p = _Progress * (1.0 + s);
                float amount = style == 0 ? _Progress : smoothstep(v, v + s, p);
                float past = p - v;  // how far the cover has come past this pixel
                float rim_light = _EdgeColor.a * amount * step(0.0001, _Edge) * (1.0 - smoothstep(0.9, 1.0, _Progress))
                        * (1.0 - smoothstep(s, s + max(_Edge, 0.0001), past));
                float darken = _Shadow * smoothstep(-0.1, 0.0, past) * smoothstep(0.0, 0.05, _Progress);
                if (_Direct > 0.5)
                {
                    float patterned = style != 0 ? 1.0 : 0.0;
                    float lit = rim_light * patterned;
                    float3 old = tex2D(_MainTex, i.uv).rgb * (1.0 - darken * patterned);
                    float a = lit + (1.0 - amount) * (1.0 - lit);
                    return float4((_EdgeColor.rgb * lit + old * (1.0 - amount) * (1.0 - lit)) / max(a, 1e-4), a);
                }
                float4 c = float4(_Color.rgb, _Color.a * amount);
                if (style != 0)  // a fade has no edge
                {
                    if (_Relief > 0.0)  // as transition.gdshader's relief
                    {
                        float unused;
                        float span = _PixelSize >= 1.0 ? 1.0 : 3.0;
                        float2 g = (float2(pattern(uv + float2(next.x * span, 0.0), px, aspect, style, unused),
                                pattern(uv + float2(0.0, next.y * span), px, aspect, style, unused)) - v) / span;
                        float gl = length(g);
                        float wide = _PixelSize >= 1.0 ? 1.0 : max(3.0, 0.02 / px.y);
                        float rim = (1.0 - smoothstep(0.0, wide, max(past - s * 0.9, 0.0) / max(gl, 1e-5)))
                                * step(1e-5, gl) * step(gl, 0.08);
                        float h = _Relief * (dot(g / max(gl, 1e-5), float2(-0.7071, -0.7071)) * rim + facet)
                                * (1.0 - smoothstep(0.9, 1.0, _Progress));
                        c.rgb = lerp(c.rgb, float3(1.0, 1.0, 1.0), max(h, 0.0) * 0.5) * (1.0 + min(h, 0.0) * 0.6);
                    }
                    c.rgb = lerp(c.rgb, _EdgeColor.rgb, rim_light);
                    float shade = darken * (1.0 - amount);
                    float a = c.a + shade * (1.0 - c.a);
                    c = float4(c.rgb * c.a / max(a, 1e-4), a);
                }
                return c;
            }
            ENDCG
        }
    }
}
