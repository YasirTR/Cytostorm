using System.Collections;
using UnityEditor;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class Character_Controller : MonoBehaviour
{
    public float  speed, range, damage,healt,maxhealt,attackspeed,firecost,shiel,posiondamage,timescore1,lifesteal,turnspeed,sugerfactor,
        hammerpower, regenationfactor;
    public Rigidbody2D rb;
    public TextMeshProUGUI[] texts,healtandmana,endpaneltexts;
    Vector2 pos;
    public Image healtbar, manabar;
    public GameObject crosspoint, zone, endpanel, closebutton, posionareaobj, turnpoint, lightning;
    public string zonetype,firetype;
    public int inhanditem,lookedside;
    public InventoryScripts ins;
    public Char_Controller2 cc;
    public int Timescore, score,attackcount;
    public spawner[] spawner;
    public bool collectcard,turning, isthorny, isBouncing,islighting;
    DataBase db;
    public SpriteRenderer sp;
    public List<GameObject> turningobjes;
    public ObjectPoolling pool;
    void Start()
    {
        db = cc.deckbase;
        cc = GetComponent<Char_Controller2>();
        pos=transform.position;
      
        Time.timeScale = 1;
        damage = db.lvlcost[0]/10f;
        maxhealt = db.lvlcost[1] / 10f;
        healt = maxhealt;
        speed = db.lvlcost[2]/10f;
        attackspeed = db.lvlcost[3] / 10f;
        shiel = db.lvlcost[4] / 10f;
        firecost = 0.05f - attackspeed/10;
        Color newColor;
        if (ColorUtility.TryParseHtmlString(db.Names[0], out newColor))
        {
            sp.color = newColor;
        }      
        posiondamage = 0.1f;
        timescore1 = 0;
        Timescore = 0;
        score = 0;
        StartCoroutine(attack());
    }
    public void playagian()
    {
        SceneManager.LoadScene(1);
    }

    public void quit()
    {
        SceneManager.LoadScene(0);
    }

    public void dead()
    {
        endpanel.SetActive(true);
        if (PlayerPrefs.GetInt("maxscore")<score)
        {
            endpaneltexts[0].text = "Score: " + score + "/" + score;
            PlayerPrefs.SetInt("maxscore", score);
        }
        else
        {
            endpaneltexts[0].text = "Score: " + score + "/" + PlayerPrefs.GetInt("maxscore");

        }
        if (PlayerPrefs.GetInt("maxtime")<Timescore)
        {
            endpaneltexts[1].text = "Time: " + Timescore + "/" + Timescore;
            PlayerPrefs.SetInt("time", Timescore);
        }
        else
        {
            endpaneltexts[1].text = "Time: " + Timescore + "/" + PlayerPrefs.GetInt("maxtime");
        }
        Time.timeScale = 0;
        closebutton.SetActive(false);
    }
    public void gobackgame()
    {
        closebutton.SetActive(false);
        Time.timeScale = 1;
        endpanel.SetActive(false);
    }

    public void addturningobj(int number)
    {
        GameObject[] objes = new GameObject[turnpoint.transform.childCount+number];
        for (int i = 0; i < turnpoint.transform.childCount; i++)
        {
            if (i<turnpoint.transform.childCount)
            {
                objes[i] = turnpoint.transform.GetChild(i).gameObject;
            }
            else
            {
                objes[i] = Instantiate(turnpoint.transform.GetChild(0).gameObject);
            }
        }

        for (int i = 0; i < objes.Length; i++)
        {

        }

    }
    
    void Update()
    {
     
       
        #region göstergeler
        if (healt>0)
        {
            healtandmana[0].text = healt.ToString("F0") + "/" + maxhealt.ToString("F0");
            healtbar.fillAmount = healt / maxhealt;
          
        }
        else
        {
            dead();
        }

        if (healt>maxhealt)
        {
            healt= maxhealt;
        }
       
        #endregion
        #region move

        if (Input.GetKey(KeyCode.W))
        {
            pos.y += Time.deltaTime * speed;
            lookedside = 0;
        }
        if (Input.GetKey(KeyCode.S))
        {
            pos.y -= Time.deltaTime * speed;
            lookedside = 1;
        }
        if (Input.GetKey(KeyCode.A))
        {
            pos.x -= Time.deltaTime * speed;
            lookedside = 2;
        }
        if (Input.GetKey(KeyCode.D))
        {
            pos.x += Time.deltaTime * speed;
            lookedside = 3;
        }

        #endregion
        timescore1 += Time.deltaTime;
        if (timescore1>=1)
        {
            timescore1--;
            Timescore++;
            if (Timescore % 5 == 0)
            {
                for (int i = 0; i < spawner.Length; i++)
                {
                    if (spawner[i].time >= 0.1f)
                    {
                        spawner[i].time -= 0.1f;
                    }
                }
               
            }
            //Input.GetKeyDown(KeyCode.Keypad0);
           
           
        }
        
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (endpanel.activeSelf)
            {
                closebutton.SetActive(false);
                endpanel.SetActive(false);
                Time.timeScale = 1;
            }
            else
            {
                dead();
                closebutton.SetActive(true);
            }
            
        }
        if (Input.GetKeyDown(KeyCode.KeypadPlus))
        {
            if (Time.timeScale < 5)
            {
                Time.timeScale += 0.5f;
               
            }
            
        }
        if (Input.GetKeyDown(KeyCode.KeypadMinus))
        {
            if (Time.timeScale > 1)
            {
                Time.timeScale -= 0.5f;
                
            }
            
        }



        if (turning)
        {
            turnpoint.transform.Rotate(0, 0, turnspeed);
        }
    }
    void FixedUpdate()
    {

        rb.MovePosition(pos);
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        Vector2 direction = (mousePosition - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        rb.SetRotation(angle + 90);
    }
   
          
    IEnumerator attack()
    {
        yield return new WaitForSeconds(attackspeed);

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0;
        Vector2 direction = (mousePosition - transform.position).normalized;        
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        
        GameObject newbull = null;
        if (attackcount>1)
        {
            for (int i = 0; i < attackcount; i++)
            {
                if (pool.arrowqueue.Count > 0)
                {
                    newbull = pool.arrowqueue.Dequeue();
                    newbull.SetActive(true);
                    newbull.transform.position = crosspoint.transform.position;
                }
                else
                {
                    newbull = Instantiate(pool.arrow, crosspoint.transform.position, Quaternion.identity);
                    newbull.transform.parent = pool.transform;
                }

                newbull.GetComponent<Rigidbody2D>().AddForce(direction * range);
                newbull.GetComponent<Arrow_Script>().damage = damage;
                newbull.GetComponent<Arrow_Script>().cc = this;
                newbull.transform.rotation = Quaternion.Euler(0, 0, angle);
                if (isBouncing)
                {
                    newbull.GetComponent<Arrow_Script>().isBouncing = true;
                }
                if (islighting)
                {
                    newbull.GetComponent<Arrow_Script>().islightning = true;
                }
                cc.atp -= firecost;
                yield return new WaitForSeconds(0.1f);
            }
        }
        else
        {
            if (pool.arrowqueue.Count > 0)
            {
                newbull = pool.arrowqueue.Dequeue();
                newbull.SetActive(true);
                newbull.transform.position = crosspoint.transform.position;
            }
            else
            {
                newbull = Instantiate(pool.arrow, crosspoint.transform.position, Quaternion.identity);
                newbull.transform.parent = pool.transform;
            }           
            newbull.GetComponent<Rigidbody2D>().AddForce(direction * range);
            newbull.GetComponent<Arrow_Script>().damage = damage;
            newbull.GetComponent<Arrow_Script>().cc = this;
            if (isBouncing)
            {
                newbull.GetComponent<Arrow_Script>().isBouncing = true;
            }
            if (islighting)
            {
                newbull.GetComponent<Arrow_Script>().islightning = true;
            }
            newbull.transform.rotation = Quaternion.Euler(0, 0, angle);
            cc.atp -= firecost;
        }
       
        StartCoroutine(attack());
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemyturningobj"))
        {
            healt -= 0.1f;
        }
        if (collision.CompareTag("enemybullet"))
        {
            healt -= 0.1f;
            Destroy(collision.gameObject);
        }
    }
}
