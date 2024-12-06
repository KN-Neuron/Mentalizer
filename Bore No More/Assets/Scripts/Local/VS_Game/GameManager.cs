using Global.UseCases.GameState;
using Local.UI.UseCases.VSGame;
using SO.UseCases.VS_Game;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

namespace Local.VS_Game
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private VSGameUIManager _uiManager;
        [SerializeField] private bool isTesting;
        [SerializeField] private SpawnManager _spawnManager;
        [SerializeField] private TextMeshProUGUI _timerText;

        public static GameManager Instance;

        private Player _player;

        // Timer fields
        private float _timeElapsed;
        private bool _isTimerRunning;

        private void Start()
        {
            _player = FindObjectOfType<Player>();
            if (!isTesting)
            {
                StartGame(GameState.VampireSurvivor.Menu);
                GameStateManager.Instance.OnGameStateChanged += StartGame;
            }
            else
            {
                StartGame(GameState.VampireSurvivor.Playing);
            }

            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnDestroy()
        {
            if (!isTesting && GameStateManager.Instance != null)
            {
                GameStateManager.Instance.OnGameStateChanged -= StartGame;
            }
        }

        private void Update()
        {
            if (_isTimerRunning)
            {
                _timeElapsed += Time.deltaTime;
                UpdateTimerDisplay();
            }
        }

        private void StartTimer()
        {
            _timeElapsed = 0f;
            _isTimerRunning = true;
            UpdateTimerDisplay(); 
        }

        public void ResetTimer()
        {
            _timeElapsed = 0f;
            UpdateTimerDisplay();
        }

        public void StopTimer()
        {
            _isTimerRunning = false;
        }

        private void UpdateTimerDisplay()
        {
            int totalSeconds = Mathf.FloorToInt(_timeElapsed);
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60;
            _timerText.text = $"{minutes}:{seconds:00}";
        }

        private void StartGame(Enum gameState)
        {
            Debug.Log($"Game started with state: {gameState}");

            if (gameState is GameState.VampireSurvivor vampireState)
            {
                switch (vampireState)
                {
                    case GameState.VampireSurvivor.Menu:
                        Debug.Log("VampireSurvivor Menu");
                        _uiManager.ShowStartingPanel();
                        // Stop timer if we move back to menu
                        _isTimerRunning = false;
                        ResetTimer();
                        break;
                    case GameState.VampireSurvivor.Playing:
                        Debug.Log("VampireSurvivor Playing");
                        _uiManager.ShowPlayerPanel();
                        _player.GetComponent<Shooter>().StartShooting();
                        _spawnManager.StartSpawning();
                        StartTimer(); 
                        break;
                }
            }
        }

        public void ShowUpgradePanel(List<UpgradeOption> upgradesSelection)
        {
            _uiManager.ShowUpgradePanel(upgradesSelection);
        }

        public void StopTimeFlow()
        {
            Time.timeScale = 0;
        }

        public void ResumeTimeFlow()
        {
            Time.timeScale = 1;
        }

        public void ApplySelectedUpgrade(UpgradeOption selectedUpgrade)
        {
            if (_player == null)
            {
                _player = FindObjectOfType<Player>();
            }

            _player.ApplyUpgrade(selectedUpgrade);

            _uiManager.HideAllPanels();
            ResumeTimeFlow();
        }

        public void EndGame()
        {
            GameStateManager.Instance.ChangeGameState(GameState.VampireSurvivor.Menu);
        }
    }
}
