using Global.UseCases.GameState;
using Local.VS_Game;
using NSubstitute;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.Airport_Game
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] GameObject _uiManager;
        [SerializeField] private bool isTesting;
        [SerializeField] private SuitcaseManager _suitcaseManager;
        [SerializeField] private ConveyorBelt _conveyorBelt;

        [SerializeField] private ItemBin _goodItemBin;
        [SerializeField] private ItemBin _badItemBin;


        #region Simulation Variables

        [Header("Simulation Variables")]

        [SerializeField] private int _minItemCount;
        [SerializeField] private int _maxItemCount;

        [SerializeField] private int _maxBadItemCount = 2;
        [SerializeField] private float _badItemProbability = 0.05f;

        #endregion

        public static GameManager Instance;

        private int _currentBadItemCount = 0;
        private int _currentItemCount = 10;
        

        private void Start()
        {
            if (!isTesting)
            {
                StartGame(GameState.Airport.Menu);
                GameStateManager.Instance.OnGameStateChanged += StartGame;
            }
            else
            {
                StartGame(GameState.Airport.Playing);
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
        
        public void CheckSuitcase()
        {

            if ((_goodItemBin.AreAllItemsGood() || _goodItemBin.GetItemCount() == 0) && (!_badItemBin.AreAllItemsGood() || _badItemBin.GetItemCount() == 0) && _goodItemBin.GetItemCount()+_badItemBin.GetItemCount()== _currentItemCount)
            {
                Debug.Log("All good");


                _suitcaseManager.ClearSuitcaseItems();

                //Animation
                _conveyorBelt.StartScrolling();

                _currentItemCount = UnityEngine.Random.Range(_minItemCount, _maxItemCount);
                
                if(UnityEngine.Random.Range(0f, 1f) < _badItemProbability)
                {
                    _currentBadItemCount = UnityEngine.Random.Range(1, _maxBadItemCount);
                }

                _suitcaseManager.SpawnSuitcaseItems(_currentItemCount, _currentBadItemCount);
            }
            else
            {
                Debug.Log("You lost");
            }


        }



        private void StartGame(Enum gameState)
        {
            Debug.Log($"Game started with state: {gameState}");

            if (gameState is GameState.Airport airportState)
            {
                switch (airportState)
                {
                    case GameState.Airport.Menu:
                        Debug.Log("Airport Menu");
                        /*_uiManager.ShowStartingPanel();*/
                        break;
                    case GameState.Airport.Playing:
                        Debug.Log("Airport Playing");
                        /*                        _uiManager.ShowPlayerPanel();*/

                        _currentItemCount = UnityEngine.Random.Range(_minItemCount, _maxItemCount);

                        if (UnityEngine.Random.Range(0f, 1f) < _badItemProbability)
                        {
                            _currentBadItemCount = UnityEngine.Random.Range(1, _maxBadItemCount);
                        }

                        _suitcaseManager.SpawnSuitcaseItems(_currentItemCount,_currentBadItemCount);
                        break;
                }
            }
        }
    }
}



