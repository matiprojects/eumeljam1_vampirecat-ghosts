using System;
using Unity.Cinemachine;
using UnityEngine;

public class CameraEffectManager : MonoBehaviour
{
    public static CameraEffectManager Instance;  
    
    private void Awake()
    {
        if (!Instance)
            Instance = this; 
        else 
            Destroy(gameObject);
    }

    public void ShakeCamera(CinemachineImpulseSource impulseSource)
    {
        impulseSource.GenerateImpulseWithForce(GlobalVariableSettings.Instance.cameraDamageShakeIntensity);
    }
}
