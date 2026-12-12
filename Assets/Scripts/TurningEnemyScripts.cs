using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurningEnemyScripts : MonoBehaviour
{
    public ObjectPoolling pool;
    
    public void Start()
    {
        pool=GameObject.Find("enemy object pooling").GetComponent<ObjectPoolling>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
       
        if (collision.CompareTag("arrow"))
        {
            pool.enemylist[20].enemystr.Enqueue(gameObject);
            gameObject.SetActive(false);
        }

    }
}
