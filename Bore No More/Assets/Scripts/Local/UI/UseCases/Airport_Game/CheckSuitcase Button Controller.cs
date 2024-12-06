using Local.Airport_Game;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Local.UI.Airport_Game
{
    public class CheckSuitcaseButtonController : MonoBehaviour, IButtonController
    {
        [SerializeField] private Button _checkSuitcaseButton;

        private void Awake()
        {
            AddListener(
                () => { GameManager.Instance.CheckSuitcase(); });
        }

        public void AddListener(UnityAction listener)
        {
            _checkSuitcaseButton.onClick.AddListener(listener);
        }

        public void OnButtonClicked()
        {
            GameManager.Instance.CheckSuitcase();
        }

        public void RemoveListener(UnityAction listener)
        {
            throw new System.NotImplementedException();
        }

        public void SetEnabled(bool enabled)
        {
            throw new System.NotImplementedException();
        }

        public void Trigger()
        {
            throw new System.NotImplementedException();
        }
    }


}

