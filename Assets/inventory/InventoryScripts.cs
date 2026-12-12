using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryScripts : MonoBehaviour
{

    [Serializable]
    public struct slot
    {
        public int count;
        public int type;
        public Image image;
    }

    public List<slot> slots;
    public Character_Controller cc;
    public int selectedslot;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            selectedslot = 0;
            cc.inhanditem = slots[0].type;
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2))
        {
            selectedslot = 1;
            cc.inhanditem = slots[1].type;
        }
        if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3))
        {
            selectedslot = 2;
            cc.inhanditem = slots[2].type;
        }
        if (Input.GetKeyDown(KeyCode.Alpha4) || Input.GetKeyDown(KeyCode.Keypad4))
        {
            selectedslot = 3;
            cc.inhanditem = slots[3].type;
        }
        if (Input.GetKeyDown(KeyCode.Alpha5) || Input.GetKeyDown(KeyCode.Keypad5))
        {
            selectedslot = 4;
            cc.inhanditem = slots[4].type;
        }
        if (Input.GetKeyDown(KeyCode.Alpha6) || Input.GetKeyDown(KeyCode.Keypad6))
        {
            selectedslot = 5;
            cc.inhanditem = slots[5].type;
        }

        
    }

    
}
