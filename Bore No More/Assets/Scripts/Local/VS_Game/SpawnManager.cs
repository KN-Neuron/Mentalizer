using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class SpawnManager : MonoBehaviour
    {
        #region Singleton

        public static SpawnManager Instance { get; private set; }

        #endregion

        #region Fields

        [Header("Spawn Settings")]
        [SerializeField] private GameObject[] _enemyPrefabs;
        [SerializeField] private float _spawnRadius = 10f;
        [SerializeField] private float _spawnRate = 2f;
        [SerializeField] private int _maxEnemies = 20;

        private Transform _playerTransform;
        private int _currentEnemyCount;
        private bool _isSpawning;

        #endregion


        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            _playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (_playerTransform == null)
            {
                Debug.LogError("Player not found! Ensure the player GameObject has the 'Player' tag.");
                return;
            }
            StartSpawning();
        }



        public void StartSpawning()
        {
            if (!_isSpawning)
            {
                _isSpawning = true;
                StartCoroutine(SpawnEnemiesCoroutine());
            }
        }


        public void StopSpawning()
        {
            _isSpawning = false;
            StopAllCoroutines();
        }


        public void SetSpawnRate(float spawnRate)
        {
            _spawnRate = spawnRate;
        }


        public void SetSpawnRadius(float spawnRadius)
        {
            _spawnRadius = spawnRadius;
        }

        public void AddEnemyPrefab(GameObject enemyPrefab)
        {
            var enemyPrefabsList = new List<GameObject>(_enemyPrefabs) { enemyPrefab };
            _enemyPrefabs = enemyPrefabsList.ToArray();
        }

        
        public void RemoveEnemyPrefab(GameObject enemyPrefab)
        {
            var enemyPrefabsList = new List<GameObject>(_enemyPrefabs);
            enemyPrefabsList.Remove(enemyPrefab);
            _enemyPrefabs = enemyPrefabsList.ToArray();
        }



        private IEnumerator SpawnEnemiesCoroutine()
        {
            while (_isSpawning)
            {
                if (_currentEnemyCount < _maxEnemies)
                {
                    SpawnEnemy();
                }
                yield return new WaitForSeconds(1f / _spawnRate);
            }
        }

        private void SpawnEnemy()
        {
            if (_enemyPrefabs.Length == 0)
            {
                Debug.LogWarning("No enemy prefabs assigned to SpawnManager.");
                return;
            }

            // Randomly select an enemy prefab
            GameObject enemyPrefab = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Length)];

            // Calculate random spawn position around the player
            Vector2 spawnDirection = Random.insideUnitCircle.normalized;
            Vector2 spawnPosition = (Vector2)_playerTransform.position + spawnDirection * _spawnRadius;

            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
            _currentEnemyCount++;

            // Subscribe to the enemy's death event to decrement _currentEnemyCount
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.SetPlayer(_playerTransform);
                enemyScript.OnEnemyDeath += HandleEnemyDeath;
            }
            else
            {
                Debug.LogWarning("Spawned enemy does not have an Enemy script attached.");
            }
        }

        private void HandleEnemyDeath(Enemy enemy)
        {
            _currentEnemyCount--;
            enemy.OnEnemyDeath -= HandleEnemyDeath;
        }

    }
}

