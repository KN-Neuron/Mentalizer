using System.Collections.Generic;
using UnityEngine;

namespace SO.UseCases.VS_Game
{
    [CreateAssetMenu(fileName = "UpgradeList", menuName = "Upgrades/Upgrade List")]
    public class UpgradeData : ScriptableObject
    {
        [Header("Available Upgrades")]
        public List<UpgradeOption> upgradeOptions = new List<UpgradeOption>();
    }

    [System.Serializable]
    public class UpgradeOption
    {
        public UpgradeType upgradeName;
        public string description;
        public Sprite icon;
        public float upgradeValue;

        public void ApplyUpgrade(GameObject player)
        {
            // Implement logic to apply this specific upgrade to the player
        }
    }

    public enum UpgradeType
    {
        Health,
        Damage,
        BulletVelocity,
        FireRate,
        Amount
    }

}

