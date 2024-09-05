using Local.BNMManager;
using Local.BNMManager.DataBus;
using Local.BNMManager.Game;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

namespace Local.UI.GameMTest
{
    public class BoringButtonController : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private string eventName = "BORING AH GAME";
        [SerializeField] private float eventValue = 100f;

        private void Start()
        {
            if (button != null )
            {
                button.onClick.AddListener(() => EventBus<DataClassifiedEvent>.Raise(new DataClassifiedEvent()));
            }
        }

        public void SetEventValue(float newValue)
        {
            eventValue = newValue;
        }
    }
}

