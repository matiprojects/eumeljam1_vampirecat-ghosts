using System;
using UnityEngine;

public class LookAtCamScript : MonoBehaviour
{
    private void Awake()
    {
        Vector3 target = Camera.main.transform.position;
        Debug.Log(Camera.main);
        target.y = transform.position.y;
        target.z = -transform.position.z;
        transform.LookAt(target);
        
    }
    
    private void LateUpdate()
    {
        transform.rotation = Camera.main.transform.rotation;
    }
}
