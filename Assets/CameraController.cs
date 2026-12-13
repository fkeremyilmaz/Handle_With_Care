using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform box;
    public float speed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(new Vector2(box.position.x - transform.position.x, box.position.y - transform.position.y) * Time.deltaTime * speed);
        
    }
}
