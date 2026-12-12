using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MenuCardScripts : MonoBehaviour
{
    public TextMeshProUGUI namet, lvlt, costt, description;
    public Image Image1;        
    public DataBase db,deckbase;
    public int num,a;
    public GameObject deck;
    public DeckMakerScripts dms;

    void Start()
    {
       
    }

    private void OnEnable()
    {
        Image1.sprite = db.sprites[num];
        costt.text = db.lvlcost[num].ToString();
        lvlt.text = db.lvl[num].ToString();
        description.text = db.description[num];
        namet.text = db.Names[num];
    }

    public void settext()
    {
        Image1.sprite = db.sprites[num];
        costt.text = db.lvlcost[num].ToString();
        lvlt.text = db.lvl[num].ToString();
        description.text = db.description[num];
        namet.text = db.Names[num];
    }

    public void onclicked()
    {
        
        if (a == 0)
        {
            if (dms.deck.Count<25)
            {
                GameObject newcard = Instantiate(gameObject);
                newcard.GetComponent<MenuCardScripts>().a = 1;
                newcard.transform.SetParent(deck.transform);
                deckbase.lvl.Add(num);
                dms.deck.Add(num);
                //dms.cards.Add(newcard);
            }

        }
        else
        {
            if(dms.deck.Count>0)
            {
                dms.deck.Remove(num);                
                deckbase.lvl.Remove(num);
                Destroy(gameObject);

            }
        }

    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
