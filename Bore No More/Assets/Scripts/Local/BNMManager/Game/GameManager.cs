using Global.Utils;
using SO.GameIntegration;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Tracing;
using UnityEngine;

namespace Local.BNMManager.Game
{

    public class GameManager : MonoBehaviour, ISubManager
    {
        private GameIntegrationConfig _gameIntegrationConfig;

        private Publisher<string, EventPackage> _eventPublisher = new Publisher<string, EventPackage>();
        private Dictionary<string, Event> _events = new Dictionary<string, Event>();

        public void Bind()
        {
            // Bind to databus
        }

        public void Init()
        {
            // Initialize game manager
        }

        public void Load(IConfig config)
        {
            _gameIntegrationConfig = config as GameIntegrationConfig;
            
            if (_gameIntegrationConfig != null)
            {
                foreach (var gameEvent in _gameIntegrationConfig.events)
                {
                    gameEvent.Reset();
                    _events[gameEvent.Name] = gameEvent;
                }
            }
        }

        public void CheckConditions(float newValue, string eventName)
        {
            float currentTime = Time.time;
            if (_events.ContainsKey(eventName))
            {
                var gameEvent = _events[eventName];

                if (gameEvent.ConditionMet(newValue) && gameEvent.CanTrigger(currentTime))
                {
                    TriggerEvent(eventName, newValue);
                }
            }
            else
            {
                Debug.LogWarning($"Event {eventName} not found in the event list.");
            }
        }



        public void RegisterListener(string eventName, IGameMListener listener)
        {
            Debug.Log($"Registering listener for event {eventName}");
            _eventPublisher.Subscribe(eventName, (eventState) => listener.OnEventTriggered(eventName, eventState));
        }

        public void UnregisterListener(string eventName, IGameMListener listener)
        {
            _eventPublisher.Unsubscribe(eventName, (eventState) => listener.OnEventTriggered(eventName, eventState));
        }

        //Refactor to call it from BNMManager
        public void TriggerEvent(string eventName, float currentValue)
        {
            var eventPackage = new EventPackage(eventName, currentValue);
            _eventPublisher.TriggerEvent(eventName, eventPackage);
        }

        public void TriggerEvent<T>(string eventName, float currentValue, T additionalData)
        {
            var eventPackage = new EventPackage<T>(eventName, currentValue, additionalData);
            _eventPublisher.TriggerEvent(eventName, eventPackage);
        }
        
 

  
    }


}



