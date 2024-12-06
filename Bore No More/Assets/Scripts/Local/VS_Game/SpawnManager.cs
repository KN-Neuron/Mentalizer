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

        #region Curve-Based Fields

        [Header("Curve-Based Spawning")]
        [SerializeField] private GameObject[] _curveEnemyPrefabs;
        [SerializeField] private float _curveSpawnRadius = 10f;
        [SerializeField] private float _baseSpawnRate = 2f;
        [SerializeField] private float _spawnRateFactor = 10f;
        [SerializeField] private int _curveMaxEnemies = 20;
        [SerializeField] private AnimationCurve _spawnRateCurve;
        [SerializeField] private float _spawnRateMaxTime = 300f;
        [SerializeField] private float _spawnRateVarianceFactor = 1f;

        private float _spawnRateVariance;
        private int _currentCurveEnemyCount;
        private bool _curveSpawning;
        private float _elapsedTime;
        private float _timeStamp;
        private float _curveTimeSinceLastSpawn;

        #endregion

        #region Classifier-Based Fields

        [Header("Classifier-Based Spawning")]
        [SerializeField] private GameObject[] _classifierEnemyPrefabs;
        [SerializeField] private float _classifierSpawnRadius = 10f;
        [SerializeField] private int _classifierMaxEnemies = 20;
        [SerializeField] private float _classifierSpawnRate = 1f;
        [SerializeField] private float _classifierSpawnRateVariance = 1f;

        private int _currentClassifierEnemyCount;
        private bool _classifierSpawning;
        private float _classifierTimeSinceLastSpawn;

        #endregion

        #region Enemy HP Fields
        [Header("Enemy HP Curve")]
        [SerializeField] private AnimationCurve _enemyHpCurve;
        [SerializeField] private float _maxHpTime = 300f;
        private float _enemyHpBaseValue = 100f;
        #endregion

        private Transform _playerTransform;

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

            if (Local.BNMManager.BNMManager.Instance != null)
            {
                Local.BNMManager.BNMManager.Instance.RegisterToEvent("ZZZ", this);
                Local.BNMManager.BNMManager.Instance.RegisterToEvent("FlowEvent", this);
                Local.BNMManager.BNMManager.Instance.RegisterToEvent("AnxietyEvent", this);
            }
        }

        private void OnDestroy()
        {
            if (Local.BNMManager.BNMManager.Instance != null)
            {
                Local.BNMManager.BNMManager.Instance.UnregisterFromEvent("ZZZ", this);
                Local.BNMManager.BNMManager.Instance.UnregisterFromEvent("FlowEvent", this);
                Local.BNMManager.BNMManager.Instance.UnregisterFromEvent("AnxietyEvent", this);
            }
        }

        public void StartSpawning()
        {
            StartCurveSpawning();
            StartClassifierSpawning();
        }

        #region Curve-Based Controls

        public void StartCurveSpawning()
        {
            _timeStamp = Time.time;
            if (!_curveSpawning)
            {
                _curveSpawning = true;
                _curveTimeSinceLastSpawn = 0f;
                _elapsedTime = 0f;
                StartCoroutine(CurveSpawnCoroutine());
            }
        }

        public void StopCurveSpawning()
        {
            _curveSpawning = false;
        }

        private IEnumerator CurveSpawnCoroutine()
        {
            while (_curveSpawning)
            {
                _elapsedTime = Time.time - _timeStamp;
                _curveTimeSinceLastSpawn += Time.deltaTime;

                float spawnRateIncrease = _spawnRateCurve.Evaluate(_elapsedTime / _spawnRateMaxTime);
                float dynamicSpawnInterval = 1f / (_baseSpawnRate + spawnRateIncrease * _spawnRateFactor);
                dynamicSpawnInterval += (_spawnRateVariance * _spawnRateVarianceFactor);

                if (_currentCurveEnemyCount < _curveMaxEnemies && _curveTimeSinceLastSpawn >= dynamicSpawnInterval)
                {
                    SpawnCurveEnemy();
                    _curveTimeSinceLastSpawn = 0f;
                }

                yield return null;
            }
        }

        private void SpawnCurveEnemy()
        {
            if (_curveEnemyPrefabs.Length == 0)
            {
                Debug.LogWarning("No curve-based enemy prefabs assigned.");
                return;
            }

            var enemyPrefab = _curveEnemyPrefabs[Random.Range(0, _curveEnemyPrefabs.Length)];
            Vector2 spawnDirection = Random.insideUnitCircle.normalized;
            Vector2 spawnPosition = (Vector2)_playerTransform.position + spawnDirection * _curveSpawnRadius;

            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity, transform);
            _currentCurveEnemyCount++;

            float hpFactor = _enemyHpCurve.Evaluate(Mathf.Clamp01(_elapsedTime / _maxHpTime));
            float enemyHP = _enemyHpBaseValue * hpFactor;

            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.SetPlayer(_playerTransform);
                enemyScript.SetHp(enemyHP);
                enemyScript.OnEnemyDeath += OnCurveEnemyDeath;
            }
            else
            {
                Debug.LogWarning("Spawned curve-based enemy does not have an Enemy script attached.");
            }
        }

        private void OnCurveEnemyDeath(Enemy enemy)
        {
            _currentCurveEnemyCount--;
            enemy.OnEnemyDeath -= OnCurveEnemyDeath;
        }

        #endregion

        #region Classifier-Based Controls

        public void StartClassifierSpawning()
        {
            if (!_classifierSpawning)
            {
                _classifierSpawning = true;
                _classifierTimeSinceLastSpawn = 0f;
                StartCoroutine(ClassifierSpawnCoroutine());
            }
        }

        public void StopClassifierSpawning()
        {
            _classifierSpawning = false;
        }

        private IEnumerator ClassifierSpawnCoroutine()
        {
            while (_classifierSpawning)
            {
                _classifierTimeSinceLastSpawn += Time.deltaTime;
                float spawnInterval = (1f / _classifierSpawnRate) * _classifierSpawnRateVariance;

                if (_currentClassifierEnemyCount < _classifierMaxEnemies && _classifierTimeSinceLastSpawn >= spawnInterval)
                {
                    SpawnClassifierEnemy();
                    _classifierTimeSinceLastSpawn = 0f;
                }

                yield return null;
            }
        }

        private void SpawnClassifierEnemy()
        {
            if (_classifierEnemyPrefabs.Length == 0)
            {
                Debug.LogWarning("No classifier-based enemy prefabs assigned.");
                return;
            }

            var enemyPrefab = _classifierEnemyPrefabs[Random.Range(0, _classifierEnemyPrefabs.Length)];
            Vector2 spawnDirection = Random.insideUnitCircle.normalized;
            Vector2 spawnPosition = (Vector2)_playerTransform.position + spawnDirection * _classifierSpawnRadius;

            GameObject enemy = Instantiate(enemyPrefab, spawnPosition, Quaternion.identity, transform);
            _currentClassifierEnemyCount++;

            float hpFactor = _enemyHpCurve.Evaluate(Mathf.Clamp01(_elapsedTime / _maxHpTime));
            float enemyHP = _enemyHpBaseValue * hpFactor;

            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.SetPlayer(_playerTransform);
                enemyScript.SetHp(enemyHP);
                enemyScript.OnEnemyDeath += OnClassifierEnemyDeath;
            }
            else
            {
                Debug.LogWarning("Spawned classifier-based enemy does not have an Enemy script attached.");
            }
        }

        private void OnClassifierEnemyDeath(Enemy enemy)
        {
            _currentClassifierEnemyCount--;
            enemy.OnEnemyDeath -= OnClassifierEnemyDeath;
        }

        #endregion

        #region Event Handling

        public void OnEventTriggered(string eventName, EventPackage eventState)
        {
            if (eventName == "ZZZ")
            {
                AlterClassifierSpawnRate(eventState.CurrentValue);
            }
            else if (eventName == "FlowEvent")
            {

            }
            else if (eventName == "AnxietyEvent")
            {
                _enemyHpBaseValue = Mathf.Max(eventState.CurrentValue, 10f);
                Debug.Log("Anxiety event adjusted enemy base HP: " + _enemyHpBaseValue);
            }
        }

        #endregion

        #region Private Methods

        private void AlterClassifierSpawnRate(float classifierValue)
        {
            _classifierSpawnRate = Mathf.Max(classifierValue, 0.1f);
            Debug.Log("Classifier spawn rate updated: " + _classifierSpawnRate);
        }

        private void AlterCurveSpawnVariance(float classifierValue)
        {
            _spawnRateVariance = classifierValue;
            Debug.Log("Curve-based variance changed: " + _spawnRateVariance);
        }

        #endregion
    }
}
