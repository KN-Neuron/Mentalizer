using System;
using System.Collections.Generic;
using UnityEngine;

namespace Global.UseCases.GameState
{
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        private GameType _currentGame;
        private Enum _currentGameState;

        public event Action<GameType> OnGameChanged;
        public event Action<Enum> OnGameStateChanged;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.Escape))
            {
                ChangeGameState(GameState.Common.MainMenu);
            }
        }

        public void ChangeGame(GameType gameType)
        {
            _currentGame = gameType;
            
            switch (_currentGame)
            {
                case GameType.Airport:
                    ChangeGameState(GameState.Airport.Menu);
                    break;
                case GameType.VampireSurvivor:
                    ChangeGameState(GameState.VampireSurvivor.Menu);
                    break;
                case GameType.None:
                    ChangeGameState(GameState.Common.MainMenu);
                    break;
            }
        }

        public void ChangeGameState<T>(T newState) where T : Enum
        {
            _currentGameState = newState;
            Debug.Log($"Game state changed to: {_currentGameState}");

            HandleStateChange(newState);
        }

        private void HandleStateChange<T>(T state) where T : Enum
        {
            if (state is GameState.Airport airportState)
            {
                switch (airportState)
                {
                    case GameState.Airport.Menu:
                        SceneLoader.Instance.LoadScene("Airport_Game");
                        break;
                    case GameState.Airport.Playing:
                        // Start Airport game
                        break;
                }
            }
            else if (state is GameState.VampireSurvivor vampireState)
            {
                switch (vampireState)
                {
                    case GameState.VampireSurvivor.Menu:
                        SceneLoader.Instance.LoadScene("VS_Game");
                        break;
                    case GameState.VampireSurvivor.Playing:
                        OnGameStateChanged.Invoke(vampireState);
                        break;
                }
            }
            else if (state is GameState.Common commonState)
            {
                switch (commonState)
                {
                    case GameState.Common.MainMenu:
                        SceneLoader.Instance.LoadScene("Main Menu");
                        break;
                }
            }
        }
    }
}
