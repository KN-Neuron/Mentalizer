using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Local.VS_Game
{
    public class HealthManager : MonoBehaviour
    {
        [SerializeField] private float _maxHealth = 100f;
        [SerializeField] private Slider _healthBar;
        private float _currentHealth;

        private void Start()
        {
            _currentHealth = _maxHealth;
            UpdateHealthBar(); 
        }

        public void IncreaseMaxHealth(float amount)
        {
            _maxHealth += amount;
            _currentHealth = _maxHealth; 
            UpdateHealthBar(); 
        }

        public void TakeDamage(float damage)
        {
            _currentHealth -= damage;
            if (_currentHealth <= 0)
            {
                _currentHealth = 0; 
                Die();
            }
            UpdateHealthBar(); 
        }

        public void Heal(float amount)
        {
            _currentHealth += amount;
            if (_currentHealth > _maxHealth)
            {
                _currentHealth = _maxHealth; 
            }
            UpdateHealthBar(); 
        }

        private void UpdateHealthBar()
        {

            _healthBar.value = _currentHealth / _maxHealth;
        }

        private void Die()
        {
            GetComponent<Shooter>().enabled = false;
            GetComponent<PlayerController>().enabled = false;
            GameManager.Instance.EndGame();

        }
    }
}
