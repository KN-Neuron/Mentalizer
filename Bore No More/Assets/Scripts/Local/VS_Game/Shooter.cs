using SO.UseCases.VS_Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class Shooter : MonoBehaviour
    {
        [SerializeField] private ShooterData _shooterData;
        private float _speed;
        private float _damage;
        private float _fireRate;
        private int _amount;
        private GameObject _projectilePrefab;

        private bool isShooting;

        private void Awake()
        {
            _speed = _shooterData.speed;
            _damage = _shooterData.damage;
            _fireRate = _shooterData.fireRate;
            _amount = _shooterData.amount;
            _projectilePrefab = _shooterData.projectilePrefab;
        }

        private void Start()
        {
           /* StartShooting();*/
        }

        public void StartShooting()
        {
            isShooting = true;
            StartCoroutine(Shooting());
        }

        private IEnumerator Shooting()
        {
            float angle;
            while (isShooting)
            {
                for(int i=0;i<_amount;i++)
                {
                    angle = i * 360f / _amount;
                    Shoot(angle);
                    
                }

                yield return new WaitForSeconds(_fireRate);
            }


             
         
        }

        public void StopShooting()
        {
            isShooting = false;
        }
        
        public void Shoot(float angle)
        {
            if (_projectilePrefab == null)
            {
                Debug.LogError("Projectile Prefab is not assigned.");
                return;
            }

            float angleRad = angle * Mathf.Deg2Rad;
            Vector2 direction = new Vector2(Mathf.Cos(angleRad), Mathf.Sin(angleRad)).normalized;

            
            GameObject projectile = Instantiate(_projectilePrefab, transform.position, Quaternion.Euler(0, 0, angle));

            projectile.GetComponent<Projectile>().Init(_damage);

            Rigidbody2D rb = projectile.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.velocity = direction * _speed;
            }

        }

        public void IncreaseDamage(float amount)
        {
            _damage += amount;
            Debug.Log($"Damage increased by {amount}, new Damage: {_damage}");
        }

        public void IncreaseBulletSpeed(float amount)
        {
            _speed += amount;
            Debug.Log($"Bullet speed increased by {amount}, new Speed: {_speed}");
        }

        public void IncreaseFireRate(float amount)
        {
            _fireRate -= amount; // Decrease the wait time between shots
            Debug.Log($"Fire rate increased, new fire rate delay: {_fireRate}");
        }

        public void IncreaseAmount(float amount)
        {
            _amount += (int)amount;
            Debug.Log($"Bullet amount increased by {amount}, new Amount: {_amount}");
        }


    }
}


