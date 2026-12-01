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

    private void OnEnable()
    {
        _humanReference.GetComponent<HumanLogic>().OnHumanAwakening += ReactToAwakeningHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanSleeping += ReactToSleepingHuman;   
    }

    private void OnDisable()
    {
        _humanReference.GetComponent<HumanLogic>().OnHumanAwakening -= ReactToAwakeningHuman;   
        _humanReference.GetComponent<HumanLogic>().OnHumanSleeping -= ReactToSleepingHuman;  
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
        _enemies.Add(enemy);
    }
}
