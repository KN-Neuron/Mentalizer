using Local.VS_Game;
using SO.UseCases.VS_Game;
using System.Collections.Generic;
using UnityEngine;

namespace Local.VS_Game
{
    public class UpgradeManager : MonoBehaviour
    {
        private HealthManager _healthManager;
        private Shooter _shooter;

        private void Awake()
        {
            _healthManager = GetComponent<HealthManager>();
            _shooter = GetComponent<Shooter>();
        }

        public void ApplyUpgrade(UpgradeOption upgradeOption)
        {
            switch (upgradeOption.upgradeName)
            {
                case UpgradeType.Health:
                    _healthManager.IncreaseMaxHealth(upgradeOption.upgradeValue);
                    break;
                case UpgradeType.Damage:
                    _shooter.IncreaseDamage(upgradeOption.upgradeValue);
                    break;
                case UpgradeType.BulletVelocity:
                    _shooter.IncreaseBulletSpeed(upgradeOption.upgradeValue);
                    break;
                case UpgradeType.FireRate:
                    _shooter.IncreaseFireRate(upgradeOption.upgradeValue);
                    break;
                case UpgradeType.Amount:
                    _shooter.IncreaseAmount(upgradeOption.upgradeValue);
                    break;
                default:
                    Debug.LogWarning("Unknown upgrade type.");
                    break;
            }
        }
    }

}

