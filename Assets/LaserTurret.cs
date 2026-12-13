using UnityEngine;

public class LaserTurret : MonoBehaviour
{
    public int id;
    public int direction;
    float timer = 0;
    bool charge = false;
    public GameObject charging;
    SpriteRenderer chargerenderer;

    LineRenderer line;
    public GameObject box;
    public LayerMask mask;

    [HideInInspector] public float halfWidth;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        chargerenderer = charging.GetComponent<SpriteRenderer>();
        line = GetComponent<LineRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, direction * transform.right, 100, mask);
        if (timer > 2.12f && timer < 6.37f && hit.collider != null)
        {
            box.GetComponent<CrankController>().Lose();
            Debug.Log(hit.collider.gameObject.name);
        }
        
        Debug.DrawRay(transform.position, transform.right * direction * (timer - 2) * 8 * halfWidth, Color.red);

        timer += Time.deltaTime;

        if (timer <= 0.5f) transform.Translate(Vector2.right * ((id == 0) ? 2.6f : -2.6f) * Time.deltaTime);
        else if (timer > 1f && timer <= 2f)
        {
            if (!charge)
            {
                charge = true;
                charging.SetActive(true);
            }
            else
            {
                chargerenderer.color = new Color(chargerenderer.color.r, chargerenderer.color.g, chargerenderer.color.b, timer - 1);
                chargerenderer.transform.localScale = new Vector3(4 - timer * 2, 4 - timer * 2, 0);
            }

        }
        else if (timer > 2 && timer <= 2.25f)
        {
            if (!line.enabled) line.enabled = true;

            line.SetPosition(1, new Vector3((timer - 2) * 8 * halfWidth, 0, 0));
           
                //if (Physics2D.Raycast(transform.position, direction * transform.right, (timer - 2) * 8 * halfWidth)) Debug.Log("fhu");
            
            //else if (Physics.Raycast(transform.position, -transform.right, (timer - 2) * 8 * halfWidth)) Debug.Log("fhu");

            
             
        }
        else if(timer > 2.25f && timer <= 6.25f)
        {
            //if (Physics.Raycast(transform.position, transform.right, ) Debug.Log("dwfwer");
        }
        else if (timer > 6.25f && timer <= 6.5f)
        {
            line.SetPosition(1, new Vector3(halfWidth * (2 - (timer - 6.25f) * 8), 0, 0));
        }
        else if(timer > 6.5f && timer <= 7 && line.enabled) line.enabled = false;
        else if (timer > 7f && timer <= 8f)
        {
            transform.Translate(Vector2.left * ((id == 0) ? 2.6f : -2.6f) * Time.deltaTime);
        }
        else if (timer > 8) Destroy(gameObject);

        
    }
}
