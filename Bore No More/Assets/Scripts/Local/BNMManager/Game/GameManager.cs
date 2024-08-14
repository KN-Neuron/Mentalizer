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
                    _events[gameEvent.Name] = gameEvent;
                }
            }
        }
        
        public void CheckConditions(float newValue)
        {
            foreach (var kvp in _events)
            {
                var eventName = kvp.Key;
                var gameEvent = kvp.Value;

         
                if (gameEvent.isContinous && gameEvent.ConditionMet(newValue))
                {
                    TriggerEvent(eventName, 100);  
                }
            }
        }



        public void RegisterListener(string eventName, IGameMListener listener)
        {
            _eventPublisher.Subscribe(eventName, (eventState) => listener.OnEventTriggered(eventName, eventState));
        }

        public void UnregisterListener(string eventName, IGameMListener listener)
        {
            _eventPublisher.Unsubscribe(eventName, (eventState) => listener.OnEventTriggered(eventName, eventState));
        }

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



