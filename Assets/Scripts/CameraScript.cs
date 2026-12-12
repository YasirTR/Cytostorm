using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraScript : MonoBehaviour
{
    public GameObject target;
    public float sens;
    Vector3 pos;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        pos = Vector2.Lerp(transform.position, target.transform.position, Time.deltaTime * sens);
        pos.z = -10;
        transform.position = pos;
    }
}
