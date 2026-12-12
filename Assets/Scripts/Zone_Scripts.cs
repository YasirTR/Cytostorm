using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zone_Scripts : MonoBehaviour
{
    float damage;
    public Character_Controller controller;
    public List<GameObject> enemys;
    public bool attacking,ishammer;
    void Start()
    {
        
    }

    private void OnEnable()
    {
        if (!ishammer)
        {
            damage = controller.posiondamage;
           
            attacking = true;
        }
        StartCoroutine(attack());
    }

    private void OnDisable()
    {
        attacking = false;  
    }
    // Update is called once per frame
    void Update()
    {
       
    }

    IEnumerator attack()
    {
        yield return new WaitForSeconds(0.25f);
        if (ishammer)
        {
            yield return new WaitForSeconds(0.1f);
            gameObject.SetActive(false);
        }
        else
        {
           
            for (int i = 0; i < enemys.Count; i++)
            {
                
                if (enemys[i] != null)
                {
                    enemys[i].GetComponent<EnemyScripts>().getdamage(damage);
                    
                }
                else
                {
                    enemys.RemoveAt(i);
                }
            }
            StartCoroutine(attack());
        }                     
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("enemy"))
        {
            if (ishammer)
            {
                collision.GetComponent<EnemyScripts>().moveback(transform,5);
            }
            else
            {
                enemys.Add(collision.gameObject);
            }
          
            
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
