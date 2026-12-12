using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectPoolling : MonoBehaviour
{
    [Serializable]
    public struct enemystruck
    {
        public Queue<GameObject> enemystr;
        public enemystruck(bool init = true)
        {
            enemystr = new Queue<GameObject>();
        }

    }

    public GameObject arrow;
    public GameObject[] enemies;
    //20 = enemy circle
    public List<enemystruck> enemylist;
    public int arrowcount;  
    public int[] enemiescount;  
    public Queue<GameObject> arrowqueue = new Queue<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < arrowcount; i++)
        {
            GameObject newobj = Instantiate(arrow);     
            arrowqueue.Enqueue(newobj);
            newobj.SetActive(false);
            newobj.transform.parent = gameObject.transform;

        }

        for (int i = 0; i < enemiescount.Length; i++)
        {
            enemystruck mystruck = new enemystruck(true);
            for (int a = 0; a < enemiescount[i]; a++)
            {
                GameObject newobj = Instantiate(enemies[i]);
                mystruck.enemystr.Enqueue(newobj);
                newobj.SetActive(false);
                newobj.transform.parent = gameObject.transform;
            }
            enemylist.Add(mystruck);


        }
    }
   
}
