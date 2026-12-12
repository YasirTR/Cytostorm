using System;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.UI;


public class EnemyScripts : MonoBehaviour
{
    public float damage, healt, maxhealt, speed, range, attackspeed, offset, lvl,waittime,scale,maxdistance;
    public GameObject enemy, cardback, bosscardback, fireefect,nearest,atpObj;
    public Character_Controller cc;
    public bool attacking, isdamageget,isshoted,isboss,isranged;
    public Image healtbar;
    public Color32 color, color2;
    public List<float> getingdamage;
    public List<int> getingdamagecount, specialnumber;
    public Rigidbody2D rb;
    [SerializeReference]SpriteRenderer _srenderer,_sr2;
    public ObjectPoolling pool;
    public int type;
    public Vector2 direction ;
    public RangedEnemy ranges;
    public GameObject Bouncingarrow,lightning,bullet;
    public Animator anim;
    public bool animstarted,isturning,ismouhtmove;
    private void Awake()
    {
        scale = transform.localScale.x;
        healt = maxhealt;
        if (UnityEngine.Random.Range(0,50)<3)
        {
            isboss = true;
            transform.localScale = Vector3.one*2*scale;
            healt *= 3;
            damage *= 1.2f;
        }
        pool = GameObject.Find("enemy object pooling").GetComponent<ObjectPoolling>();
        enemy = GameObject.Find("char");
        cc = enemy.GetComponent<Character_Controller>();
        _srenderer = GetComponent<SpriteRenderer>();
        color2 = _srenderer.color;
        isdamageget = false;
        StartCoroutine(damagegetter());
        if (!ismouhtmove && isranged)
        {
            StartCoroutine(rangedattack());
        }
        

    }

    public void lightningbounc()
    {
        if (gameObject.activeSelf)
        {
            StartCoroutine(lightningwait());
        }
        
       

    }
    IEnumerator gobacktime()
    {
        yield return new WaitForSeconds(0.1f);
        isshoted = false;

        
    }
    IEnumerator lightningwait()
    {
        cc.lightning.SetActive(true);
        cc.lightning.GetComponent<LineRenderer>().useWorldSpace = true;
        LayerMask mask = LayerMask.GetMask("enemy");
        
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, 100, mask);
        GameObject closestEnemy = null;
        float minDistance = Mathf.Infinity;
        Vector2 currentPosition = transform.position;

