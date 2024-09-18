using Global.UseCases.GameState;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

namespace Local.UI.UseCases.Common
{


    public class MenuBoardPanelController : MonoBehaviour
    {
        [SerializeField] private VSGameButtonController vsGameButton;
        [SerializeField] private FlashcardsButtonController flashcardButton;
        [SerializeField] private SettingsButtonController settingsButton;

        private void Start()
        {
            vsGameButton.AddListener(() => { GameStateManager.Instance.ChangeGame(GameType.VampireSurvivor); });
/*            flashcardButton.AddListener(() => { GameStateManager.Instance.ChangeGame(GameType.Flashcards); });
            settingsButton.AddListener(() => { GameStateManager.Instance.ChangeGame(GameType.None); });*/
        }
    }

}
