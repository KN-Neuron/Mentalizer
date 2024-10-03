using Global.UseCases.GameState;
using Local.VS_Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Local.UI.UseCases.VSGame
{
    public class StartGameButtonController : MonoBehaviour, IButtonController
    {
        [SerializeField] private Button _startGameButton;

        public void Awake()
        {
            AddListener(() => { GameStateManager.Instance.ChangeGameState(GameState.VampireSurvivor.Playing); });
        }

        public void AddListener(UnityAction listener)
        {
            _startGameButton.onClick.AddListener(listener);
        }

        public void RemoveListener(UnityAction listener)
        {
            _startGameButton.onClick.RemoveListener(listener);
        }

        public void SetEnabled(bool enabled)
        {
            _startGameButton.enabled = enabled;
        }

        public void Trigger()
        {
            _startGameButton.onClick.Invoke();
        }
    }
}
