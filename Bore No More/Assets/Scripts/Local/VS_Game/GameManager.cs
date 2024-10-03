using Global.UseCases.GameState;
using Local.UI.UseCases.VSGame;
using System;
using UnityEditor.Build;
using UnityEngine;

namespace Local.VS_Game
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] VSGameUIManager _uiManager;
        [SerializeField] bool isTesting;
        
        public static GameManager Instance;
        

        private void Start()
        {
            if(!isTesting)
            {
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
                        break;
                }
            }
        }

        public void EndGame()
        {
            Debug.Log("Game Ended");
        }
    }
}
