using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Global.Utils
{
    public class Publisher<TEventType, TEventData>
    {
        private readonly Dictionary<TEventType, List<Action<TEventData>>> _eventListeners  = new Dictionary<TEventType, List<Action<TEventData>>>();

        // Subscribe a listener to an event
        public void Subscribe(TEventType eventType, Action<TEventData> listener)
        {
            if (!_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType] = new List<Action<TEventData>>();
            }

            _eventListeners[eventType].Add(listener);
        }

        // Unsubscribe a listener from an event
        public void Unsubscribe(TEventType eventType, Action<TEventData> listener)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                _eventListeners[eventType].Remove(listener);
            }
        }

        // Trigger an event, notifying all subscribed listeners
        public void TriggerEvent(TEventType eventType, TEventData eventData)
        {
            if (_eventListeners.ContainsKey(eventType))
            {
                foreach (var listener in _eventListeners[eventType])
                {
                    listener(eventData);
                }
            }
        }
    }
}

