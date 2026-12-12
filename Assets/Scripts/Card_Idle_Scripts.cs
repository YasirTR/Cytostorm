using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Card_Idle_Scripts : MonoBehaviour
{
    public int index;
    public int number;
    public Image Image1;
    public Char_Controller2 Controller2;
    public Deck_Scripts ds;
    public TextMeshProUGUI costtext, lvltext, description, nametext;
    public DataBase db;
    public bool isdragging,isselected=false;
    public GameObject playarea,selected;
    
    void Start()
    {
        playarea = ds.playarea;
        Controller2 = GameObject.Find("char").GetComponent<Char_Controller2>();
        index = transform.GetSiblingIndex();
        
        

    }
    private void OnEnable()
    {
        transform.SetSiblingIndex(index);
        gameObject.transform.localScale = new Vector3(1, 1, 1);
        
    }
    

    public void button()
    {
        Controller2.buycart(number);
        selected.SetActive(false);
        isselected = false;
    }

    public void ondragging()
    {
        isdragging= true;
        playarea.SetActive(true);
    }

    public void onmousebuttonup()
    {
        if (Controller2.Suger >= db.lvlcost[Controller2.int1[number]])
        {
            if (transform.position.x > 700 && transform.position.x < 1200 && transform.position.y < 850 && transform.position.y > 250)
            {
               
                    Controller2.buycart(number);
                //  gameObject.SetActive(false);
            }           
        }

        transform.SetSiblingIndex(index);
        isdragging = false;
        ds.hlg.enabled = true;

        playarea.SetActive(false);
     
    }
    public void SetText()
    {
        Controller2 = GameObject.Find("char").GetComponent<Char_Controller2>();
        int num = Controller2.int1[number];
        if (num==0)
        {
            gameObject.SetActive (false);
        }
        if (number<=Controller2.int1.Count)
        {
            Image1.sprite = db.sprites[num];
            costtext.text = db.lvlcost[num].ToString();
            lvltext.text = db.lvl[num].ToString();
            description.text = db.description[num];
            nametext.text = db.Names[num];
        }
        isselected = false;
        selected.gameObject.SetActive(false);
        transform.SetSiblingIndex(index);
        
    }



    public void SetScale(bool type)
    {
        //ds.hlg.enabled = true;
      
        if (type)
       {                                  
            if (isselected)
            {
                transform.SetSiblingIndex(index);
                transform.position = new Vector3(transform.position.x, 775, 0);

                ds.hlg.enabled = true;
                gameObject.transform.localScale = new Vector3(1, 1, 1);
                isselected = false;               
            }
            else
            {
                ds.hlg.enabled = false;
                transform.position += new Vector3(0, -100, 0);
                transform.SetAsLastSibling();
                gameObject.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
                isselected = true;
                             
            }
           
        }
        else
        {
            transform.SetSiblingIndex(index);
            transform.position = new Vector3(transform.position.x, 775, 0);
            if (isselected)
            {
                
                ds.hlg.enabled = true;
                gameObject.transform.localScale = new Vector3(1, 1, 1);               
                isselected = false;
              
            }          
        }

        selected.gameObject.SetActive(isselected);
    }
}