        foreach (Collider2D enemy in enemies)
        {
            if (enemy.gameObject == gameObject)
                continue;
            float distance = (enemy.transform.position - (Vector3)currentPosition).sqrMagnitude;
            if (distance < minDistance)
            {
                minDistance = distance;
                closestEnemy = enemy.gameObject;

            }

        }
        cc.lightning.GetComponent<LineRenderer>().SetPosition(0, transform.position);
        cc.lightning.GetComponent<LineRenderer>().SetPosition(1, closestEnemy.transform.position);                       
        yield return new WaitForSeconds(0.2f);
        cc.lightning.SetActive(false);


    }

    IEnumerator rangedattack()
    {
        yield return new WaitForSeconds(attackspeed);
        if (attacking)
        {
            attacking = false;
            if (ismouhtmove)
            {
                
            }
            GameObject newbullet = Instantiate(bullet);
            newbullet.transform.position = transform.position;
            newbullet.GetComponent<Rigidbody2D>().MoveRotation(transform.localRotation);
            newbullet.GetComponent<Rigidbody2D>().AddForce(direction * 100);
        }

        StartCoroutine(rangedattack());
    }
    private void FixedUpdate()
    {
        if (healt > 0)
        {
          
            if (!isshoted)
            {
                if ((enemy.transform.position - transform.position).sqrMagnitude<=maxdistance)
                {
                    if (isturning)
                    {
                        transform.Rotate(new Vector3(0,0, -speed));
                    }
                    
                    Vector2 newpos = Vector2.MoveTowards(transform.position, enemy.transform.position, speed * Time.deltaTime);
                    direction = (enemy.transform.position - transform.position).normalized;
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    rb.rotation = angle + offset;
                    if (isranged)
                    {
                        if (ismouhtmove)
                        {
                            anim.SetTrigger("attack");
                            attacking = true;
                        }
                        else
                        {
                            if ((gameObject.transform.position - enemy.transform.position).sqrMagnitude >= range)
                            {
                                rb.MovePosition(newpos);
                            }
                            else
                            {
                                attacking = true;
                            }
                        }

                        
                    }
                    else
                    {
                        rb.MovePosition(newpos);
                    }
                }
               
            }
        }
        else if(!animstarted)
        {
            cc.score++;
            animstarted = true;
            anim.SetTrigger("dead");
            if (isboss)
            {
                cc.score++;
                cc.cc.atp += 5f;
                GameObject newcard = Instantiate(bosscardback);
                newcard.transform.position = transform.position;
                int rr;
                do
                {
                    rr = UnityEngine.Random.Range(1, enemy.GetComponent<Char_Controller2>().db.lvl.Count);
                    
                }
                while (!specialnumber.Contains(rr));
                newcard.name = rr.ToString();
                transform.localScale = Vector3.one*scale;
            }
            else
            {
                int r = UnityEngine.Random.Range(0, 35);
                if (r <= 3)
                {
                    GameObject newcard = Instantiate(cardback);
                    newcard.transform.position = transform.position;
                    int rr;
                    do
                    {
                        rr = UnityEngine.Random.Range(1, enemy.GetComponent<Char_Controller2>().db.lvl.Count);

                    }
                    while (specialnumber.Contains(rr));
                    newcard.name = rr.ToString();

                }
                else if(r<15)
                {
                    GameObject newAtp = Instantiate(atpObj);
                    newAtp.transform.position = transform.position;
                }
            }

            pool.enemylist[type].enemystr.Enqueue(gameObject);
            rb.linearVelocity = Vector2.zero;
            isshoted = false;
           
        }
    }
   
    IEnumerator attack()
    {
        if (damage - (cc.shiel / 2) > 0.01f)
        {
            cc.healt -= damage - (cc.shiel / 2);
        }
        else
        {
            cc.healt -= 0.01f;
        }
        yield return new WaitForSeconds(attackspeed);

        if (attacking)
        {
            StartCoroutine(attack());

        }
    }

    public IEnumerator damagegetter()
    {

        yield return new WaitForSeconds(0.5f);
        if (getingdamagecount.Count > 0)
        {
            fireefect.SetActive(true);

            for (int i = 0; i < getingdamage.Count; i++)
            {
                getdamage(getingdamage[i]);
                getingdamagecount[i] -= 1;
                if (getingdamagecount[i] <= 0)
                {
                    getingdamagecount.RemoveAt(i);
                    getingdamage.RemoveAt(i);
                }
            }
        }
        else
        {
            fireefect.SetActive(false);

        }
        if (gameObject.activeSelf)
        {
            StartCoroutine(damagegetter());
        }
       

    }
    public void moveback(Transform trans,float power)
    {
        Vector2 knockbackDirection = (rb.position - (Vector2)trans.position).normalized;
        if (isboss)
        {
            rb.AddForce(knockbackDirection * cc.hammerpower/2, ForceMode2D.Impulse);
        }
        else
        {
            rb.AddForce(knockbackDirection * cc.hammerpower*power, ForceMode2D.Impulse);
        }
       
        isshoted = true;
        if (gameObject.activeSelf)
        {
            StartCoroutine(gobacktime());
        }
    }
    public void getdamage(float dam)
    {
        if (dam >= healt && !animstarted)
        {
            cc.score++;
            animstarted = true;
            isturning = false;
            if (isboss)
            {
                cc.score++;
                cc.cc.atp += 5f;
                GameObject newcard = Instantiate(bosscardback);
                newcard.transform.position = transform.position;
                int rr;
                do
                {
                    rr = UnityEngine.Random.Range(1, enemy.GetComponent<Char_Controller2>().db.lvl.Count);
                    
                }
                while (!specialnumber.Contains(rr));
                newcard.name = rr.ToString();
                transform.localScale = Vector3.one * scale;
            }
            else 
            {
                
                int r = UnityEngine.Random.Range(0, 35);
                if (r < 7)
                {
                    GameObject newcard = Instantiate(cardback);
                    newcard.transform.position = transform.position;
                    int rr;
                    do
                    {
                        rr = UnityEngine.Random.Range(1, enemy.GetComponent<Char_Controller2>().db.lvl.Count);
                        
                    }
                    while (specialnumber.Contains(rr));
                    newcard.name = rr.ToString();

                }
                else if (r < 15)
                {
                    GameObject newAtp = Instantiate(atpObj);
                    newAtp.transform.position = transform.position;
                }
            }
            pool.enemylist[type].enemystr.Enqueue(gameObject);
            rb.linearVelocity= Vector2.zero;
            anim.SetTrigger("dead");
            //gameObject.SetActive(false);
            isshoted = false;
        }
        else 
        {
            
            healt -= dam;
            if (!isdamageget)
            {
                StartCoroutine(damagegetted());
                isdamageget = true;
            }

            if (healt > 0)
            {
                //  healtbar.fillAmount = healt / maxhealt;
            }
        }

    }

    IEnumerator damagegetted()
    {
        _srenderer.color = color;
        if(_sr2!=null) _sr2.color = color;

        yield return new WaitForSeconds(0.1f);
        _srenderer.color = color2;
        if (_sr2 != null) _sr2.color = color2;
        isdamageget = false;

    }
    public void MouthAttack()
    {
        GameObject newbullet = Instantiate(bullet);
        newbullet.transform.position = transform.position;
        newbullet.GetComponent<Rigidbody2D>().MoveRotation(transform.localRotation);
        newbullet.GetComponent<Rigidbody2D>().AddForce(direction * 100);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //healtbar.gameObject.SetActive(true);

        if (collision.CompareTag("Player"))
        {
            if (!attacking && !isranged)
            {
                if (gameObject.activeSelf)
                {
                    StartCoroutine(attack());
                }
               
                if (cc.isthorny)
                {
                    getdamage(cc.shiel);
                }
                attacking = true;
            }

        }
        if (collision.CompareTag("turningobj"))
        {
            getdamage(cc.damage / 2);
            moveback(enemy.transform,1);
        }
        if (collision.CompareTag("arrow"))
        {
            if (cc.firetype == "fire")
            {
                getingdamage.Add(cc.damage / 10);
                getingdamagecount.Add((int)cc.damage / 3);

            }
           
           

        }
        

    }


    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (!isranged)
            {
                StopCoroutine(attack());
                attacking = false;
            }
           
        }
    }
}
