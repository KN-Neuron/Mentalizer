using Global.UseCases.GameState;
using Local.UI.UseCases.VSGame;
using SO.UseCases.VS_Game;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Local.VS_Game
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] VSGameUIManager _uiManager;
        [SerializeField] bool isTesting;
        [SerializeField] SpawnManager _spawnManager;

        public static GameManager Instance;

        private Player _player;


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
            if (!isTesting)
            {
                GameStateManager.Instance.OnGameStateChanged -= StartGame;
            }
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
                        break;
                    case GameState.VampireSurvivor.Playing:
                        Debug.Log("VampireSurvivor Playing");
                        _uiManager.ShowPlayerPanel();
                        _player.GetComponent<Shooter>().StartShooting();
                        _spawnManager.StartSpawning();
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
