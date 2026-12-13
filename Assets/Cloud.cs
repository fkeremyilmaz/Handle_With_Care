using UnityEngine;

public class Cloud : MonoBehaviour
{
    float speed;
    public int direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        speed = Random.Range(1, 5);
        transform.localScale = new Vector3(Random.Range(0.2f, 2f), Random.Range(0.2f, 2f), 0);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector2.right * Time.deltaTime * speed * direction);
    }
}
