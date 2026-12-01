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
    private Coroutine GhostSpawningRoutine; 
    
    public List<GameObject> _enemies; 
    public int spawnTimer = 3;
    public int enemySpeed = 10;
    public int enemyDamage = 100;
    public int enemyMoveSpeedReductor = 3;
    
    private void Start()
    {
        _humanReference.GetComponent<HumanLogic>().OnHumanAwakening += ReactToAwakeningHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanSleeping += ReactToSleepingHuman;   
        
    }

    public void StartingSpawner()
    {
        GhostSpawningRoutine = StartCoroutine(SpawnRoutine()); 
    }
    
    public void StoppingSpawner()
    {
        StopCoroutine(GhostSpawningRoutine); 
    }

    private void ReactToAwakeningHuman()
    {
        StopCoroutine(GhostSpawningRoutine);
    }
    
    private void ReactToSleepingHuman()
    {
        if(GhostSpawningRoutine == null)
            GhostSpawningRoutine = StartCoroutine(SpawnRoutine()); 
    }
    
    private IEnumerator SpawnRoutine()
    {
        float _timer = 0; 
        while (true)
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
