using Local.UI.UseCases.VSGame;
using SO.UseCases.VS_Game;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Local.VS_Game
{
    public class ExperienceSystem : MonoBehaviour
    {
        [SerializeField] private Slider _experienceBar;
        [SerializeField] private TextMeshProUGUI _levelText;
        [SerializeField] private float _experienceFactor;
        [SerializeField] private UpgradeData _upgradeData;
        
        private float _experience=0;
        private float _experienceNeeded;
        private int _level=1;
        private int _maxLevel = 100;
        private int _upgradesCount = 3;
        private List<UpgradeOption> _upgrades = new List<UpgradeOption>();

        private void Awake()
        {
            _upgrades = _upgradeData.upgradeOptions;
        }

            private void Start()
        {
            _experienceNeeded =  _experienceFactor * Mathf.Pow(_level, 2);
            UpdateExperienceBar();
        }


        public void AddExperience(float experience)
        {
            _experience += experience;
            if (_experience >= _experienceNeeded)
            {
                _level++;
                OnLevelUp();
                _experience -= _experienceNeeded;
                _experienceNeeded =  _experienceFactor * Mathf.Pow(_level, 2);
            }
            Debug.Log("Level: " + _level + " Experience: " + _experience + " Experience Needed: " + _experienceNeeded);
            UpdateExperienceBar();
        }

        public void UpdateExperienceBar()
        {
            _experienceBar.value = _experience / _experienceNeeded;
        }

        public void OnLevelUp()
        {
            //Select random upgrades
            List<UpgradeOption> upgradesSelection = new List<UpgradeOption>();

            for (int i = 0; i < _upgradesCount; i++)
            {
                int randomIndex = Random.Range(0, _upgrades.Count);
                upgradesSelection.Add(_upgrades[randomIndex]);
            }

            GameManager.Instance.ShowUpgradePanel(upgradesSelection);
            GameManager.Instance.StopTimeFlow();

            _levelText.text = "Level " + _level;
        }
    }
}

