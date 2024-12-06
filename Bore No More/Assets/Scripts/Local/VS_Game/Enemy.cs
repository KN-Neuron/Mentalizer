using SO.UseCases.VS_Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class Enemy : MonoBehaviour
    {
        [SerializeField] private EnemyData _enemyData;
        [SerializeField] private float speed = 2f;

        public event Action<Enemy> OnEnemyDeath;

        private float _health;
        private Transform _playerTransform;
        private float _experience;
        private GameObject _experienceOrb;

        private void Awake()
        {
            _health = _enemyData.Health;
            _experience = _enemyData.Experience;
            _experienceOrb = _enemyData.ExperienceOrb;

            var orbScript = _experienceOrb.GetComponent<ExperienceOrb>();
            if (orbScript != null)
            {
                orbScript.Experience = _experience;
                Debug.Log("Experience from orb: " + orbScript.Experience);
            }
            else
            {
                Debug.LogWarning("No ExperienceOrb component found on the assigned orb prefab.");
            }
        }

        private void Update()
        {
            if (_playerTransform != null)
            {
                FollowPlayer();
            }
        }

        public void SetPlayer(Transform playerTransform)
        {
            _playerTransform = playerTransform;
        }

        public void SetHp(float hp)
        {
            _health = hp;
        }

        private void FollowPlayer()
        {
            Vector2 direction = (_playerTransform.position - transform.position).normalized;
            transform.position = Vector2.MoveTowards(transform.position, _playerTransform.position, speed * Time.deltaTime);
        }

        public void TakeDamage(float damage)
        {
            _health -= damage;
            if (_health <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            OnEnemyDeath?.Invoke(this);

            GameObject spawnedOrb = Instantiate(_experienceOrb, transform.position, Quaternion.identity);
            var orbScript = spawnedOrb.GetComponent<ExperienceOrb>();
            if (orbScript != null)
            {
                orbScript.Experience = _experience;
            }

            Destroy(gameObject);
        }
    }
}
