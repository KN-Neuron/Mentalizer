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

        [SerializeField] private float _suitcaseSpawnPointMove;
        [SerializeField] private float _suitcaseFinalPointMove;
        [SerializeField] private Vector3 _suitcaseStartPoint;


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
        private SpriteRenderer _suitcaseSprite;
        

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

            _suitcaseSprite = _suitcaseManager.GetComponentInChildren<SpriteRenderer>();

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
                StartCoroutine(SuitcaseMovement());
              
            }
            else
            {
                Debug.Log("You lost");
            }


        }

        IEnumerator SuitcaseMovement()
        {
            var suitcaseColor = _suitcaseSprite.color;
            suitcaseColor.a = 255f;




            _suitcaseSprite.color = suitcaseColor;


            _conveyorBelt.StartScrolling();
            MoveSuitcaseLeft(_suitcaseFinalPointMove, 2f);
            StartCoroutine(ConveyorMovement());

            yield return new WaitForSeconds(2f);

            _suitcaseSprite.transform.position = new Vector3(_suitcaseSpawnPointMove, _suitcaseSprite.transform.position.y);

            _conveyorBelt.StartScrolling();
            MoveSuitcaseLeft( Math.Abs(_suitcaseStartPoint.x - _suitcaseSpawnPointMove), 2f);
            StartCoroutine(ConveyorMovement());

            yield return new WaitForSeconds(2f);

            _currentItemCount = UnityEngine.Random.Range(_minItemCount, _maxItemCount);

            if (UnityEngine.Random.Range(0f, 1f) < _badItemProbability)
            {
                _currentBadItemCount = UnityEngine.Random.Range(1, _maxBadItemCount);
            }

            _suitcaseManager.SpawnSuitcaseItems(_currentItemCount, _currentBadItemCount);

            suitcaseColor.a = 0.77f;




            _suitcaseSprite.color = suitcaseColor;
        }

        IEnumerator ConveyorMovement()
        {
            yield return new WaitForSeconds(2f);
            _conveyorBelt.StopScrolling();
        }

        public void MoveSuitcaseLeft(float distance, float duration)
        {
            StartCoroutine(MoveSuitcaseCoroutine(distance, duration));
        }

        private IEnumerator MoveSuitcaseCoroutine(float distance, float duration)
        {
            if (_suitcaseSprite == null)
            {
                Debug.LogError("Suitcase sprite not assigned!");
                yield break;
            }

            Vector3 startPosition = _suitcaseSprite.transform.position;
            Vector3 targetPosition = startPosition + Vector3.left * distance;
            float elapsedTime = 0f;

            while (elapsedTime < duration)
            {
                _suitcaseSprite.transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / duration);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            // Ensure the sprite ends exactly at the target position
            _suitcaseSprite.transform.position = targetPosition;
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



