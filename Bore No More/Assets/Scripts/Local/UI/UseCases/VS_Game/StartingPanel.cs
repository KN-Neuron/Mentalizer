using Global.UseCases.GameState;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Local.UI.UseCases.VSGame
{
    public class StartingPanel : MonoBehaviour
    {
        [SerializeField] private StartGameButtonController _startGameButtonController;

        private void Start()
        {
            _startGameButtonController.AddListener(()=> { GameStateManager.Instance.ChangeGameState(GameState.VampireSurvivor.Playing); });
        }
    }
}