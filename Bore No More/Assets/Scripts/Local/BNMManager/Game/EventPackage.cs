using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Game
{
    [Serializable]
    public class EventPackage
    {
        public string EventName { get; private set; }
        public float CurrentValue { get; private set; }

        public EventPackage(string eventName, float currentValue)
        {
            EventName = eventName;
            CurrentValue = currentValue;
        }
    }

    [Serializable]
    public class EventPackage<T> : EventPackage
    {
        public T AdditionalData { get; private set; }

        public EventPackage(string eventName, float currentValue, T additionalData = default)
            : base(eventName, currentValue)
        {
            AdditionalData = additionalData;
        }
    }
}
