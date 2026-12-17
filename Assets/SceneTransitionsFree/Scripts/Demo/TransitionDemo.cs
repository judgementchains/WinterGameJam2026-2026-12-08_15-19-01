using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace HeyHeyThere.SceneTransitionsFree
{
    /// <summary>
    /// The demo: a meadow or a dungeon, and a button per style that covers the screen with it, swaps
    /// the scenery and reveals. Built on Start on a Screen Space - Camera canvas, so the screen styles
    /// (which draw the main camera) see the buttons too. The scenery moves, so a transition is seen
    /// over a live scene: clouds drift, torches flicker, the props bob over their shadows. It opens
    /// with a card on how to use it, which ? brings back.
    /// </summary>
    public class TransitionDemo : MonoBehaviour
    {
        public const float W = 1280f, H = 720f;  // the canvas's units, as the demo's window
        static readonly Color Cover = new Color(0.06f, 0.05f, 0.12f);
        static readonly string[] Help =
        {
            "{0} transitions, a button each: click one and the demo changes to its other scene, meadow or dungeon, with it.",
            "Patterns and rule masks cover the screen in a colour, closing on the button you clicked where they close on a point.",
            "Lit edge + shadow lights each cover's leading edge and casts its shadow on the scene ahead of it: the Edge, EdgeColor and Shadow options.",
            "Scene to scene goes straight from one scene to the other, no colour between: the Direct option.",
            "? brings this card back.",
        };
        const string HelpScreen = " Screen effects bend the picture itself first.";  // Help[1]'s, where there are any
        static readonly Dictionary<string, Vector2> Bob = new Dictionary<string, Vector2>  // px, speed
            { ["slime"] = new Vector2(3f, 2.2f), ["coin"] = new Vector2(5f, 1.6f), ["ghost"] = new Vector2(10f, 1.1f), ["crystal"] = new Vector2(6f, 1.4f) };
        static Texture2D glowTex, discTex, cloudTex, flameTex;
        static bool depth = true, direct;

        /// <summary>The options the lit edge + shadow switch adds, for the store's shots too.</summary>
        public static void Depth(SceneTransition.Options o)
        {
            o.Edge = 0.03f;
            o.EdgeColor = new Color(1f, 0.88f, 0.62f, 0.8f);
            o.Shadow = 0.55f;
        }

        /// <summary>The props, 32 pixels a side, by name.</summary>
        public Sprite[] art;
        public bool dungeon;
        /// <summary>Leaves the buttons out, for the store's shots.</summary>
        public bool sceneryOnly;

        public Canvas canvas;
        RawImage backdrop;
        Text title;
        RectTransform root, props;
        Font font;
        GameObject intro;
        float t;
        readonly List<(RectTransform prop, RectTransform shadow, float y, Vector2 bob)> bobs = new List<(RectTransform, RectTransform, float, Vector2)>();
        readonly List<RectTransform> clouds = new List<RectTransform>(), flames = new List<RectTransform>(), torches = new List<RectTransform>();

        void Start()
        {
            if (!canvas)
                Build();
        }

        public void Build()
        {
            DemoInput.Ensure();
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            var cam = Camera.main;
            canvas = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster)).GetComponent<Canvas>();
            canvas.transform.SetParent(transform, false);
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = cam;
            canvas.planeDistance = 1f;
            var scaler = canvas.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(W, H);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            backdrop = Add<RawImage>("Backdrop", 0f, 0f, W, H, canvas.transform);
            Stretch(backdrop.rectTransform);
            root = Add<RectTransform>("Demo", 0f, 0f, W, H, canvas.transform);  // W x H in the middle, the rest backdrop
            root.anchorMin = root.anchorMax = root.pivot = new Vector2(0.5f, 0.5f);
            root.anchoredPosition = Vector2.zero;
            props = Add<RectTransform>("Props", 0f, 0f, W, H);
            title = Label("Title", "", 40, 28f, 18f, 600f, 56f, new Color(1f, 1f, 1f, 0.9f));
            Scenery();
            if (sceneryOnly)
                return;
            var hint = Label("Hint", "Scene Transitions Free  ·  pick a style", 16, 30f, 70f, 600f, 28f, new Color(1f, 1f, 1f, 0.7f));
            float x = 30f + Mathf.Ceil(hint.preferredWidth) + 16f;
            string DepthText() => "lit edge + shadow: " + (depth ? "on" : "off");
            var toggle = MakeButton(DepthText(), x, 66f, 190f, 30f);
            toggle.onClick.AddListener(() =>
            {
                depth = !depth;
                toggle.GetComponentInChildren<Text>().text = DepthText();
            });
            string DirectText() => "scene to scene: " + (direct ? "on" : "off");
            var swap = MakeButton(DirectText(), x + 198f, 66f, 170f, 30f);
            swap.onClick.AddListener(() =>
            {
                direct = !direct;
                swap.GetComponentInChildren<Text>().text = DirectText();
            });
            MakeButton("?", x + 376f, 66f, 30f, 30f).onClick.AddListener(() => intro.SetActive(true));
            var styles = SceneTransition.Styles;
            int cols = styles.Count > 48 ? 13 : styles.Count > 32 ? 12 : 8;
            float bw = (W - 40f - (cols - 1) * 6f) / cols, bh = cols == 8 ? 50f : styles.Count <= cols * 4 ? 44f : 38f;
            for (int i = 0; i < styles.Count; i++)
            {
                string style = styles[i];
                var button = MakeButton(style, 20f + (i % cols) * (bw + 6f), H * 0.66f + (i / cols) * (bh + 6f), bw, bh);
                var at = (RectTransform)button.transform;
                button.onClick.AddListener(() => StartCoroutine(Go(style, at)));
            }
            BuildIntro(styles.Count);
        }

        /// <summary>The card the demo opens with, what it is and how to use it, until Start shuts it.</summary>
        void BuildIntro(int count)
        {
            bool screen = SceneTransition.Styles.Any(SceneTransition.ScreenStyles.Contains);
            var veil = Add<Image>("Intro", 0f, 0f, W, H, canvas.transform);
            Stretch(veil.rectTransform);
            veil.color = new Color(0f, 0f, 0f, 0.55f);  // takes the clicks meant for the buttons under it
            intro = veil.gameObject;
            string text = "<b>Scene Transitions Free: how to use this demo</b>\n\n" + string.Join("\n\n", Help.Select((l, i) =>
                string.Format(l, count) + (i == 1 && screen ? HelpScreen : "")));
            const float textW = 480f, pad = 24f, buttonH = 36f;
            var settings = new TextGenerationSettings
            {
                font = font, fontSize = 16, scaleFactor = 1f, generationExtents = new Vector2(textW, 1000f), richText = true,
                horizontalOverflow = HorizontalWrapMode.Wrap, verticalOverflow = VerticalWrapMode.Overflow, pivot = Vector2.zero,
                lineSpacing = 1f, updateBounds = true,
            };
            float textH = Mathf.Ceil(new TextGenerator().GetPreferredHeight(text, settings));
            var card = Add<Image>("Card", 0f, 0f, textW + 2 * pad, pad + textH + 16f + buttonH + pad, veil.transform);
            card.rectTransform.anchorMin = card.rectTransform.anchorMax = card.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            card.rectTransform.anchoredPosition = Vector2.zero;
            card.color = new Color(0.08f, 0.08f, 0.12f);  // opaque: blended in linear space, a little see-through shows the buttons
            var body = Label("Text", text, 16, pad, pad, textW, textH, Color.white, card.transform);
            body.horizontalOverflow = HorizontalWrapMode.Wrap;
            var start = MakeButton("Start", pad, pad + textH + 16f, textW, buttonH, card.transform);
            var colors = start.colors;
            colors.normalColor = colors.selectedColor = new Color(0.36f, 0.31f, 0.6f);
            colors.highlightedColor = new Color(0.46f, 0.4f, 0.74f);
            start.colors = colors;
            start.onClick.AddListener(() => intro.SetActive(false));
            intro.SetActive(Application.isPlaying);  // the editor's shots go without it
        }

        IEnumerator Go(string style, RectTransform from)
        {
            var o = new SceneTransition.Options { CenterOn = from, Color = Cover };
            if (depth)
                Depth(o);
            if (direct)
            {
                yield return SceneTransition.Swap(() =>
                {
                    dungeon = !dungeon;
                    Scenery();
                }, style, o);
                yield break;
            }
            yield return SceneTransition.Cover(style, o);
            dungeon = !dungeon;
            Scenery();
            yield return null;
            yield return SceneTransition.Reveal(style, o);
        }

        /// <summary>The backdrop, the props and the title of the scenery shown.</summary>
        public void Scenery()
        {
            Kill(backdrop.texture);
            backdrop.texture = Backdrop(dungeon, 1920, 1080);
            foreach (var c in props.Cast<Transform>().ToList())
                Kill(c.gameObject);
            bobs.Clear();
            clouds.Clear();
            flames.Clear();
            torches.Clear();
            Textures();
            if (dungeon)
                for (int k = 0; k < 2; k++)
                {
                    var flame = Add<RawImage>("Flame", 0f, 0f, 24f, 44f, props);
                    flame.texture = flameTex;
                    flame.raycastTarget = false;
                    flame.rectTransform.pivot = new Vector2(0.5f, 14f / 44f);  // the flame's foot, at the torch
                    flame.rectTransform.anchoredPosition = new Vector2(W * (0.07f + 0.86f * k), -H * 0.3f);
                    flames.Add(flame.rectTransform);
                }
            else
                for (int c = 0; c < 3; c++)
                {
                    var cloud = Add<RawImage>("Cloud", 0f, 0f, 150f, 88f, props);
                    cloud.texture = cloudTex;
                    cloud.raycastTarget = false;
                    clouds.Add(cloud.rectTransform);
                }
            var place = dungeon ? new[] { ("chest", 0.2f), ("crystal", 0.42f), ("ghost", 0.62f), ("potion", 0.82f) }
                : new[] { ("bush", 0.16f), ("mushroom", 0.36f), ("slime", 0.6f), ("coin", 0.84f) };
            var shadows = place.Select(p =>
            {
                var s = Add<RawImage>(p.Item1 + " shadow", 0f, 0f, 0f, 0f, props);
                s.texture = discTex;
                s.raycastTarget = false;
                s.rectTransform.pivot = new Vector2(0.5f, 0.5f);
                return s;
            }).ToList();
            if (dungeon)
                for (int k = 0; k < 2; k++)
                    torches.Add(Glow(new Vector2(W * (0.07f + 0.86f * k), H * 0.3f), 150f, new Color(1f, 0.62f, 0.28f, 0.55f)));
            else
                Glow(new Vector2(W * 0.82f, H * 0.18f), H * 0.3f, new Color(1f, 0.95f, 0.7f, 0.6f));
            for (int i = 0; i < place.Length; i++)
            {
                var (name, x) = place[i];
                var sprite = art.First(s => Names.Is(s, name));
                var size = sprite.rect.size * 4f;
                var image = Add<Image>(name, W * x - size.x * 0.5f, H * 0.62f - size.y, size.x, size.y, props);
                image.sprite = sprite;
                image.raycastTarget = false;
                bobs.Add((image.rectTransform, shadows[i].rectTransform, H * 0.62f - size.y, Bob.TryGetValue(name, out var b) ? b : Vector2.zero));
            }
            title.text = dungeon ? "DUNGEON" : "MEADOW";
            Move();
        }

        void Update()
        {
            t += Time.deltaTime;
            Move();
        }

        /// <summary>The scenery at time t: clouds drifting, props bobbing over their shadows, torches flickering.</summary>
        void Move()
        {
            for (int c = 0; c < clouds.Count; c++)
            {
                float x = Mathf.Repeat(W * (0.12f + c * 0.37f) + t * (14f + c * 6f), W + 260f) - 130f;
                clouds[c].anchoredPosition = new Vector2(x - 75f, -(H * (0.2f + 0.08f * (c % 2)) - 46f));  // below the top row, whose text would go white on white
            }
            for (int i = 0; i < bobs.Count; i++)
            {
                var (prop, shadow, y, b) = bobs[i];
                float rise = b.x * (0.5f + 0.5f * Mathf.Sin(t * b.y * Mathf.PI + i));
                prop.anchoredPosition = new Vector2(prop.anchoredPosition.x, -(y - rise));
                float lift = Mathf.Clamp01(rise / 24f), r = prop.sizeDelta.x * (0.42f - 0.12f * lift);  // smaller and fainter as it rises
                shadow.anchoredPosition = new Vector2(prop.anchoredPosition.x + prop.sizeDelta.x * 0.5f, -(H * 0.62f + 2f));
                shadow.sizeDelta = new Vector2(2f * r, 0.4f * r);
                shadow.GetComponent<RawImage>().color = new Color(0f, 0f, 0f, 0.3f * (1f - 0.5f * lift));
            }
            for (int k = 0; k < flames.Count; k++)
            {
                flames[k].localScale = new Vector3(1f, 0.85f + 0.1f * Mathf.Sin(t * 13f + k * 2f) + 0.05f * Mathf.Sin(t * 29f + k), 1f);
                torches[k].localScale = Vector3.one * (0.92f + 0.06f * Mathf.Sin(t * 13f + k * 2f) + 0.03f * Mathf.Sin(t * 29f + k));
            }
        }

        /// <summary>A soft light round <paramref name="at"/>.</summary>
        RectTransform Glow(Vector2 at, float radius, Color color)
        {
            var g = Add<RawImage>("Glow", 0f, 0f, radius * 2f, radius * 2f, props);
            g.texture = glowTex;
            g.color = color;
            g.raycastTarget = false;
            g.rectTransform.pivot = new Vector2(0.5f, 0.5f);
            g.rectTransform.anchoredPosition = new Vector2(at.x, -at.y);
            return g.rectTransform;
        }

        /// <summary>The scenery's soft shapes, made once: a glow, a disc for shadows, a cloud and a flame.</summary>
        static void Textures()
        {
            if (glowTex)
                return;
            glowTex = Paint(128, 128, 1f, -64f, -64f, (u, v) =>
            {
                float r = Mathf.Sqrt(u * u + v * v) / 64f;
                return new Color(1f, 1f, 1f, r < 0.3f ? Mathf.Lerp(1f, 0.45f, r / 0.3f) : Mathf.Lerp(0.45f, 0f, (r - 0.3f) / 0.7f));
            });
            discTex = Paint(64, 64, 1f, -32f, -32f, (u, v) => new Color(1f, 1f, 1f, u * u + v * v < 31f * 31f ? 1f : 0f));
            var puffs = new[] { new Vector3(-46f, 4f, 24f), new Vector3(0f, -3f, 34f), new Vector3(44f, 6f, 22f), new Vector3(-14f, -20f, 24f) };
            bool In(float u, float v, float dy, float grow) => puffs.Any(p => (u - p.x) * (u - p.x) + (v - p.y - dy) * (v - p.y - dy) < (p.z + grow) * (p.z + grow));
            cloudTex = Paint(300, 176, 2f, -75f, -46f, (u, v) =>  // lit from above, shaded beneath
                In(u, v, 0f, 0f) ? new Color(1f, 1f, 1f, 0.92f) : In(u, v, 6f, 2f) ? new Color(0.72f, 0.8f, 0.92f, 0.85f) : Color.clear);
            flameTex = Paint(48, 88, 2f, -12f, -30f, (u, v) =>
            {
                float d = u * u + (v - 2f) * (v - 2f);
                bool tip = v <= 6f && Mathf.Abs(u) <= 12f * (v + 30f) / 36f;
                return d < 49f ? new Color(1f, 0.9f, 0.5f) : d < 144f || tip ? new Color(1f, 0.5f, 0.15f) : Color.clear;
            });
        }

        /// <summary>A w x h texture of shape(u, v), u right and v down, <paramref name="scale"/> pixels a unit from (u0, v0), smoothed 3 x 3.</summary>
        static Texture2D Paint(int w, int h, float scale, float u0, float v0, Func<float, float, Color> shape)
        {
            var px = new Color[w * h];
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    Color sum = Color.clear;
                    for (int s = 0; s < 9; s++)
                    {
                        var c = shape(u0 + (x + (s % 3 + 0.5f) / 3f) / scale, v0 + (y + (s / 3 + 0.5f) / 3f) / scale);
                        sum += new Color(c.r * c.a, c.g * c.a, c.b * c.a, c.a);
                    }
                    sum /= 9f;
                    px[(h - 1 - y) * w + x] = sum.a > 0f ? new Color(sum.r / sum.a, sum.g / sum.a, sum.b / sum.a, sum.a) : Color.clear;
                }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, hideFlags = HideFlags.DontSave };
            tex.SetPixels(px);
            tex.Apply(false, true);
            return tex;
        }

        static Color Ground(bool dungeon, float x, float y)
        {
            if (y < 8f)
                return dungeon ? new Color(0.35f, 0.3f, 0.45f) : new Color(0.45f, 0.72f, 0.4f);
            y -= 8f;
            if (dungeon)
            {
                int row = 0;
                while (y >= 24f + row * 9f)
                    y -= 24f + row++ * 9f;
                float width = 116f + row * 22f;
                x -= (row % 2) * 0.5f * width;
                int col = Mathf.FloorToInt(x / width);
                if (x - col * width >= width - 3f || y >= 21f + row * 9f)
                    return new Color32(33, 28, 52, 255);
                float shade = ((col * 7 + row * 3 + 10) % 5) * 0.015f;
                Color stone = new Color32(64, 52, 81, 255);
                stone *= 1f - row * 0.075f - shade;
                return y < 3f ? Color.Lerp(stone, Color.white, 0.08f) : stone;
            }
            int strip = Mathf.FloorToInt(y / 46f);
            Color grass = Color.Lerp(new Color32(80, 137, 76, 255), new Color32(38, 78, 64, 255), strip * 0.17f);
            int tuft = Mathf.FloorToInt(x / 72f);
            x -= tuft * 72 + (tuft * 17 + strip * 29) % 56;
            y -= strip * 46 + 12 + (tuft * 37 + strip * 13) % 29;
            if ((tuft * 3 + strip) % 7 == 1 && x >= 10f && x < 18f && y >= -12f && y < -6f)
                return new Color32(255, 215, 131, 255);
            if (x >= 4f && x < 9f && y >= -4f && y < 2f)
                return Color.Lerp(grass, Color.white, 0.23f);
            if (x >= 12f && x < 17f && y >= -8f && y < 2f)
                return Color.Lerp(grass, Color.white, 0.14f);
            return x >= 0f && x < 22f && y >= 0f && y < 4f ? grass * 0.88f : grass;
        }

        /// <summary>A scenery's sky, hills or bricks, and ground, at w x h.</summary>
        public static Texture2D Backdrop(bool dungeon, int w, int h)
        {
            float s = h / H;
            var px = new Color32[w * h];
            Color top = dungeon ? new Color(0.18f, 0.13f, 0.3f) : new Color(0.45f, 0.72f, 0.95f);
            Color bottom = dungeon ? new Color(0.1f, 0.07f, 0.16f) : new Color(0.85f, 0.93f, 1f);
            float horizon = H * 0.62f;
            for (int y = 0; y < h; y++)
            {
                float gy = y / s;  // in canvas units, down from the top
                for (int x = 0; x < w; x++)
                {
                    float gx = x / s;
                    Color c;
                    if (gy >= horizon)
                        c = Ground(dungeon, gx, gy - horizon);
                    else
                    {
                        c = Color.Lerp(top, bottom, gy / horizon);
                        if (dungeon)
                        {
                            int row = Mathf.FloorToInt(gy / 36f);
                            float bx = gx - (row % 2) * 36f;
                            int col = Mathf.FloorToInt(bx / 72f);
                            if (row < 12 && bx - col * 72f < 70f && gy - row * 36f < 34f)
                                c = Color.Lerp(c, Color.white, 0.035f + 0.02f * (((row * 7 + col * 3) % 3 + 3) % 3));
                            for (int k = 0; k < 2; k++)  // the torches' brackets; their flames are the demo's
                                if (Mathf.Abs(gx - W * (0.07f + 0.86f * k)) < 6f && gy - H * 0.3f >= 8f && gy - H * 0.3f < 42f)
                                    c = new Color(0.32f, 0.24f, 0.2f);
                        }
                        else
                        {
                            float dx = gx - W * 0.82f, dy = gy - H * 0.18f;
                            if (dx * dx + dy * dy < H * 0.08f * H * 0.08f)
                                c = new Color(1f, 0.92f, 0.6f);
                            for (int i = 0; i < 3; i++)
                            {
                                float crest = H * (0.5f + i * 0.05f) - Mathf.Sin(gx * 0.006f + i * 2f) * H * 0.06f;
                                if (gy >= crest - 1.5f)  // lit by the sun along its crest
                                    c = (gy < crest + 1.5f ? new Color(0.55f, 0.8f, 0.45f) : new Color(0.35f, 0.62f, 0.35f)) * (1f - 0.12f * i);
                            }
                        }
                    }
                    c.a = 1f;
                    px[(h - 1 - y) * w + x] = c;
                }
            }
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { name = dungeon ? "Dungeon" : "Meadow", wrapMode = TextureWrapMode.Clamp };
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return tex;
        }

        T Add<T>(string name, float x, float y, float w, float h, Transform parent = null) where T : Component
        {
            var go = new GameObject(name, typeof(RectTransform));
            var r = (RectTransform)go.transform;
            r.SetParent(parent ? parent : root, false);
            r.anchorMin = r.anchorMax = r.pivot = new Vector2(0f, 1f);  // top left, y down
            r.anchoredPosition = new Vector2(x, -y);
            r.sizeDelta = new Vector2(w, h);
            return typeof(T) == typeof(RectTransform) ? (T)(Component)r : go.AddComponent<T>();
        }

        Button MakeButton(string text, float x, float y, float w, float h, Transform parent = null)
        {
            var image = Add<Image>(text, x, y, w, h, parent);
            var button = image.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.normalColor = colors.selectedColor = new Color(0.1f, 0.1f, 0.13f, 0.62f);
            colors.highlightedColor = new Color(0.2f, 0.2f, 0.26f, 0.75f);
            colors.pressedColor = new Color(0.36f, 0.31f, 0.6f, 0.85f);
            button.colors = colors;
            Label("Text", text, 16, 0f, 0f, w, h, new Color(0.88f, 0.88f, 0.9f), image.rectTransform).alignment = TextAnchor.MiddleCenter;
            return button;
        }

        Text Label(string name, string text, int size, float x, float y, float w, float h, Color color, Transform parent = null)
        {
            var t = Add<Text>(name, x, y, w, h, parent);
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.text = text;
            t.raycastTarget = false;
            return t;
        }

        static void Kill(UnityEngine.Object o)
        {
            if (!o)
                return;
            if (Application.isPlaying)
                Destroy(o);
            else
                DestroyImmediate(o);
        }

        static void Stretch(RectTransform r)
        {
            r.anchorMin = Vector2.zero;
            r.anchorMax = Vector2.one;
            r.offsetMin = r.offsetMax = Vector2.zero;
        }
    }
}
