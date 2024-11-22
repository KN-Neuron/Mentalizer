using Global.Utils;
using SO.GameIntegration;
using System;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Game
{

    public class GameManager : MonoBehaviour, ISubManager
    {
        private GameIntegrationConfig _gameIntegrationConfig;

        private Publisher<string, EventPackage> _eventPublisher = new Publisher<string, EventPackage>();
        private Dictionary<string, Event> _events = new Dictionary<string, Event>();
        private Dictionary<IGameMListener, Action<EventPackage>> _listenerActions = new Dictionary<IGameMListener, Action<EventPackage>>();

        private EventBinding<DataClassifiedEvent> _dataClassifiedEventBinding;

        public void Bind()
        {
            _dataClassifiedEventBinding = new EventBinding<DataClassifiedEvent>(CheckConditions);
            EventBus<DataClassifiedEvent>.Register(_dataClassifiedEventBinding);
        }
        
        public void Init()
        {

        }

        public void Test()
        {
            Debug.Log("Test");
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
        
        public void CheckConditions(DataClassifiedEvent dataClassifiedEvent)
        {
            var data = dataClassifiedEvent.Data.data;

/*
            Debug.Log("Data Points:" + data[0][0] + " " + data[0][1]);*/




            /*            if (dataClassifiedEvent.Data.name == "BNM classifier")
                            Debug.Log("Checking conditions");
                        else 
                            Debug.Log("Check different conditions"); */

            CheckConditions(data[0][1], "ZZZ");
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
            if (!_listenerActions.ContainsKey(listener))
            {
                _listenerActions[listener] = (eventState) => listener.OnEventTriggered(eventName, eventState);
            }

            _eventPublisher.Subscribe(eventName, _listenerActions[listener]);
        }

        public void UnregisterListener(string eventName, IGameMListener listener)
        {
            if (_listenerActions.ContainsKey(listener))
            {
                _eventPublisher.Unsubscribe(eventName, _listenerActions[listener]);
                _listenerActions.Remove(listener); 
            }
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



