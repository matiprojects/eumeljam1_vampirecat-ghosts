using System;
using UnityEngine;

public class GlobalVariableSettings : MonoBehaviour
{
    public static GlobalVariableSettings Instance; 
    
    public float animationTransitionDuration;
    public float peeDuration; 
    public float eatingDuration; 
    public float enemyAttackDuration; 
    public float enemyStrokingDuration;
    public float enemyDyingDuration;
    public float enemyDisappearingDuration;

    public float playerMovementSpeed = 35;  
    public float playerMaxMovementSpeed = 45;
    public float playerZoomieDuration = 3;
    public float playerZoomieCooldown = 10;

    public float humanMoveSpeed = 10; 
    
    // Player Behavior 
    public int eatingDamage = 50; 
    public int bladderValue = 50;

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
    }
}
