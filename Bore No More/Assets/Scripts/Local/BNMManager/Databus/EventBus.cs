using Local.BNMManager.Device.Streamers;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace Local.BNMManager.DataBus
{
    public static class EventBus<T> where T : IEvent
    {
        static readonly HashSet<IEventBinding<T>> bindings = new HashSet<IEventBinding<T>>();

        public static void Register(IEventBinding<T> binding)
        {
            bindings.Add(binding);
        }

        public static void Unregister(IEventBinding<T> binding)
        {
            bindings.Remove(binding);
        }

        public static void Raise(T @event)
        {
            foreach (var binding in bindings)
            {
                binding.OnEvent.Invoke(@event);
                binding.OnEventNoArgs.Invoke();
            }
        }

        static void clear()
        {
            bindings.Clear();
        }
    }

}