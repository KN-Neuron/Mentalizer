using Local.BNMManager.Game;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Testing
{
    public class GameEventListenerTest : MonoBehaviour, IGameMListener
    {

        private void Start()
        {
            BNMManager.Instance.RegisterToEvent("BORING AH GAME",this);
            BNMManager.Instance.RegisterToEvent("ZZZ", this);
        }

        private void OnDestroy()
        {
            BNMManager.Instance.UnregisterFromEvent("BORING AH GAME",this);
        }

     

        public void OnEventTriggered(string eventName, EventPackage eventState)
        {
            Debug.Log($"Event {eventName} triggered with value {eventState.CurrentValue}");
        }
    }
}



