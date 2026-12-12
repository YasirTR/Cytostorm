using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class spawner : MonoBehaviour
{
    public float time,time2;
    public int maxdecoitem,startenemycount,lvl;
    public GameObject[] decoobj;    
    public Vector2 spawnposx, spawnposy;
    public GameObject us;
    public ObjectPoolling pool;
    void Start()
    {
        time2 = time;
        for (int i = 0; i < startenemycount; i++)
        {            
            Vector2 sp = new Vector2();
            sp = new Vector2(Random.Range(spawnposx.x, spawnposx.y), Random.Range(spawnposy.x, spawnposy.y));          
            int b = Random.Range(0, 4);           
            int r = Random.Range(0, lvl);
            //int r = 19;
            if (r==19 || r==20)
            {
                r = 19;//enemy
                GameObject newo = null;
                if (pool.enemylist[r].enemystr.Count > 0)
                {
                    GameObject newobj = pool.enemylist[r].enemystr.Dequeue();
                    newobj.transform.position = sp;
                    newobj.SetActive(true);
                    newo= newobj;
                }
                else
                {
                    GameObject newobj = Instantiate(pool.enemies[r], sp, Quaternion.identity);
                    pool.enemylist[19].enemystr.Enqueue(newobj);
                    newobj.transform.parent = pool.transform;
                    newo = newobj;
                }
                //enemy circle
                if (pool.enemylist[20].enemystr.Count > 0)
                {                    
                    GameObject newobj = pool.enemylist[20].enemystr.Dequeue();
                    newobj.transform.position = newo.transform.position;
                    newobj.transform.SetParent(newo.transform);
                    newobj.SetActive(true);
                    for (int c = 0; c < 4; c++)
                    {
                        newobj.transform.GetChild(c).gameObject.SetActive(true);
                    }
                }
                else
                {
                    GameObject newobj = Instantiate(pool.enemies[20], sp, Quaternion.identity);
                    newobj.transform.position = newo.transform.position;
                    newobj.transform.SetParent(newo.transform);                    
                }
            }
            else
            {
                if (pool.enemylist[r].enemystr.Count > 0)
                {
                    GameObject newobj = pool.enemylist[r].enemystr.Dequeue();
                    newobj.transform.position = sp;
                    newobj.SetActive(true);
                }
                else
                {
                    GameObject newobj = Instantiate(pool.enemies[r], sp, Quaternion.identity);
                    pool.enemylist[r].enemystr.Enqueue(newobj);
                    newobj.transform.parent = pool.transform;
                }
            }                       
        }
        int a = Random.Range(maxdecoitem / 2, maxdecoitem);
        for (int i = 0; i < a; i++)
        {
            int bb = Random.Range(0, decoobj.Length);
            Vector2 sp = new Vector2(Random.Range(-80, 25), Random.Range(-40,40));
            Instantiate(decoobj[bb],sp,Quaternion.identity);            
        }
        StartCoroutine(spawn());

    }

    IEnumerator spawn()
    {
        yield return new WaitForSeconds(time/4);
        Vector2 sp = new Vector2(Random.Range(spawnposx.x, spawnposx.y), Random.Range(spawnposy.x, spawnposy.y));
        int b = Random.Range(0, 4);       
        sp +=(Vector2)us.transform.position;
        int r = Random.Range(0, lvl);
        //int r = 19;
        if (r == 19 || r == 20 )
        {            
            r = 19;//enemy
            GameObject newo = null;
            if (pool.enemylist[r].enemystr.Count > 0)
            {
                GameObject newobj = pool.enemylist[r].enemystr.Dequeue();
                newobj.transform.position = sp;
                newobj.GetComponent<EnemyScripts>().animstarted = false;
                newobj.SetActive(true);
                newo = newobj;
               
            }
            else
            {
                GameObject newobj = Instantiate(pool.enemies[r], sp, Quaternion.identity);
                pool.enemylist[19].enemystr.Enqueue(newobj);
                newobj.transform.parent = pool.transform;
                newo = newobj;
                newobj.GetComponent<EnemyScripts>().animstarted = false;
            }
            //enemy circle
            if (pool.enemylist[20].enemystr.Count > 0)
            {

                GameObject newobj = pool.enemylist[20].enemystr.Dequeue();
                newobj.transform.position = newo.transform.position;
                newobj.transform.SetParent(newo.transform);
                newobj.SetActive(true);
                //newobj.GetComponent<EnemyScripts>().animstarted = false;
                for (int c = 0; c < 4; c++)
                {
                    newobj.transform.GetChild(c).gameObject.SetActive(true);
                    Debug.Log(newobj.name);
                }

            }
            else
            {
                GameObject newobj = Instantiate(pool.enemies[20], sp, Quaternion.identity);
                newobj.transform.position = newo.transform.position;
                newobj.transform.SetParent(newo.transform);

            }
        }
        else
        {
            if (pool.enemylist[r].enemystr.Count > 0)
            {
                GameObject newobj = pool.enemylist[r].enemystr.Dequeue();
                newobj.transform.position = sp;
                newobj.GetComponent<EnemyScripts>().animstarted = false;
                newobj.SetActive(true);
            }
            else
            {
                GameObject newobj = Instantiate(pool.enemies[r], sp, Quaternion.identity);
                pool.enemylist[r].enemystr.Enqueue(newobj);
                newobj.transform.parent = pool.transform;
            }
        }         
        if (time2-time>=1f)
        {
            
            time2 = time;           
            if (lvl<pool.enemylist.Count)
            {
                lvl++;              
            }
        }
        StartCoroutine(spawn());


    }
}
