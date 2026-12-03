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
        StopAllCoroutines();
    }
    public void StartingSpawner()
    {
        StopAllCoroutines();
        StartCoroutine(SpawnRoutine());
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
        StopAllCoroutines();
        foreach (var enemy in _enemies)
        {
            enemy.IsDisappearing();
        }
    }
    
    private void ReactToSleepingHuman()
    {
        StopAllCoroutines();
        foreach (var enemy in _enemies)
        {
            enemy.GetVisible(); 
        }
        StartCoroutine(SpawnRoutine()); 
    }

    public void RemoveFromList(EnemyBehavior enemy)
    {
        _enemies.Remove(enemy);
    }
    
    private IEnumerator SpawnRoutine()
    {
        Debug.Log("SpawnRoutine is starting");
        float _timer = 0;
        float newCooldown = GetRandomCooldown(); 
        
        while (true)
        {
            _timer += Time.deltaTime; 
            if (_timer >= newCooldown)
            {
                SpawnEnemyAtRandomPosition();
                _timer = 0;
                newCooldown = GetRandomCooldown();
            }
            yield return null;
        }
    }

    private float GetRandomCooldown()
    {
        float randomizedCooldown = GlobalVariableSettings.Instance.enemySpawnCooldown;
        return randomizedCooldown * Random.Range(0.8f, 1.2f); 
    }

    private void SpawnEnemyAtRandomPosition()
    {
        int randomNumber = Random.Range(0, _spawnPoints.Length);
        GameObject enemy = Instantiate(_enemyPrefab, _spawnPoints[randomNumber]);
        float randomSpeed = GlobalVariableSettings.Instance.enemySpeed * Random.Range(0.8f, 1.2f);
        enemy.GetComponent<EnemyBehavior>().InitEnemy(this, _humanReference, randomSpeed, GlobalVariableSettings.Instance.enemyDamage, GlobalVariableSettings.Instance.enemyMoveSpeedReductor);
        _enemies.Add(enemy.GetComponent<EnemyBehavior>());
    }
}
