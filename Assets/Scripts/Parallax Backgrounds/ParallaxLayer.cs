using UnityEngine;

[ExecuteInEditMode]
public class ParallaxLayer : MonoBehaviour
{
    private GameObject santa;
    private Renderer rend;
    public float parallaxFactor;
    private float playerStartPos;

    private void Start()
    {
        santa = GameObject.FindGameObjectWithTag("Santa");
        rend = GetComponent<Renderer>();
        playerStartPos = santa.transform.position.x;
        
    }
    public void Move(float delta)
    {
        //Vector3 newPos = transform.localPosition;
        //newPos.x -= delta * parallaxFactor;

        //transform.localPosition = newPos;

        
    }
    private void Update()
    {
        float offset = (santa.transform.position.x - playerStartPos) * parallaxFactor;
        rend.sharedMaterial.SetTextureOffset("_MainTex".ToString(), new Vector2(offset, 0f));
    }
}
