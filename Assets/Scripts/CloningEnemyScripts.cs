using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CloningEnemyScripts : MonoBehaviour
{
    public float time,cloningtime;
    public int cellnumber, numberofdivisions,maxdivision,number;    
    public GameObject[] newcell;
    public Transform newcelltransform1, newcelltransform2;
    public Animator animator;
    public Sprite sprite;
    public ObjectPoolling pool;
    void Start()
    {
        if (numberofdivisions<=maxdivision)
        {
            StartCoroutine(cloning());
        }
      pool = GameObject.Find("enemy object pooling").GetComponent<ObjectPoolling>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    IEnumerator cloning()
    {
        yield return new WaitForSeconds(time);
        animator.SetTrigger("start");
        yield return new WaitForSeconds(cloningtime);
        animator.ResetTrigger("start");
        numberofdivisions++;
        GameObject a,b = null;
        if (pool.enemylist[number].enemystr.Count>1)
        {
             a = pool.enemylist[number].enemystr.Dequeue();
            b = pool.enemylist[number].enemystr.Dequeue();
        }
        else
        {
            a = Instantiate(pool.enemies[number]);
            b = Instantiate(pool.enemies[number]);            
        }
        
        a.GetComponent<SpriteRenderer>().sprite = sprite;
        b.GetComponent<SpriteRenderer>().sprite = sprite;
        b.transform.position = newcelltransform1.position;
        a.transform.position = newcelltransform1.position;
        if (maxdivision>0)
        {
            a.GetComponent<CloningEnemyScripts>().numberofdivisions = maxdivision;
            a.GetComponent<EnemyScripts>().healt=GetComponent<EnemyScripts>().healt;
            b.GetComponent<CloningEnemyScripts>().numberofdivisions = maxdivision;
            b.GetComponent<EnemyScripts>().healt = GetComponent<EnemyScripts>().healt;
        }
        pool.enemylist[number].enemystr.Enqueue(gameObject);
        gameObject.SetActive(false);
    }
}
