using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    private GameObject Santa;
    public float offset;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Santa = GameObject.FindGameObjectWithTag("Santa");
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.position = new Vector3(Santa.transform.position.x + offset, 0f, -68.3f);
    }
}
