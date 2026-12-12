using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;
using System.Reflection;


public class Char_Controller2 : MonoBehaviour
{
    [Header("value")]
    public float Suger,atp,time1,atpcost,atplimit;
    public TextMeshProUGUI[] texts;
    public TextMeshProUGUI deckcounttext;
    public int cardinhand;
    [Space(10)]
    [Header("wait")]
    public List<string> waitcause;
    public List<float> waittimes, waitercount;
    [Space(10)]
    [Header("deck")]
    public List<int> deck1, int1,deck2;
    public GameObject deckobj;
    Character_Controller _Mychar;
    public Deck_Scripts ds;
    [Space(10)]
    [Header("database")]
    public DataBase db,deckbase,db1;
    public GameObject createdcard;
    float zonetime;
    public bool isfirsttime,isdeckrandom;
    public List<int> specialnumber;
    public ModeChangeScripts mode;
    void Start()
    {
        StartCoroutine(waiter());

        Suger = 10;
        atp = 5;
        time1=1f;
        atplimit = 20;               
        ds = GameObject.Find("Deck").GetComponent<Deck_Scripts>();
        _Mychar = gameObject.GetComponent<Character_Controller>();
        
        deck1 = new List<int>(deckbase.lvl);
        int r = 0;
        if (deckbase.lvl.Count<=1)
        {
            for (int i = 0; i < 25; i++)
            {
             
                do
                {
                  r= UnityEngine.Random.Range(0, db.lvl.Count);

                }
                while (specialnumber.Contains(r));
                deck1.Add(r);
            }
        }
        if (isfirsttime)
        {
            db.lvlcost = new List<int>(db1.lvlcost);
            db.lvl = new List<int>(db1.lvl);

        }
    }

