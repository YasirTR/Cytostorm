using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

[Serializable]
public struct heros
{
    public float Damage, Healt,Speed,Attackspeed,Shield;
    
    public string hexcod;
    public heros(float damage,float healt,float speed,float attckspeed,float sheild,string hex)
    { 
        this.Damage = damage;
        this.Healt = healt;
        this.Speed = speed;
        this.Attackspeed = attckspeed;
        this.Shield = sheild;

        hexcod = hex;
    }

}
public class MainMenuScripts : MonoBehaviour
{
    public HeroSelectScript hs;
     public List<heros> heros;
    public TextMeshProUGUI[] texts;
    public DataBase db;
    void Start()
    {
        setherosinfo();        
    }


    public void setherosinfo()
    {
        int index = hs.heroselectednum;
        texts[0].text = "Damage: "+ heros[index].Damage.ToString();
        texts[1].text = "Healt: "+heros[index].Healt.ToString();
        texts[2].text = "Speed: "+heros[index].Speed.ToString();
        texts[3].text=  "Attack Speed: "+heros[index].Attackspeed.ToString();
        texts[4].text = "Shield: "+heros[index].Shield.ToString();
        db.lvlcost[0] = (int)(heros[index].Damage*10);
        db.lvlcost[1] = (int)(heros[index].Healt*10);
        db.lvlcost[2] = (int)(heros[index].Speed*10);
        db.lvlcost[3] = (int)(heros[index].Attackspeed*10);
        db.lvlcost[4] = (int)(heros[index].Shield*10);
        db.Names[0] = heros[index].hexcod;

    }

    public void playbutton()
    {
        Application.LoadLevel(1);
    }
    public void Howtoplay()
    {
        Application.LoadLevel(2);
    }
   
    public void quit()
    {
        Application.Quit();
    }
}
