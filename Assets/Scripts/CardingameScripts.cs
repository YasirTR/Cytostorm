using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardingameScripts : MonoBehaviour
{
    public GameObject charobj;
    bool going;
    void Start()
    {
        charobj = GameObject.Find("char");   
    }
    
    // Update is called once per frame
    void Update()
    {
        if (charobj.GetComponent<Character_Controller>().collectcard)
        {
            going = true;
        }
        if (going)
        {
            transform.position = Vector3.Lerp(transform.position, charobj.transform.position, Time.deltaTime * 3);
        }
    }
}
