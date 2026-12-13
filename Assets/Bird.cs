using UnityEngine;

public class Bird : MonoBehaviour
{
    public bool black;
    public int direction = 1;
    public float speed;
    Rigidbody2D rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (black) GetComponent<SpriteRenderer>().color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f), 1);
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        rb.linearVelocity = Vector3.right * speed * direction;
        //transform.Translate(Vector3.right * speed * direction * Time.deltaTime);
    }
}
