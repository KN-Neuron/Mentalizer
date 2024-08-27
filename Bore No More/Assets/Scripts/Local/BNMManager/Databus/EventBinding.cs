using Local.BNMManager.Device.Streamers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DataBus
{
    public interface IEventBinding<T>
    {
        public Action<T> OnEvent { get; set; }
        public Action OnEventNoArgs { get; set; }
    }

    public class EventBinding<T> : IEventBinding<T> where T : IEvent
    {
        public Action<T> OnEvent = delegate { };

        public Action OnEventNoArgs = delegate { };

        Action<T> IEventBinding<T>.OnEvent { get => OnEvent; set => OnEvent = value; }
        Action IEventBinding<T>.OnEventNoArgs { get => OnEventNoArgs; set => OnEventNoArgs = value; }

        public EventBinding(Action<T> onEvent)
        {
            this.OnEvent = onEvent;
        }

        public EventBinding(Action onEvent)
        {
            this.OnEventNoArgs = onEvent;
        }

        public void Add(Action<T> onEvent)
        {
            OnEvent += onEvent;
        }

        public void Add(Action onEvent)
        {
            OnEventNoArgs += onEvent;
        }

        public void Remove(Action<T> onEvent)
        {
            OnEvent -= onEvent;
        }

        public void Remove(Action onEvent)
        {
            OnEventNoArgs -= onEvent;
        }
    }

}
