using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;
using Local.BNMManager;
using Local.BNMManager.Game;
using System.Linq;
using Global.Utils;

namespace Local.VS_Game
{
    public class SpawnManager : MonoBehaviour, IGameMListener
    {
        public static SpawnManager Instance { get; private set; }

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

        [Header("Classifier-Based Spawning")]
        [SerializeField] private GameObject[] _classifierEnemyPrefabs;
        [SerializeField] private float _classifierSpawnRadius = 10f;
        [SerializeField] private int _classifierMaxEnemies = 20;
        [SerializeField] private float _classifierSpawnRate = 1f;
        [SerializeField] private float _classifierSpawnRateVariance = 1f;
        private int _currentClassifierEnemyCount;
        private bool _classifierSpawning;
        private float _classifierTimeSinceLastSpawn;

        [Header("Enemy HP Curve")]
        [SerializeField] private AnimationCurve _enemyHpCurve;
        [SerializeField] private float _maxHpTime = 300f;
        private float _enemyHpBaseValue = 100f;

        private Dictionary<GameObject, ObjectPool<GameObject>> _enemyPools = new Dictionary<GameObject, ObjectPool<GameObject>>();
        private Dictionary<GameObject, ObjectPool<GameObject>> _orbPools = new Dictionary<GameObject, ObjectPool<GameObject>>();

        [SerializeField] private float _mergeRadius = 1f;
        [SerializeField] private float _mergeCheckInterval = 0.5f;
        private List<ExperienceOrb> _activeOrbs = new List<ExperienceOrb>();
        private float _timeSinceLastMergeCheck;

        private Transform _playerTransform;

        private void Awake()
        {
            if (Instance == null) Instance = this;
            else Destroy(gameObject);
        }

        private void Start()
        {
            _playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            if (Local.BNMManager.BNMManager.Instance != null)
            {
                Local.BNMManager.BNMManager.Instance.RegisterToEvent("ZZZ", this);
                Local.BNMManager.BNMManager.Instance.RegisterToEvent("FlowEvent", this);
                Local.BNMManager.BNMManager.Instance.RegisterToEvent("AnxietyEvent", this);
            }
            foreach (var prefab in _curveEnemyPrefabs) CreatePoolForPrefab(prefab, _enemyPools);
            foreach (var prefab in _classifierEnemyPrefabs) CreatePoolForPrefab(prefab, _enemyPools);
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
            if (_curveEnemyPrefabs.Length == 0) return;
            var enemyPrefab = _curveEnemyPrefabs[UnityEngine.Random.Range(0, _curveEnemyPrefabs.Length)];
            Vector2 spawnDirection = UnityEngine.Random.insideUnitCircle.normalized;
            Vector2 spawnPosition = (Vector2)_playerTransform.position + spawnDirection * _curveSpawnRadius;
            GameObject enemy = GetFromPool(_enemyPools, enemyPrefab, spawnPosition, Quaternion.identity);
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
        }

        private void OnCurveEnemyDeath(Enemy enemy)
        {
            _currentCurveEnemyCount--;
            enemy.OnEnemyDeath -= OnCurveEnemyDeath;
            SpawnOrb(enemy.ExperienceOrbPrefab, enemy.transform.position, enemy.Experience);
            ReleaseToPool(enemy.gameObject);
        }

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
            if (_classifierEnemyPrefabs.Length == 0) return;
            var enemyPrefab = _classifierEnemyPrefabs[UnityEngine.Random.Range(0, _classifierEnemyPrefabs.Length)];
            Vector2 spawnDirection = UnityEngine.Random.insideUnitCircle.normalized;
            Vector2 spawnPosition = (Vector2)_playerTransform.position + spawnDirection * _classifierSpawnRadius;
            GameObject enemy = GetFromPool(_enemyPools, enemyPrefab, spawnPosition, Quaternion.identity);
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
        }

        private void OnClassifierEnemyDeath(Enemy enemy)
        {
            _currentClassifierEnemyCount--;
            enemy.OnEnemyDeath -= OnClassifierEnemyDeath;
            SpawnOrb(enemy.ExperienceOrbPrefab, enemy.transform.position, enemy.Experience);
            ReleaseToPool(enemy.gameObject);
        }

        public ExperienceOrb SpawnOrb(GameObject orbPrefab, Vector3 position, float experience)
        {
            if (!_orbPools.ContainsKey(orbPrefab)) CreatePoolForPrefab(orbPrefab, _orbPools);
            GameObject orbGO = GetFromPool(_orbPools, orbPrefab, position, Quaternion.identity);
            ExperienceOrb orbScript = orbGO.GetComponent<ExperienceOrb>();
            orbScript.Experience = experience;
            _activeOrbs.Add(orbScript);
            return orbScript;
        }

        public void ReturnOrbToPool(ExperienceOrb orb)
        {
            _activeOrbs.Remove(orb);
            ReleaseToPool(orb.gameObject);
        }

        

        public void OnEventTriggered(string eventName, EventPackage eventState)
        {
            if (eventName == "ZZZ")
            {
                AlterClassifierSpawnRate(eventState.CurrentValue);
                AlterCurveSpawnVariance(eventState.CurrentValue);
            }
            else if (eventName == "FlowEvent")
            {
            }
            else if (eventName == "AnxietyEvent")
            {
                _enemyHpBaseValue = Mathf.Max(eventState.CurrentValue, 10f);
            }
        }

        private void AlterClassifierSpawnRate(float classifierValue)
        {
            _classifierSpawnRate = Mathf.Max(classifierValue, 0.1f);
        }

        private void AlterCurveSpawnVariance(float classifierValue)
        {
            _spawnRateVariance = classifierValue;
        }

        private void CreatePoolForPrefab(GameObject prefab, Dictionary<GameObject, ObjectPool<GameObject>> poolDict)
        {
            if (poolDict.ContainsKey(prefab)) return;
            poolDict[prefab] = new ObjectPool<GameObject>(
                createFunc: () =>
                {
                    var obj = Instantiate(prefab);
                    var pooledComponent = obj.GetComponent<PooledObject>();
                    if (pooledComponent == null) pooledComponent = obj.AddComponent<PooledObject>();
                    pooledComponent.SourcePrefab = prefab;
                    obj.SetActive(false);
                    return obj;
                },
                actionOnGet: (obj) => { obj.SetActive(true); },
                actionOnRelease: (obj) => { obj.SetActive(false); },
                actionOnDestroy: (obj) => { Destroy(obj); },
                defaultCapacity: 10,
                maxSize: 100
            );
        }

        private GameObject GetFromPool(Dictionary<GameObject, ObjectPool<GameObject>> poolDict, GameObject prefab, Vector3 position, Quaternion rotation)
        {
            var pool = poolDict[prefab];
            var obj = pool.Get();
            obj.transform.SetPositionAndRotation(position, rotation);
            obj.transform.SetParent(transform, false);
            return obj;
        }

        public void ReleaseToPool(GameObject obj)
        {
            PooledObject pooledObj = obj.GetComponent<PooledObject>();
            if (pooledObj == null || pooledObj.SourcePrefab == null)
            {
                Destroy(obj);
                return;
            }
            if (_enemyPools.ContainsKey(pooledObj.SourcePrefab))
            {
                _enemyPools[pooledObj.SourcePrefab].Release(obj);
            }
            else if (_orbPools.ContainsKey(pooledObj.SourcePrefab))
            {
                _orbPools[pooledObj.SourcePrefab].Release(obj);
            }
            else
            {
                Destroy(obj);
            }
        }
    }
}
