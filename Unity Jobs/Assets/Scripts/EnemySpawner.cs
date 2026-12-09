using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField] private GameObject _enemyPrefab;
    [SerializeField] private int _numberOfEnemiesToSpawn;
    [SerializeField] private float _spawnRadius = 15f;
    [SerializeField] private Transform _playerTransform;

    [Header("Enemy Stuff")] 
    [SerializeField] private float DistanceThreshold = 15f;

    [SerializeField] private float _moveSpeed = 2.5f;

    private bool _isDone;
    
    private List<GameObject> _enemiesList = new List<GameObject>();

    private void Awake()
    {
        for (int i = 0; i < _numberOfEnemiesToSpawn; i++)
        {
            Vector2 spawnPosition = UnityEngine.Random.insideUnitCircle * _spawnRadius;
            GameObject go = Instantiate(_enemyPrefab, spawnPosition, Quaternion.identity);
            _enemiesList.Add(go);
        }

        _isDone = true;
    }
}
