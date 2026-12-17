using UnityEngine;

public class SawSpeedup : MonoBehaviour
{
    public Sawblade2D saw;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        saw.moveSpeed = speed;
        this.gameObject.SetActive(false);
    }
}
