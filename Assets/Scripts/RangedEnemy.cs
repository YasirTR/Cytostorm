using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RangedEnemy : MonoBehaviour
{
    public EnemyScripts Scripts;
    public GameObject bullet;
    public float attacktime;
    public bool attacking;

    private void Start()
    {
        StartCoroutine(attack());
       
    }
    IEnumerator attack()
    {
        yield return new WaitForSeconds(attacktime);
        if (attacking)
        {
            GameObject newbullet = Instantiate(bullet);
            newbullet.transform.position = transform.position;
            newbullet.GetComponent<Rigidbody2D>().MoveRotation(transform.localRotation);
            newbullet.GetComponent<Rigidbody2D>().AddForce(Scripts.direction * 100);            
        }
      
        StartCoroutine(attack());
    }
}
