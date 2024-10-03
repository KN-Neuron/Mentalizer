using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private float _lifetime;
        private float _damage;

        public void Init(float damage)
        {
            _damage = damage;
            StartCoroutine(DestroyAfterLifetime());
        }

        private IEnumerator DestroyAfterLifetime()
        {
            yield return new WaitForSeconds(_lifetime);
            Destroy(gameObject);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Enemy"))
            {
                other.GetComponent<Enemy>().TakeDamage(_damage);
                Destroy(gameObject);
            }
        }
    }
}



