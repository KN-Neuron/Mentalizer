using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager;
using Local.BNMManager.Game;

namespace Local.VS_Game
{
    public class SpawnManager : MonoBehaviour, IGameMListener
    {
        #region Singleton

        public static SpawnManager Instance { get; private set; }

        #endregion

        #region Fields

        [Header("Spawn Settings")]
        [SerializeField] private GameObject[] _enemyPrefabs;
        [SerializeField] private float _spawnRadius = 10f;
        [SerializeField] private float _spawnRate = 2f;
        [SerializeField] private float _spawnRateFactor = 10f;
        [SerializeField] private int _maxEnemies = 20;
        [SerializeField] private AnimationCurve _spawnRateCurve;
        [SerializeField] private float _spawnRateMaxTime = 300f;

        private float _spawnRateVariance;
        private Transform _playerTransform;
        private int _currentEnemyCount;
        private bool _isSpawning;
        private float _elapsedTime;
        private float _timeStamp;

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
            Local.BNMManager.BNMManager.Instance.RegisterToEvent("ZZZ", this);
            _elapsedTime = 0f;
/*            StartSpawning();*/
        }

        private void OnDestroy()
        {
            Local.BNMManager.BNMManager.Instance.UnregisterFromEvent("ZZZ", this);
        }



        public void StartSpawning()
        {
            _timeStamp = Time.time;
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
                _elapsedTime = Time.time - _timeStamp;
                if (_currentEnemyCount < _maxEnemies)
                {
                    SpawnEnemy();
                }

                var spawnRateIncrease = _spawnRateCurve.Evaluate(_elapsedTime/_spawnRateMaxTime);

/*                Debug.Log("Spawn Rate Increase: " + _elapsedTime + " " + spawnRateIncrease);*/

                yield return new WaitForSeconds(1f / (_spawnRate + spawnRateIncrease*_spawnRateFactor));
            }
        }

        private void SpawnEnemy()
        {
            if (_enemyPrefabs.Length == 0)
            {
                Debug.LogWarning("No enemy prefabs assigned to SpawnManager.");
                return;
            }

            GameObject enemyPrefab = _enemyPrefabs[Random.Range(0, _enemyPrefabs.Length)];

            Vector2 spawnDirection = Random.insideUnitCircle.normalized;
            Vector2 spawnPosition = (Vector2)_playerTransform.position + spawnDirection * _spawnRadius;

            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity, transform);
            _currentEnemyCount++;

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

        private void ClearEnemies()
        {
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
        }

        private void HandleEnemyDeath(Enemy enemy)
        {
            _currentEnemyCount--;
            enemy.OnEnemyDeath -= HandleEnemyDeath;
        }

        private void AlterSpawnRate(float classifierValue)
        {
            _spawnRateVariance = classifierValue;
            Debug.Log("Variance changed: " + _spawnRateVariance);
        }

        public void OnEventTriggered(string eventName, EventPackage eventState)
        {
            if (eventName == "ZZZ")
            {
                AlterSpawnRate(eventState.CurrentValue);
            }
        }
    }
}

