using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class HeroSelectScript : MonoBehaviour
{

    public GameObject[] herosobj;
    public int heroselectednum;
    public float magnifactor,movespeed;
    public bool isrightclicked,ismagniactive,isend;
    public Vector2 movepos;   
    void Start()
    {
        movepos = transform.position;
        Debug.Log("start");
        StopAllCoroutines();
        StartCoroutine(changehero());
        Time.timeScale = 1;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void herotoLeft()
    {
        if (heroselectednum>0 && !ismagniactive)
        {
            heroselectednum--;
            isrightclicked = false;
            ismagniactive = true;
            movepos.x += 250;
            StartCoroutine(changehero());            
        }

    }
    public void herotoRight()
    {
        if(heroselectednum<herosobj.Length - 1 && !ismagniactive)
        {
            heroselectednum++;
            isrightclicked = true;
            ismagniactive = true;
            movepos.x -= 250;
             StartCoroutine(changehero());                        
        }

    }
    IEnumerator changehero()
    {
        Debug.Log("0");
        yield return new WaitForSeconds(magnifactor);
        Debug.Log("1");
        if(ismagniactive)
        {
            transform.position = Vector2.Lerp(transform.position, movepos, movespeed);
            herosobj[heroselectednum].transform.localScale = Vector3.Lerp(herosobj[heroselectednum].transform.localScale, 3 * Vector3.one, movespeed);

            if (isrightclicked)
            {
                Debug.Log("2");
                if (heroselectednum < herosobj.Length - 1)
                {
                    herosobj[heroselectednum + 1].transform.localScale = Vector3.Lerp(herosobj[heroselectednum + 1].transform.localScale, 2 * Vector3.one, movespeed);
                }

                if (heroselectednum > 0)
                {
                    herosobj[heroselectednum - 1].transform.localScale = Vector3.Lerp(herosobj[heroselectednum - 1].transform.localScale, 2 * Vector3.one, movespeed);
                }
            }
            else
            {
                Debug.Log("3");
                if (heroselectednum < herosobj.Length - 1)
                {

                    herosobj[heroselectednum + 1].transform.localScale = Vector3.Lerp(herosobj[heroselectednum + 1].transform.localScale, 2 * Vector3.one, movespeed);
                }

                if (heroselectednum > 1)
                {

                    herosobj[heroselectednum - 1].transform.localScale = Vector3.Lerp(herosobj[heroselectednum - 1].transform.localScale, 2 * Vector3.one, movespeed);
                }
            }
        }

        if (herosobj[heroselectednum].transform.localScale.x<=2.9f)
        {
            StartCoroutine(changehero());
            
            Debug.Log("4");
        }
        else
        {
            ismagniactive = false;
            Debug.Log("5");
        }









    }



}
