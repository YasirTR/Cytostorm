using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Deck_Scripts : MonoBehaviour
{
    public GameObject cardidle,playarea;
    public int number,handcount;
    public HorizontalLayoutGroup hlg;
    public List<Card_Idle_Scripts> deck;
    public Char_Controller2 cc;
    // Start is called before the first frame update
    void Start()
    {       
       
        for (int i = 0; i < handcount; i++)
        {
            GameObject newcard = Instantiate(cardidle);
            newcard.GetComponent<Card_Idle_Scripts>().number = number;
            newcard.GetComponent<Card_Idle_Scripts>().index=number;
            newcard.GetComponent<Card_Idle_Scripts>().ds = this;
            number++;
            newcard.transform.SetParent(transform);
            deck.Add(newcard.GetComponent<Card_Idle_Scripts>());
            newcard.SetActive(false);
        }
        if (number>3)
        {
            hlg.spacing = -number * 10;
        }
        else
        {
            hlg.spacing = -number * 5;
        }
        hlg.enabled= true;
        //transform.GetComponent<HorizontalLayoutGroup>().enabled = false;

    }


    public void selectcard()
    {
        for (int i = 0; i < 5; i++)
        {

        }
        
    }
    int number1, number2 = 5;
    private void Update()
    {
        #region selectcardwithnumber
        
        if (Input.GetKeyUp(KeyCode.Alpha1) || Input.GetKeyUp(KeyCode.Keypad1))
        {
            for (int i = 0; i < cc.cardinhand; i++)
            {
                if (i!=0)
                {
                    deck[i].SetScale(false);
                }
                else
                {
                    deck[0].SetScale(true);
                    number1 = 0;
                }
               
            }                       
           
        }
        if (Input.GetKeyUp(KeyCode.Alpha2) || Input.GetKeyUp(KeyCode.Keypad2))
        {
            if (cc.cardinhand<1)
            {
                deck[0].SetScale(true);
                number1 = 0;
            }
            else
            {
                for (int i = 0; i < cc.cardinhand; i++)
                {
                    if (i != 1)
                    {
                        deck[i].SetScale(false);
                    }
                    else
                    {
                        deck[1].SetScale(true);
                        number1 = 1;
                    }
                }

            }
           
           
        }
        if (Input.GetKeyUp(KeyCode.Alpha3) || Input.GetKeyUp(KeyCode.Keypad3))
        {
            
            if (cc.cardinhand<=2)
            {
                deck[cc.cardinhand-1].SetScale(true);
                number1 = cc.cardinhand-1;                
            }
            else
            {
                for (int i = 0; i < cc.cardinhand; i++)
                {
                    if (i != 2)
                    {
                        deck[i].SetScale(false);

                    }
                    else
                    {
                        deck[2].SetScale(true);
                        number1 = 2;
                    }
                }
            }
          
        }
        if (Input.GetKeyUp(KeyCode.Alpha4) || Input.GetKeyUp(KeyCode.Keypad4))
        {
           
            if (cc.cardinhand <= 3)
            {
                deck[cc.cardinhand-1].SetScale(true);
                number1 = cc.cardinhand - 1;
            }
            else
            {
                for (int i = 0; i < cc.cardinhand; i++)
                {
                    if (i != 3)
                    {
                        deck[i].SetScale(false);
                    }
                    else
                    {
                        deck[3].SetScale(true);
                        number1 = 3;
                    }
                }
            }
        }
        if (Input.GetKeyUp(KeyCode.Alpha5) || Input.GetKeyUp(KeyCode.Keypad5))
        {
           
            if (cc.cardinhand <= 4)
            {
                deck[cc.cardinhand-1].SetScale(true);
                number1 = cc.cardinhand - 1;
                
            }
            else
            {
                for (int i = 0; i < cc.cardinhand; i++)
                {
                    if (i != 4)
                    {
                        deck[i].SetScale(false);
                    }
                    else
                    {
                        deck[4].SetScale(true);
                        number1 = 4;

                    }
                }
            }
        }
        if (Input.GetKeyUp(KeyCode.Alpha6) || Input.GetKeyUp(KeyCode.Keypad6))
        {
           
            if (cc.cardinhand <= 5)
            {
                deck[cc.cardinhand-1].SetScale(true);
                number1 = cc.cardinhand - 1;
            }
            else
            {
                for (int i = 0; i < cc.cardinhand; i++)
                {
                    if (i != 5)
                    {
                        deck[i].SetScale(false);
                    }
                    else
                    {
                        deck[5].SetScale(true);
                        number1 = 5;
                    }
                }
            }
        }
        if (Input.GetKeyUp(KeyCode.Alpha7) || Input.GetKeyUp(KeyCode.Keypad7))
        {
            if (cc.cardinhand <= 6)
            {
                deck[cc.cardinhand - 1].SetScale(true);
                number1 = cc.cardinhand - 1;
            }
            else
            {
                for (int i = 0; i < cc.cardinhand; i++)
                {
                    if (i != 6)
                    {
                        deck[i].SetScale(false);
                    }
                    else
                    {
                        deck[6].SetScale(true);
                        number1 = 6;

                    }
                }


            }


        }       
        #endregion

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            
            if (number1 < cc.cardinhand)
            {
                deck[number1].button();
                deck[number1].selected.SetActive(false);
                cc.deck1[deck[number1].number] = 0;
                number1 = number2;
            }
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            
            destroycard();
            fixdeck();
           
        }
    }
    public void addnewcard()
    {
        handcount++;
        number2++;
        GameObject newcard = Instantiate(cardidle);
        newcard.GetComponent<Card_Idle_Scripts>().number = number;
        newcard.GetComponent<Card_Idle_Scripts>().index = number;
        newcard.GetComponent<Card_Idle_Scripts>().ds = this;        
        newcard.transform.SetParent(transform);
        deck.Add(newcard.GetComponent<Card_Idle_Scripts>());
        newcard.SetActive(false);
        number++;
        fixdeck();
    }
    public void destroycard()
    {
        if (number1 < deck.Count)
        {
            Debug.Log(deck[number1].gameObject.name);
            cc.int1[number1] = 0;
            deck[number1].isselected = false;
            deck[number1].selected.SetActive(false);
            deck[number1].gameObject.SetActive(false);
        }
        number1 = number2;
    }
    public void fixdeck()
    {
        for (int i = 0; i < cc.int1.Count; i++)
        {
            if (cc.int1[i] == 0)
            {
                cc.int1.RemoveAt(i);
            }
        }
        cc.cardinhand=cc.int1.Count;
        hlg.spacing = -number * 9;
       
        for (int i = 0; i < deck.Count; i++)
        {
            deck[i].gameObject.SetActive(false);          
        }
        for (int i = 0; i < cc.cardinhand; i++)
        {
          
            deck[i].gameObject.SetActive(true);
            deck[i].SetText();
        }
        hlg.enabled = true;
    }
  
}
