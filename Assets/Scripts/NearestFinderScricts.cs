using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NearestFinderScricts : MonoBehaviour
{
    public CircleCollider2D cc;
    public float time1, radiusfactor;
    public EnemyScripts parent;
    void Start()
    {
        
    }
    private void OnEnable()
    {
        if (time1<=0)
        {
            time1 = 2;

        }
    }

    // Update is called once per frame
    void Update()
    {
        if (time1>0)
        {
            time1-=Time.deltaTime;
            cc.radius += Time.deltaTime * radiusfactor;
        }
        else
        {
            gameObject.SetActive(false);
        }
    }    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("enemy") && collision.gameObject!=gameObject)
        {
            parent.nearest = collision.gameObject;
            //parent.isfinded= true;
            //parent.Bouncingshot();
            gameObject.SetActive(false);
            
        }
    }


}
