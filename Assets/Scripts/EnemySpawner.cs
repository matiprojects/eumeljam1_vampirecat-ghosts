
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
    private List<GameObject> _enemies; 
    
    public int spawnTimer = 3;
    public int enemySpeed = 10;
    public int enemyDamage = 100;
    public int enemyMoveSpeedReductor = 3;
    float _timer = 0;

    private void Start()
    {
        StartCoroutine(SpawnRoutine()); 
    }

    private IEnumerator SpawnRoutine()
    {
        _timer = 0; 
        while (true)
        {
            _timer += Time.deltaTime; 
            yield return null;
            if (_timer >= spawnTimer)
            {
                SpawnEnemyAtRandomPosition();
                _timer = 0; 
            }
        }
    }

    private void SpawnEnemyAtRandomPosition()
    {
        int randomNumber = Random.Range(0, _spawnPoints.Length);
        //Debug.Log("Random Number: "+ randomNumber);
        GameObject enemy = Instantiate(_enemyPrefab, _spawnPoints[randomNumber]);
        //Debug.Log("Spawned Enemy: " + enemy);
        enemy.GetComponent<EnemyBehavior>().InitEnemy(_humanReference, enemySpeed, enemyDamage, enemyMoveSpeedReductor); 
    }
}
