using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class FoodScripts : MonoBehaviour
{
   
    void Start()
    {
        int a = Random.Range(0, 6);
        switch (a)
        {
            case 0:
                tag = "magicfood";
                GetComponent<SpriteRenderer>().color = Color.blue;
                break;
            case 1:
                tag = "damagefood";
                GetComponent< SpriteRenderer>().color = Color.black;
                break;
            case 2:
                tag = "attackspeedfood";
                GetComponent<SpriteRenderer>().color = Color.yellow;
                break;
            case 3:
                tag = "speedfood";
                GetComponent<SpriteRenderer>().color = Color.white;
                break;
            case 4:
                tag = "rangefood";
                GetComponent<SpriteRenderer>().color = Color.green;
                break;

                case 5:
                tag = "healtfood";
                GetComponent<SpriteRenderer>().color = Color.red;
                break;
            default:
                break;

        }
    }

    // Update is called once per frame
    


}
