using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Arrow_Script : MonoBehaviour
{
    public float damage;
    public Character_Controller cc;
    public ObjectPoolling pool;
    public bool isBouncing, Bounced, islightning;
    public GameObject target;
    LayerMask mask;
    // Start is called before the first frame update
    void Start()
    {
        pool = cc.pool;
        mask= LayerMask.GetMask("enemy");

    }
    private void OnEnable()
    {
        target = null;
        StartCoroutine(time2());
    }
   
    void FixedUpdate()
    {
        if (Bounced && target != null)
        {
            transform.position = Vector2.MoveTowards(transform.position,
                target.transform.position, Time.deltaTime * 15);
        }
    }
    IEnumerator time2()
    {
        yield return new WaitForSeconds(3);
        pool.arrowqueue.Enqueue(gameObject);
        gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
        gameObject.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
           
            collision.gameObject.GetComponent<EnemyScripts>().moveback(gameObject.transform,1);
            collision.gameObject.GetComponent<EnemyScripts>().getdamage(damage);
            if (cc.lifesteal>0 && cc.healt<cc.maxhealt)
            {
                cc.healt += cc.lifesteal*damage;
            }
            if (isBouncing)
            {
                Collider2D[] enemies = Physics2D.OverlapCircleAll(collision.transform.position, 100, mask);
                GameObject closestEnemy = null;
                float minDistance = Mathf.Infinity;
                Vector2 currentPosition = transform.position;

                foreach (Collider2D enemy in enemies)
                {
                    if (enemy.gameObject == collision. gameObject) 
                        continue;
                    float distance = (enemy.transform.position - (Vector3)currentPosition).sqrMagnitude;
                    if (distance < minDistance)
                    {
                        minDistance = distance;
                        closestEnemy = enemy.gameObject;
                        
                    }
                   
                  
                }
                

                target = closestEnemy.gameObject;
                isBouncing = false;
                Bounced = true;
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;

            }
            else if(islightning)
            {

                collision.gameObject.GetComponent<EnemyScripts>().lightningbounc();
                pool.arrowqueue.Enqueue(gameObject);
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
                gameObject.SetActive(false);
            }
            else
            {
                pool.arrowqueue.Enqueue(gameObject);
                gameObject.GetComponent<Rigidbody2D>().linearVelocity = Vector3.zero;
                gameObject.SetActive(false);
                target = null;
                Bounced = false;
            }            
        }
        if (collision.CompareTag("enemybullet"))
        {
            Destroy(collision.gameObject);
        }
    }
   
}
