using SO.UseCases.VS_Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class Player : MonoBehaviour
    {
        private UpgradeManager _upgradeManager;
        private HealthManager _healthManager;
        private Shooter _shooter;

        private void Awake()
        {
            _upgradeManager = GetComponent<UpgradeManager>();
            _healthManager = GetComponent<HealthManager>();
            _shooter = GetComponent<Shooter>();
        }

        public void ApplyUpgrade(UpgradeOption upgradeOption)
        {
            _upgradeManager.ApplyUpgrade(upgradeOption);
        }

        private void OnCollisionStay2D(Collision2D collision)
        {
            if (collision.gameObject.tag == "Enemy")
            {
                _healthManager.TakeDamage(1);
            }
        }
    }
}

