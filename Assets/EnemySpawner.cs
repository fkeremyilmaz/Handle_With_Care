using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject bomb;
    public GameObject laserTurret;
    public GameObject birdz;
    public Camera cam;
    AudioSource source;
    public GameObject box;

    public AudioClip fireinthehole;
    public GameObject cloud;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        source = GetComponent<AudioSource>();
        Invoke("TriggerBarrage", Random.Range(1f, 10f));
        Invoke("TriggerLaserTurret", Random.Range(1f, 10f));
        Invoke("TriggerBirdz", Random.Range(1f, 10f));
        //Invoke("TriggerAttackLoop", Random.Range(0, 5));
        InvokeRepeating("SpawnCloud", 1, 3);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            StartCoroutine(BombsAway()); 
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            SpawnLaserTurret();
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            SpawnBirdz();
        }

        GameManager.explosionCount = 0;
    }

    IEnumerator BombsAway()
    {
        source.PlayOneShot(fireinthehole);
        yield return new WaitForSeconds(1.5f);
        for(int i = 0; i < Random.Range(40, 80); ++i)
        {
            SpawnBomb();
            yield return null;
        }
    }

    void TriggerAttackLoop()
    {
        StartCoroutine(TriggerAttack());
    }
    IEnumerator TriggerAttack()
    {

        int chaos = Random.Range(0, 3);
        int count = Random.Range(0, 6);

        for (int i = 0; i < count; ++i)
        {
            switch (chaos)
            {
                case 0: StartCoroutine(BombsAway());break;
                case 1: SpawnLaserTurret();break;
                case 2: SpawnBirdz(); break;
            }
            yield return new WaitForSeconds(0.3f);
        }

        Invoke("TriggerAttackLoop", Random.Range(0f, 5f));
    }
    void TriggerBarrage()
    {
        StartCoroutine(BombsAway());
        Invoke("TriggerBarrage", Random.Range(0.5f, 4f));
    }

    void TriggerLaserTurret()
    {
        SpawnLaserTurret();
        Invoke("TriggerLaserTurret", Random.Range(2f, 6f));
    }

    void TriggerBirdz()
    {
        SpawnBirdz();
        Invoke("TriggerBirdz", Random.Range(0.5f, 4f));
    }

    void SpawnBomb()
    {
        int id = 0;
        float halfheight = cam.orthographicSize;
        float halfwidth = cam.orthographicSize * cam.aspect;
        Vector2 camTopLeft = new Vector2(cam.transform.position.x - halfwidth, cam.transform.position.y + halfheight);
        Vector2 camBottomRight = new Vector2(cam.transform.position.x + halfwidth, cam.transform.position.y - halfheight);
        Vector2 pos;
        pos = new Vector2(Random.Range(camTopLeft.x, camBottomRight.x), Random.Range(camBottomRight.y, camTopLeft.y));
        float distleft = pos.x - camTopLeft.x;
        float distright = camBottomRight.x - pos.x;
        float mindist = Mathf.Min(distleft, distright);
        if (mindist == distleft) pos -= new Vector2(distleft + 5, 0);
        else { pos += new Vector2(distright + 5, 0); id = 1; }
        GameObject bombaa = Instantiate(bomb, pos, Quaternion.identity);
        bombaa.gameObject.layer = LayerMask.NameToLayer((id == 0) ? "Bomb1" : "Bomb0");
        bombaa.GetComponent<Rigidbody2D>().AddForce((box.transform.position - bombaa.transform.position + new Vector3(0, (halfwidth + halfheight)/4.5f, 0)).normalized * Random.Range(15, 20), ForceMode2D.Impulse);
        bombaa.GetComponent<Rigidbody2D>().AddTorque(Random.Range(-45, 45));
    }

    void SpawnLaserTurret()
    {
        int id = 0;
        float halfheight = cam.orthographicSize;
        float halfwidth = cam.orthographicSize * cam.aspect;
        Vector2 camTopLeft = new Vector2(cam.transform.position.x - halfwidth, cam.transform.position.y + halfheight);
        Vector2 camBottomRight = new Vector2(cam.transform.position.x + halfwidth, cam.transform.position.y - halfheight);
        Vector2 pos;
        pos = cam.transform.position + new Vector3(Random.Range(-halfwidth, halfwidth), Random.Range(-halfheight * 2 / 3, halfheight * 2 / 3), 0);//  new Vector2(Random.Range(camTopLeft.x, camBottomRight.x), Random.Range(camBottomRight.y*2/3, camTopLeft.y*2/3));
        float distleft = pos.x - camTopLeft.x;
        float distright = camBottomRight.x - pos.x;
        float mindist = Mathf.Min(distleft, distright);
        if (mindist == distleft) pos -= new Vector2(distleft + 1, 0);
        else { pos += new Vector2(distright + 1, 0); id = 1; }
        GameObject turret = Instantiate(laserTurret, pos, Quaternion.identity);
        LaserTurret turretCode = turret.GetComponent<LaserTurret>();
        turretCode.id = id;
        if(id == 1) turret.transform.localScale = new Vector3(-turret.transform.localScale.x, turret.transform.localScale.y, turret.transform.localScale.z);
        turret.transform.SetParent(cam.transform);
        turretCode.halfWidth = halfwidth;
        turretCode.box = box;
        turretCode.direction = id == 0 ? 1 : -1;
        
    }

    void SpawnBirdz()
    {
        int id = 0;
        float halfheight = cam.orthographicSize;
        float halfwidth = cam.orthographicSize * cam.aspect;
        Vector2 camTopLeft = new Vector2(cam.transform.position.x - halfwidth, cam.transform.position.y + halfheight);
        Vector2 camBottomRight = new Vector2(cam.transform.position.x + halfwidth, cam.transform.position.y - halfheight);
        Vector2 pos;
        pos = new Vector2(Random.Range(camTopLeft.x, camBottomRight.x), box.transform.position.y + Random.Range(-5, 5) + Input.GetAxisRaw("Vertical") * 5);
        float distleft = pos.x - camTopLeft.x;
        float distright = camBottomRight.x - pos.x;
        float mindist = Mathf.Min(distleft, distright);
        if (mindist == distleft) pos -= new Vector2(distleft + 5, 0);
        else { pos += new Vector2(distright + 5, 0); id = 1; }
        GameObject thesebirdz = Instantiate(birdz, pos, Quaternion.identity);
        float speed = Random.Range(5, 7.5f) * cam.aspect;
        for(int i = 0; i < thesebirdz.transform.childCount; ++i)
        {
            Transform thisBird = thesebirdz.transform.GetChild(i);
            thisBird.GetComponent<Bird>().speed = speed;
            if(id == 1)
            {
                thisBird.GetComponent<Bird>().direction = -1;
                thisBird.localScale = new Vector3(-thisBird.localScale.x, thisBird.localScale.y, thisBird.localScale.z);
            }
            else
            {
                thisBird.GetComponent<Bird>().direction = 1;
            }

        }
        Destroy(thesebirdz, 8);
    }

    void SpawnCloud()
    {
        int id = 0;
        float halfheight = cam.orthographicSize;
        float halfwidth = cam.orthographicSize * cam.aspect;
        Vector2 camTopLeft = new Vector2(cam.transform.position.x - halfwidth, cam.transform.position.y + halfheight);
        Vector2 camBottomRight = new Vector2(cam.transform.position.x + halfwidth, cam.transform.position.y - halfheight);
        Vector2 pos;
        pos = new Vector2(Random.Range(camTopLeft.x, camBottomRight.x), box.transform.position.y + Random.Range(-5, 5) + Input.GetAxisRaw("Vertical") * 5);
        float distleft = pos.x - camTopLeft.x;
        float distright = camBottomRight.x - pos.x;
        float mindist = Mathf.Min(distleft, distright);
        if (mindist == distleft) pos -= new Vector2(distleft + 5, 0);
        else { pos += new Vector2(distright + 5, 0); id = 1; }
        GameObject cloudz = Instantiate(cloud, pos, Quaternion.identity);
        float speed = Random.Range(5, 7.5f) * cam.aspect;
        cloudz.GetComponent<Cloud>().direction = (id == 0 ? 1 : -1);
        Destroy(cloudz, 20);
    }



}
