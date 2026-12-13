using UnityEngine;

public class BombCode : MonoBehaviour
{
    public GameObject bomb, explotano;
    float timer = 0;
    float timer2 = 0;
    bool exploded = false;
    public int id;
    public AudioClip explosionSound;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // transform.localScale = new Vector3(0, 0, 0);

    }

    // Update is called once per frame
    void Update()
    {

        if (exploded)
        {
            timer += Time.deltaTime;
            if (timer < 0.5f) transform.localScale += new Vector3(5, 5, 0) * Time.deltaTime;
            else if (timer < 1) transform.localScale -= new Vector3(7.5f, 7.5f, 0) * Time.deltaTime;
            else if (timer > 3) { Destroy(gameObject); }
        }
        else
        {
            timer2 += Time.deltaTime;
            if (timer2 > 5) Destroy(gameObject);
        }



    }

    void OnCollisionEnter2D()
    {
        if (!exploded)
        {
            //Debug.Log(GameManager.explosionCount);
            
            GetComponent<Rigidbody2D>().simulated = false;
            bomb.SetActive(false);
            explotano.SetActive(true);
            exploded = true;
            Invoke("DisableExplosion", 1);
            Invoke("DecreaseExplosion", 0.2f);
            if (GameManager.explosionCount <= 0) GetComponent<AudioSource>().PlayOneShot(explosionSound);
            ++GameManager.explosionCount;
        }
    }

    void DisableExplosion()
    {
        explotano.SetActive(false);
    }
    void DecreaseExplosion()
    {
       // --GameManager.explosionCount;
    }
}
