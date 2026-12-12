using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PosionAreaScripts : MonoBehaviour
{
    public int durability;
    public float damage,time;
    public List<GameObject> enemys;
    void Start()
    {
        time = durability * 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    IEnumerator attack()
    {
        yield return new WaitForSeconds(0.25f);
        if (enemys.Count>0)
        {
            for (int i = 0; i < enemys.Count; i++)
            {
                enemys[i].GetComponent<EnemyScripts>().getdamage(damage/4);
                Debug.Log("hasar veriliyor");
                durability--;
            }
        }
        time -= 0.25f;
        if (durability < 1 || time<=0)
        {
            Destroy(gameObject);
        }
        StartCoroutine(attack());



    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            enemys.Add(collision.gameObject);
            StartCoroutine(attack());
            Debug.Log("hasar verildi");
            
            
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy"))
        {
            enemys.Remove(collision.gameObject);
        }

    }
}
