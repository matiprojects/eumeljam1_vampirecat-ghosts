using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab; 
    [SerializeField] private GameObject _humanReference; 
    [SerializeField] Transform[] _spawnPoints;
    
    public List<GameObject> _enemies; 
    public int spawnTimer = 3;
    public int enemySpeed = 10;
    public int enemyDamage = 100;
    public int enemyMoveSpeedReductor = 3;

    float _timer = 0;
    private bool spawnPause = false; 
    
    private void Start()
    {
        _humanReference.GetComponent<HumanLogic>().OnHumanAwakening += ReactToAwakeningHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanAwakening += ReactToSleepingHuman;   
        StartCoroutine(SpawnRoutine()); 
    }

    private void ReactToAwakeningHuman()
    {
        spawnPause = true; 
        StopCoroutine(SpawnRoutine());
    }
    
    private void ReactToSleepingHuman()
    {
        spawnPause = false;
        StartCoroutine(SpawnRoutine()); 
    }
    
    private IEnumerator SpawnRoutine()
    {
        _timer = 0; 
        while (!spawnPause)
        {
            _timer += Time.deltaTime; 
            if (_timer >= spawnTimer)
            {
                SpawnEnemyAtRandomPosition();
                _timer = 0; 
            }
 
            yield return null;
        }
        
    }

    private void SpawnEnemyAtRandomPosition()
    {
        int randomNumber = Random.Range(0, _spawnPoints.Length);
        //Debug.Log("Random Number: "+ randomNumber);
        GameObject enemy = Instantiate(_enemyPrefab, _spawnPoints[randomNumber]);
        //Debug.Log("Spawned Enemy: " + enemy);
        enemy.GetComponent<EnemyBehavior>().InitEnemy(_humanReference, enemySpeed, enemyDamage, enemyMoveSpeedReductor);
        _enemies.Add(enemy);
    }
}
