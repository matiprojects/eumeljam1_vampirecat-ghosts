using System;
using UnityEngine;

public class GlobalVariableSettings : MonoBehaviour
{
    public static GlobalVariableSettings Instance; 
    
    [Header("Animation")]
    public float animationTransitionDuration;
    public float peeDuration; 
    public float eatingDuration;
    public float cameraDamageShakeIntensity;
    public float maxNightDuration; 
    [Header("Spawn Scaling Values")]
    [SerializeField] public float spawnCooldownStep = 0.2f;
    [SerializeField] public float minSpawnCooldown = 1f;
    [SerializeField] public float enemySpeedStep = 0.3f;
    [SerializeField] public float maxEnemySpeed = 12f;
    [SerializeField] public float nightDurationStep = 10f;
    [Header("Enemy Animation")]
    public float enemyAttackDuration; 
    public float enemyStrokingDuration;
    public float enemyDyingDuration;
    public float enemyQuicklyStrokingDuration;
    public float enemyDisappearingDuration;
    [Header("Enemy values in General")]
    public float enemySpawnCooldown = 5; 
    public float enemySpeed = 10;
    public int enemyReducedSpeed = 8;
    public int enemyDamage = 100;
    public float enemyMoveSpeedReductor = 0.1f; 
    [Header("Player")]
    public float playerMovementSpeed = 35;  
    public float playerMaxMovementSpeed = 45;
    public float playerZoomieDuration = 3;
    public float playerZoomieCooldown = 10;
    [Header("Human")]
    public int humanHealth = 500;
    public int humanMaxHealth = 500;
    public float humanMoveSpeed = 10; 
    

    private void Awake()
    {
        if (!Instance)
            Instance = this;
        else
            Destroy(gameObject);
    }
}
