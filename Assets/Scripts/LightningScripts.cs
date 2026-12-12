using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LightningScripts : MonoBehaviour
{
    public Queue<LineRenderer> lightningque;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void setpos(Transform[] trans)
    {
        LineRenderer lr = lightningque.Dequeue();
        for (int i = 0; i < trans.Length; i++)
        {
            lr.SetPosition(i, trans[i].position);
        }
        
    }
}
