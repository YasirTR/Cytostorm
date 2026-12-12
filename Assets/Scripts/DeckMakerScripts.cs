using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Unity.VisualScripting;
using System.Collections.Generic;
using System;

public class DeckMakerScripts : MonoBehaviour
{
    public float speed,movefactor;
    bool opening;
    public Vector2 pos,stoppos;
    public TextMeshProUGUI diretiont;
    public GameObject idlecard;
    public List<GameObject> cards;
    public List<int> deck;
    public DataBase db,db2;
    Color col = new Color32(200, 200, 200, 255);
    void Start()
    {
        pos = transform.position;
        
               
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void deckselect(int decknumber)  
    {
        switch (decknumber)
        {

            case 0:
                
                if (db.lvl.Count<=0)
                {
                    db.lvl = new List<int>(db2.lvl);
                    db2.lvl = new List<int>();
                    
                }
                deck = new List<int>(db.lvl);
                for (int i = 0; i < cards.Count; i++)
                {
                    cards[i].transform.parent.gameObject.SetActive(false);
                }
                for (int i = 0; i < deck.Count; i++)
                {
                    
                    if (i < cards.Count)
                    {
                        cards[i].transform.parent.GetComponent<MenüCardScripts>().num = deck[i];
                        cards[i].transform.parent.GetComponent<MenüCardScripts>().a = 1;
                        cards[i].transform.parent.GetComponent<MenüCardScripts>().settext();
                        cards[i].transform.parent.gameObject.SetActive(true);
                        
                    }
                    else
                    {
                        GameObject newcard = Instantiate(cards[0].transform.parent.gameObject);
                        newcard.transform.SetParent(cards[0].transform.parent.parent);
                        cards.Add(newcard);
                        newcard.GetComponent<MenüCardScripts>().num = deck[i];
                        newcard.GetComponent<MenüCardScripts>().a = 1;
                        newcard.SetActive(true);
                        newcard.GetComponent<MenüCardScripts>().settext();


                    }
                }
                break;

            case 1:
                if (db.lvl.Count>0)
                {
                    db2.lvl = new List<int>(db.lvl);
                    db.lvl = new List<int>();
                }
                
                break;

                case 2:

                if (db.lvl.Count <= 0)
                {
                    db.lvl = new List<int>(db2.lvl);
                    db2.lvl = new List<int>();

                }
                deck = new List<int>(db.lvl);

                break;
                    
            default: break;
        }

    }
    public void addcardtodeck()
    {
       
       
    }

    public void openclosebutton()
    {
        if (!opening)
        {
            opening = true;
            speed *= -1;
            StartCoroutine(windowopne_close());
            if (speed>0)
            {
                diretiont.text = ">";
            }
            else
            {
                diretiont.text = "<";

            }
        }

    }

    IEnumerator windowopne_close()
    {

        float speed2 = math.abs(speed);
        yield return new WaitForSeconds(speed2);
        if (opening)
        {
            pos.x -= movefactor * speed;
            transform.position = pos;
            if (speed > 0)
            {
             
                if (pos.x < stoppos.y)
                {
                    opening = false;
                }
                else
                {
                    StartCoroutine(windowopne_close());
                }
            }
            else
            {
                if (pos.x > stoppos.x)
                {
                    opening = false;
                }
                else
                {
                    StartCoroutine(windowopne_close());
                }
            }
           
           
        }
        
      

    }
}
