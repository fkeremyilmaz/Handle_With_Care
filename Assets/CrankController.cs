using UnityEngine;
using TMPro;

public class CrankController : MonoBehaviour
{
    public float speed;
    public GameObject rope;
    public float move;
    public float sensitivity;
    Rigidbody2D rb;
    bool gameOver = false;
    public GameObject ULost;
    public TextMeshProUGUI timerText, highScoreText;
    float timer = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameOver)
        {
            timerText.text = (timer - timer % 0.1).ToString();
            timer += Time.deltaTime;
            float input = Input.GetAxisRaw("Vertical");
            if (input == 0) move = Mathf.MoveTowards(move, 0, Time.deltaTime * sensitivity);
            else move += input * Time.deltaTime * sensitivity;
            move = Mathf.Clamp(move, -1, 1);

            transform.Translate(Vector2.up * Time.deltaTime * speed * move);
            rope.transform.Translate(Vector2.up * Time.deltaTime * speed * move);
            //rope.transform.localScale += Vector3.up * Time.deltaTime * -speed * move;
        }
    }

    private void OnCollisionEnter2D(Collision2D col)
    {
        if (!gameOver)
        {
            gameOver = true;
            rb.gravityScale = 1;
            //rb.simulated = true;
            rb.AddForce((transform.position - col.transform.position).normalized * 5, ForceMode2D.Impulse);
            GetComponent<BoxCollider2D>().enabled = false;// new Vector2(Random.Range(-5, 5), Random.Range(-5, 5)), ForceMode2D.Impulse);
            rb.AddTorque(Random.Range(-360, 360));
            ULost.SetActive(true);
            if (timer > GameManager.highscore)
            {
                GameManager.highscore = timer;
                highScoreText.text = "New high score!";
            }
            else
            {
                highScoreText.text = "High score for this session: " + (GameManager.highscore - GameManager.highscore % 0.1).ToString();
            }
        }
        //Debug.Log(col.gameObject.name);
    }

    public void Lose()
    {
        //Debug.Log("Laser Turret");
        gameOver = true;
        rb.gravityScale = 1;
        //rb.simulated = true;
        rb.AddForce(new Vector2(Random.Range(-5, 5), Random.Range(-5, 5)), ForceMode2D.Impulse);
        //GetComponent<BoxCollider2D>().enabled = false;
        rb.AddTorque(Random.Range(-360, 360));
        ULost.SetActive(true);
    }
}
