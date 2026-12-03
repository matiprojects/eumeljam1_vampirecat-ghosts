using System;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public struct ScalingStat
{
    public float baseValue;              
    public float perNight;               
    public float limit;                  
    [Range(0f, 1f)] public float variance; 

    public float Evaluate(int night)
    {
        float value = baseValue + perNight * night;
        return perNight >= 0 ? Mathf.Min(value, limit) : Mathf.Max(value, limit);
    }

    public float EvaluateRandom(int night)
    {
        return Evaluate(night) * Random.Range(1f - variance, 1f + variance);
    }
}