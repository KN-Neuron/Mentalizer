using Local.BNMManager.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Testing
{
    public class GameEventZZZTest : MonoBehaviour, IGameMListener
    {

        private void Start()
        {
            BNMManager.Instance.RegisterToEvent("ZZZ", this);
        }

        private void OnDestroy()
        {
            BNMManager.Instance.UnregisterFromEvent("ZZZ", this);
        }



        public void OnEventTriggered(string eventName, EventPackage eventState)
        {
            Debug.Log($"Event {eventName} triggered with value {eventState.CurrentValue}");
        }
    }
}



