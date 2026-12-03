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
    
    public List<EnemyBehavior> _enemies; 

    private void OnEnable()
    {
        _humanReference.GetComponent<HumanLogic>().OnHumanToiletWalk += ReactToToiletWalkHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanSleeping += ReactToSleepingHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanIsAwakening += ReactToHumanAwakening;   
    }

    private void OnDisable()
    {
        _humanReference.GetComponent<HumanLogic>().OnHumanToiletWalk -= ReactToToiletWalkHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanSleeping -= ReactToSleepingHuman;  
        _humanReference.GetComponent<HumanLogic>().OnHumanIsAwakening -= ReactToHumanAwakening;  
    }

    public void StoppingSpawner()
    {
        StopCoroutine(GhostSpawningRoutine); 
    }

    private void ReactToToiletWalkHuman()
    {
        foreach (var enemy in _enemies)
        {
            enemy.GetInvisible(); 
        }
    }

    private void ReactToHumanAwakening()
    {
        StopCoroutine(GhostSpawningRoutine);
        foreach (var enemy in _enemies)
        {
            StartCoroutine(enemy.IsDisappearing());
        }
    }
    
    private void ReactToSleepingHuman()
    {
        foreach (var enemy in _enemies)
        {
            enemy.GetVisible(); 
        }
        if(GhostSpawningRoutine == null)
            GhostSpawningRoutine = StartCoroutine(SpawnRoutine()); 
    }
    
    
    
    private IEnumerator SpawnRoutine()
    {
        Debug.Log("SpawnRoutine is starting");
        float _timer = 0; 
        while (true)
        {
            _timer += Time.deltaTime; 
            if (_timer >= GlobalVariableSettings.Instance.enemySpawnCooldown)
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
        enemy.GetComponent<EnemyBehavior>().InitEnemy(_humanReference, GlobalVariableSettings.Instance.enemySpeed, GlobalVariableSettings.Instance.enemyDamage, GlobalVariableSettings.Instance.enemyMoveSpeedReductor);
        _enemies.Add(enemy.GetComponent<EnemyBehavior>());
    }
}