    public void mouseondeck()
    {
        deckcounttext.text = deck1.Count.ToString();
    }
    public void buycart(int number)
    {
        bool isactive=false;
        int num = int1[number];
        if (Suger >= db.lvlcost[num])
        {
            cardinhand--;
            switch (num)
            {
                case 1:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    atpcost += 0.1f;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    _Mychar.speed += db.lvl[num] * 0.2f;
                    if (mode.isModeactive)
                    {
                        mode.speed+= db.lvl[num] * 0.2f;
                    }

                    break;
                case 2:
                    _Mychar.healt += 5;
                    _Mychar.maxhealt += 5;
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    if (mode.isModeactive)
                    {
                        mode.maxhealt += 5;
                    }
                    break;
                case 3:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    _Mychar.firecost += 0.02f;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    _Mychar.damage += db.lvl[num] * 0.2f;
                    if (mode.isModeactive)
                    {
                        mode.damage+= db.lvl[num] * 0.2f;
                        mode.firecost += 0.02f;
                    }
                    break;
                case 4:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                   _Mychar. regenationfactor += db.lvl[num] * 0.03f;
                    if (mode.isModeactive)
                    {
                        mode.regenationfactor= db.lvl[num] * 0.03f;
                    }
                    break;
                case 5:

                    _Mychar.healt += 10 * db.lvl[num] / 3;
                    if (_Mychar.healt > _Mychar.maxhealt)
                    {
                        _Mychar.healt = _Mychar.maxhealt;
                    }
                    int1[number] = 0;
                    // atp -= 2;
                    Suger -= db.lvlcost[num];
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                   
                    break;
                case 6:
                    Suger -= db.lvlcost[num];
                    deck1.Add(7);
                    deck1.Add(7);
                    deck1.Add(7);
                    _Mychar.zone.SetActive(true);
                    _Mychar.zonetype = "poison";
                    int1[number] = 0;
                    atpcost += 0.2f;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    zonetime = 2.5f * db.lvl[num];
                    _Mychar.posiondamage += 0.1f * db.lvl[num];
                    _Mychar.shiel += 0.02f * db.lvl[num];
                    _Mychar.zone.transform.localScale = db.lvl[num] * Vector3.one * 2;
                    if (mode.isModeactive)
                    {
                        mode.posiondamage+= 0.1f * db.lvl[num];
                        mode.shiel += 0.02f * db.lvl[num];
                    }
                    StartCoroutine(timeofzone());
                    break;
                case 7:
                    Suger -= db.lvlcost[num];
                    _Mychar.zone.SetActive(true);
                    _Mychar.zonetype = "poison";
                    int1[number] = 0;
                    //db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    zonetime = 4 * db.lvl[6];
                    _Mychar.shiel += 0.02f * db.lvl[6];
                    StartCoroutine(timeofzone());
                    atpcost += 0.2f;
                    if (mode.isModeactive)
                    {
                        mode.posiondamage += 0.1f * db.lvl[num];
                        mode.shiel += 0.02f * db.lvl[num];
                    }
                    break;
                case 8:
                    Suger -= db.lvlcost[num];
                    deck1.Add(9);
                    deck1.Add(9);
                    deck1.Add(9);
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    atp += 3 * db.lvl[num];
                    break;
                case 9:
                    Suger -= db.lvlcost[num];
                    atp += db.lvl[8] * 3;
                    int1[number] = 0;
                    //db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    break;
                case 10:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    atplimit += db.lvl[num] * 10;
                    break;
                case 11:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    _Mychar.shiel += 0.03f * db.lvl[num];
                    if (mode.isModeactive)
                    {
                        
                        mode.shiel += 0.03f * db.lvl[num];
                    }
                    break;
                case 12:
                    if (waitcause.Count>0)
                    {
                        for (int i = 0; i < waitercount.Count; i++)
                        {
                            if (waitcause[i] == "ghost")
                            {
                                waittimes[i] += 5;
                                gameObject.layer = 8;
                                isactive = true;
                            }
                        }

                    }                    
                    if (!isactive)
                    {
                        waittimes.Add(5);
                        waitcause.Add("ghost");
                        waitercount.Add(0);
                        gameObject.layer = 8;
                    }
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    break;
                case 13:                   
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    waitcause.Add("attackaround");
                    waittimes.Add(0.1f);
                    waitercount.Add((int)MathF.Round(db.lvl[3] / 3));
                    break;
                case 14:
                    if (waitcause.Count > 0)
                    {
                        for (int i = 0; i < waitercount.Count; i++)
                        {
                            if (waitcause[i] == "attackspeedup")
                            {

                                waittimes[i] = 6;
                                _Mychar.attackspeed -= db.lvl[19] * 0.1f;
                                waitcause[i] += 1;
                                isactive = true;
                            }
                        }
                    }
                    if (!isactive)
                    {
                        waitcause.Add("attackspeedup");
                        waittimes.Add(6f);
                        _Mychar.attackspeed -= db.lvl[19] * 0.1f;
                        waitercount.Add(0);
                    }
                    if (mode.isModeactive)
                    {
                        mode.attackspeed -= db.lvl[19] * 0.1f;
                    }
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                   
                    break;
                case 15:
                    if (waitcause.Count>0)
                    {
                        for (int i = 0; i < waitercount.Count; i++)
                        {
                            if (waitcause[i] == "")
                            {
                                waittimes[i] += 3 - 0.1f * db.lvl[6];
                                waitercount[i] += db.lvl[6] + 1;
                                isactive = true;
                            }
                        }
                    }                   
                    if (!isactive)
                    {
                        waitcause.Add("randompoison");
                        waittimes.Add(3 - 0.1f * db.lvl[6]);
                        waitercount.Add(db.lvl[6] + 1);
                    }
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;                   
                    break;
                case 16:
                    Suger -= 2;
                    int1[number] = 0;
                    waittimes.Add(1);
                    waitercount.Add(1);
                    waitcause.Add("collectcard");
                    _Mychar.collectcard = transform;
                    break;
                case 17:

                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    _Mychar.firecost += 0.01f;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    _Mychar.lifesteal += db.lvl[num] * 0.009f;
                    if (mode.isModeactive)
                    {
                        mode.lifesteal += db.lvl[num] * 0.009f;
                    }
                    break;
                case 18:
                    for (int i = 0; i < waitercount.Count; i++)
                    {
                        if (waitcause[i]=="")
                        {
                            waittimes[i]+=(db.lvl[11] * 2);
                            waitercount[i] += 1;
                            _Mychar.shiel += db.lvl[11] * 0.2f;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waitcause.Add("thornyskin");
                        waittimes.Add(db.lvl[11] * 2);
                        waitercount.Add(0);
                        _Mychar.shiel += db.lvl[11] * 0.2f;
                    }
                    if (mode.isModeactive)
                    {
                        mode.shiel += db.lvl[11] * 0.2f;
                    }
                    Suger -= 2;
                    int1[number] = 0;
                   
                    break;
                case 19:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    _Mychar.attackspeed -= 0.05f;
                    db.lvl[num]++;
                    db.lvlcost[num]++;
                    if (mode.isModeactive)
                    {
                        mode.attackspeed -= 0.05f;
                    }
                    break;
                case 20:
                    float sclaef = _Mychar.turnpoint.transform.localScale.x;
                    _Mychar.turnpoint.SetActive(true);
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i]=="turning")
                        {                          
                            waittimes[i]+= (db.lvl[num] /2)+2;
                            _Mychar.turnspeed += db.lvl[num] * 0.1f;
                            _Mychar.turnpoint.transform.localScale = Vector3.one * (sclaef + 0.2f);
                            isactive = true;
                            float angleStep = (360f / db.lvl[num]+1);

                            for (int a = 0; a < db.lvl[num]+1; a++)
                            {
                                float angle = a * angleStep * Mathf.Deg2Rad;
                                Vector2 position = new Vector2(
                                    transform.position.x + 2 * Mathf.Cos(angle),
                                    transform.position.y + 2 * Mathf.Sin(angle)
                                );
                                if (_Mychar.turningobjes.Count < a)
                                {
                                    _Mychar.turningobjes.Add(Instantiate(_Mychar.turningobjes[a], position, Quaternion.identity));
                                    _Mychar.turningobjes[a].SetActive(true);
                                    _Mychar.turningobjes[a].transform.SetParent(_Mychar.turnpoint.transform);
                                    Debug.Log("1");

                                }
                                else
                                {
                                    _Mychar.turningobjes[a].SetActive(true);
                                    _Mychar.turningobjes[a].transform.position = position;
                                    Debug.Log("2");
                                }
                            }
                        }
                    }
                    if (!isactive)
                    {
                        _Mychar.turning = true;
                        waittimes.Add((db.lvl[num] / 2) + 2);
                        _Mychar.turnspeed += db.lvl[num] * 0.1f;
                        _Mychar.turnpoint.transform.localScale = Vector3.one * (sclaef + 0.2f);
                        waitercount.Add(0);
                        waitcause.Add("turning");
                        float angleStep = 360f / (db.lvl[num]+1);

                        for (int a = 0; a < db.lvl[num]+1; a++)
                        {
                            float angle = a * angleStep * Mathf.Deg2Rad;
                            Vector2 position = new Vector2(
                                transform.position.x + 2 * Mathf.Cos(angle),
                                transform.position.y + 2 * Mathf.Sin(angle)
                            );
                            if (_Mychar.turningobjes.Count< a)
                            {
                                _Mychar.turningobjes.Add(Instantiate(_Mychar.turningobjes[a], position, Quaternion.identity));                               
                                _Mychar.turningobjes[a].SetActive(true);
                                _Mychar.turningobjes[a].transform.SetParent(_Mychar.turnpoint.transform);                                
                            }
                            else
                            {
                                _Mychar.turningobjes[a].SetActive(true);
                                _Mychar.turningobjes[a].transform.position = position;                                
                            }
                        }
                    }
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;                                                                                    
                    db.lvl[num]++;
                    db.lvlcost[num]++;                    
                    break;
                case 21:
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i] == "fire*")
                        {
                            waittimes[i] += db.lvl[num] * 3;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waittimes.Add(db.lvl[num] * 3);
                        waitercount.Add(0);
                        waitcause.Add("fire*");
                        _Mychar.firetype = "fire";
                    }
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num]++;
                    break;
                case 22:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;                    
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    _Mychar.sugerfactor += 0.05f;

                    break;
                case 23:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num];
                    _Mychar.hammerpower += 0.2f;
                    if (mode.isModeactive)
                    {
                        mode.hammerpower += 0.2f;
                    }
                    break;
                case 24:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;                                     
                    _Mychar.gameObject.transform.GetChild(3).transform.localScale= Vector3.one * ((db.lvl[num]*0.5f)+2f);
                    _Mychar.gameObject.transform.GetChild(3).gameObject.SetActive(true);                    
                    
                    break;
                case 25:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num]*2;
                    _Mychar.attackcount++;
                    _Mychar.firecost += 0.01f;
                    if (mode.isModeactive)
                    {
                        mode.firecost += 0.01f;
                    }
                    break;
                case 26:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num] * 2;
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i] == "Bouncing")
                        {
                            waittimes[i] +=( db.lvl[num] * 2)+2;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waittimes.Add((db.lvl[num] * 2)+2);
                        waitercount.Add(0);
                        waitcause.Add("Bouncing");
                        _Mychar.isBouncing = true;
                    }
                    break;
                case 27:
                    if (ds.handcount<7)
                    {
                        Suger -= db.lvlcost[num];
                        int1[number] = 0;
                        db.lvl[num]++;
                        db.lvlcost[num] = db.lvl[num] * 2;
                        ds.addnewcard();
                    }
                    
                    break;
                case 28:                   
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num] * 2;
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i] == "mode1")
                        {
                            waittimes[i] += (db.lvl[num] * 5) + 5;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waittimes.Add((db.lvl[num] * 5) + 5);
                        waitercount.Add(0);
                        waitcause.Add("mode1");
                        mode.changeMode("tiger");
                        mode.isModeactive = true;
                        
                    }
                    break;
                case 29:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num] * 2;
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i] == "mode2")
                        {
                            waittimes[i] += (db.lvl[num] * 5) + 5;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waittimes.Add((db.lvl[num] * 5) + 5);
                        waitercount.Add(0);
                        waitcause.Add("mode2");
                        mode.changeMode("bear");
                        mode.isModeactive = true;
                        
                    }
                    break;
                case 30:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num] * 2;
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i] == "mode3")
                        {
                            waittimes[i] += (db.lvl[num] * 5) + 5;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waittimes.Add((db.lvl[num] * 5) + 5);
                        waitercount.Add(0);
                        waitcause.Add("mode3");
                        mode.changeMode("turtle");
                        mode.isModeactive = true;
                        
                    }
                    break;
                case 31:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num] * 2;
                    for (int i = 0; i < waitcause.Count; i++)
                    {
                        if (waitcause[i] == "mode4")
                        {
                            waittimes[i] += (db.lvl[num] * 5) + 5;
                            isactive = true;
                        }
                    }
                    if (!isactive)
                    {
                        waittimes.Add((db.lvl[num] * 5) + 5);
                        waitercount.Add(0);
                        waitcause.Add("mode4");
                        mode.changeMode("snake");
                        mode.isModeactive = true;
                    }
                    break;
                    /*
                    case 32:
                    Suger -= db.lvlcost[num];
                    int1[number] = 0;
                    db.lvl[num]++;
                    db.lvlcost[num] = db.lvl[num] * 2;
                    break;
                    */
                default:
                    Debug.Log("defult");
                    break;
            }
            ds.fixdeck();
        }
        else
        {
            ds.fixdeck();            
        }

    }
    public int newcardid;
    public void Creatnewcard(int num)
    {
        if (createdcard.activeSelf)
        {
            adddeck();
        }

        MenuCardScripts newcard = createdcard.GetComponent<MenuCardScripts>();
        if (num<=0)
        {
            if (Suger>0)
            {
                List<int> intl = new List<int>();
                for (int i = 0; i < db.lvl.Count; i++)
                {
                    if (db.lvl[i] >= 3)
                    {
                        intl.Add(i);
                    }
                }
                int b = UnityEngine.Random.Range(0, intl.Count);
                if (intl.Count>0)
                {
                    newcard.num = db.specialcards[intl[b]];
                    newcard.settext();
                    newcardid = db.specialcards[intl[b]];
                    if (intl.Count > 0)
                    {
                        createdcard.SetActive(true);
                        Suger -= 1;
                    }
                }
               
            }
           
        }
        else
        {
            newcard.num = num;
            newcard.settext();
            newcardid = num;
            createdcard.SetActive(true);

        }
      
       
    }
    public void adddeck()
    {   
        deck1.Add(newcardid);
        createdcard.SetActive(false);       
    }

    public void addhand()
    {
        if (cardinhand<ds.deck.Count)
        {
            int1.Add(newcardid);
            createdcard.SetActive(false);
            cardinhand++;           
            ds.fixdeck();
        }
       
    }
    IEnumerator timeofzone()
    {
        yield return new WaitForSeconds(zonetime);
        _Mychar.zone.SetActive(false);
        atpcost -= 0.2f;
        _Mychar.shiel-= 0.02f * db.lvl[6];

    }
   
    public void getcart(int num)
    {    
      
      
        if (num+int1.Count<=ds.handcount && num<=Suger)
        {                    
            for (int i = 0; i < num; i++)
            {
                int a = UnityEngine. Random.Range(0, deck1.Count);
                int1.Add(deck1[a]);
                deck1.RemoveAt(a);
                cardinhand++;              

            }
            if (time1>0)
            {
                Suger -= num;
            }           
        }
        else
        {
            int b = ds.handcount - int1.Count;
            if (b>0 && Suger>= b)
            {
                for (int i = 0; i < b; i++)
                {
                    int a = UnityEngine.Random.Range(0, deck1.Count);
                    int1.Add(deck1[a]);
                    deck1.RemoveAt(a);
                    cardinhand++;
                }
                if (time1 > 0)
                {
                    Suger -= num;
                }                
            }
        }
        cardinhand = int1.Count;
        ds.fixdeck();
    }
    IEnumerator waiter()
    {
        yield return new WaitForSeconds(0.5f);
        int b = 0;

        if (waitcause.Count>1)
        {
            for (int i = 0; i < waittimes.Count; i++)
            {
                waittimes[i] -= 0.5f;
                if (waittimes[i]<=0)
                {                    
                    checkwait(i-b);
                    b++;
                }
            }
        }   
        else if(waitcause.Count!=0)
        {
            waittimes[0] -= 0.5f;
            if (waittimes[0] <= 0)
            {
                checkwait(0);
            }
        }
        StartCoroutine(waiter());
    }
    public void waitswitch(int index)
    {
        string a = waitcause[index].Substring(0, 4);
        if (a == "mode")
        {
            mode.isModeactive = false;
            mode.changeMode("back");
            
        }
        else
        {
            switch (waitcause[index])
            {
                case "ghost":
                    gameObject.layer = 6;
                    break;
                case "attackaround":
                    int bulletcount = db.lvl[3] * 2;
                    for (int i = 0; i < bulletcount; i++)
                    {
                        float angle = i * (360 / bulletcount);
                        float bulletDirX = Mathf.Cos(angle * Mathf.Deg2Rad);
                        float bulletDirY = Mathf.Sin(angle * Mathf.Deg2Rad);
                        Vector3 bulletDirection = new Vector3(bulletDirX, bulletDirY, 0f);
                        GameObject newbull = null;
                        if (_Mychar.pool.arrowqueue.Count > 0)
                        {
                            newbull = _Mychar.pool.arrowqueue.Dequeue();
                            newbull.SetActive(true);

                        }
                        else
                        {
                            newbull = Instantiate(_Mychar.pool.arrow, transform.position, Quaternion.identity);
                            newbull.transform.parent = _Mychar.pool.transform;
                        }
                        newbull.GetComponent<Arrow_Script>().cc = _Mychar;
                        newbull.GetComponent<Arrow_Script>().damage = _Mychar.damage * 1.1f;
                        newbull.transform.rotation = Quaternion.Euler(0, 0, angle);
                        //Vector2 rot = new Vector2()
                        newbull.GetComponent<Rigidbody2D>().AddForce(bulletDirection * 1000);
                    }
                    break;
                case "attackspeedup":
                    _Mychar.attackspeed += db.lvl[19] * 0.1f;
                    waittimes[index] = 6;
                    if (mode.isModeactive)
                    {
                       _Mychar.attackspeed += db.lvl[19] * 0.1f;
                    }
                    break;
                case "randompoison":
                    Vector2 randompos = transform.position + new Vector3(UnityEngine.Random.Range(1, 10), UnityEngine.Random.Range(1, 10), 0);
                    GameObject newposionarea = Instantiate(_Mychar.posionareaobj, randompos, Quaternion.identity);
                    newposionarea.GetComponent<PosionAreaScripts>().durability = db.lvl[6] * 2;
                    newposionarea.GetComponent<PosionAreaScripts>().damage = db.lvl[6] / 2;
                    break;
                case "collectcard":
                    _Mychar.collectcard = false;
                    break;
                case "thornyskin":
                    _Mychar.shiel -= db.lvl[11] /1.2f;
                    if (mode.isModeactive)
                    {
                        mode.shiel += db.lvl[11] / 1.2f;
                    }
                    break;
                case "turning":
                    _Mychar.turning = false;
                    _Mychar.turnpoint.SetActive(false);
                    Debug.Log("turning off");
                    break;
                case "fire*":
                    _Mychar.firetype = "";
                    break;
                case "Bouncing":
                    _Mychar.isBouncing = false;
                    break;
                case "":

                    break;
                default:
                    break;
            }
        }
       
    }
    public void checkwait(int index)
    {            
        if (waitercount[index]>1)
        {
            waitswitch(index);
            waitcause.RemoveAt(index);
            waittimes.RemoveAt(index);
            waitercount[index] -= 1;
            if (waitercount[index]<=0)
            {
                waitercount.RemoveAt(index);
            }
        }
        else
        {
            waitswitch(index);
            waitcause.RemoveAt(index);
            waittimes.RemoveAt(index);
            waitercount.RemoveAt(index);
        }
       
    }
    // Update is called once per frame
    void Update()
    {        
        atp -= Time.deltaTime*atpcost;
        if ( atp < 0 )
        {
            if (atp<-1)
            {
                _Mychar.healt -= 1;
                atp += 1;
            }
            _Mychar.healt -= 1;
            atp += 1;

        }
        if (atp>atplimit)
        {
            atp = atplimit;
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            getcart(1);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            if (createdcard.activeSelf)
            {
                addhand();
            }
           
        }
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (createdcard.activeSelf)
            {
                adddeck();
            }
        }

        //texts[0].text=_Mychar.speed.ToString();
        texts[0].text="ATP: "+atp.ToString("f1")+"/"+atplimit.ToString("F1");
        int sugerint = (int)Suger;
        texts[1].text="Suger: "+sugerint.ToString("F0");

        texts[2].text=  "Time"+time1.ToString("f1");

        if (time1>0)
        {
            time1-= Time.deltaTime;
        }
        else
        {
            time1 = 60;
            getcart(2);
        }
        if (_Mychar.regenationfactor>0 && _Mychar.healt<_Mychar.maxhealt)
        {
            _Mychar.healt +=_Mychar. regenationfactor * Time.deltaTime;
            atp -= Time.deltaTime * (_Mychar.regenationfactor/2);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Suger"))
        {
            Suger++;
            Destroy(collision.gameObject);
        }

        if (collision.CompareTag("newcard"))
        {
            Creatnewcard(Convert.ToInt32( collision.gameObject.name));
            Destroy(collision.gameObject);
        }
    }
    }
