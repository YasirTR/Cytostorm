using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
//using System.Diagnostics;
using UnityEngine;

public class ModeChangeScripts : MonoBehaviour
{
    public bool isModeactive;
    public float speed, range, damage, healt, maxhealt, attackspeed, firecost, shiel, posiondamage, lifesteal,hammerpower, regenationfactor;
    public Character_Controller cc;
    void Start()
    {
        
    }
    public void changeMode(string mode)
    {        
        if (isModeactive)
        {
            cc.speed = speed;
            //cc.range = range;
            cc.damage = damage;
            //cc.healt = healt;
            cc.maxhealt = maxhealt;
            cc.attackspeed = attackspeed;
            cc.firecost = firecost;
            cc.shiel = shiel;
            cc.posiondamage = posiondamage;
            cc.lifesteal = lifesteal;
            cc.hammerpower = hammerpower;

            speed = 0;
            range = 0;
            damage = 0;
            healt = 0;
            maxhealt = 0;
            attackspeed = 0;
            firecost = 0;
            shiel = 0;
            hammerpower = 0;
        }
        switch (mode)
        {
            case "back":                             
                cc.speed =speed;
                //cc.range = range;
                cc.damage = damage;
                //cc.healt = healt;
                cc.maxhealt = maxhealt;
                cc.attackspeed = attackspeed;
                cc.firecost = firecost;
                cc.shiel = shiel;
                cc.posiondamage = posiondamage;
                cc.lifesteal = lifesteal;
                cc.hammerpower = hammerpower;

                speed = 0;
                range = 0;
                damage = 0;
                healt = 0;
                maxhealt = 0;
                attackspeed = 0;
                firecost = 0;
                shiel = 0;                
                hammerpower = 0;

                break;
            case "tiger":

                speed = cc.speed;
                damage = cc.damage;
                healt = cc.healt;
                maxhealt = cc.maxhealt;
                attackspeed = cc.attackspeed;
                firecost = cc.firecost;
                shiel = cc.shiel;
                regenationfactor = cc.regenationfactor;
                hammerpower = cc.hammerpower;                

                cc.speed *= 1.2f;
                //cc.damage *= 0.8f;
                cc.attackspeed *= 0.5f;
                cc.lifesteal *= 1.2f;
                cc.turnspeed *= 2;
                cc.hammerpower *= 0.75f;
                cc.firecost *= 0.85f;
                break;
            case "bear":                
                speed = cc.speed;
                damage = cc.damage;
                healt = cc.healt;
                maxhealt = cc.maxhealt;
                attackspeed = cc.attackspeed;
                firecost = cc.firecost;
                hammerpower = cc.hammerpower;

                cc.speed *= 0.9f;
                cc.damage *= 1.2f;
                cc.healt *= 1.5f;
                cc.maxhealt *= 1.5f;
                cc.attackspeed *= 1.2f;
                cc.firecost *= 1.1f;
                cc.hammerpower *= 1.3f;
                break;
            case "turtle":
                speed = cc.speed;
                damage = cc.damage;
                healt = cc.healt;
                maxhealt = cc.maxhealt;
                attackspeed = cc.attackspeed;
                firecost = cc.firecost;
                shiel = cc.shiel;
                regenationfactor = cc.regenationfactor;
                hammerpower = cc.hammerpower;

                cc.speed *= 0.5f;
                cc.damage *= 0.75f;
                cc.healt *= 1.3f;
                cc.maxhealt *= 1.3f;
                cc.attackspeed *= 1.5f;
                cc.shiel *= 10;
                cc.firecost *= 0.7f;
                cc.turnspeed *= 0.5f;
                cc.hammerpower *= 1.5f;
                cc.regenationfactor *= 2f;
                break;

            case "snake":
                speed = cc.speed;
                damage = cc.damage;                                
                attackspeed = cc.attackspeed;
                firecost = cc.firecost;   
                posiondamage = cc.posiondamage;

                cc.speed *= 1.5f;                                               
                cc.attackspeed *= 0.8f;                
                cc.firecost *= 0.85f;
                cc.posiondamage *= 2;
                Debug.Log("snake");
                break;
            default:
                
                /*
                speed = cc.speed;
                range = cc.range;
                damage = cc.damage;
                healt = cc.healt;
                maxhealt = cc.maxhealt;
                attackspeed = cc.attackspeed;
                firecost = cc.firecost;
                shiel = cc.shiel;
                posiondamage = cc.posiondamage;
                lifesteal = cc.lifesteal;
                turnspeed = cc.turnspeed;
                hammerpower = cc.hammerpower;
                */
                break;
        }


    }
   
}
