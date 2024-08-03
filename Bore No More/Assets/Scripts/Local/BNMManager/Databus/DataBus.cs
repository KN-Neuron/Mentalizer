using Local.BNMManager.Device.Streamers;
using System.Collections.Generic;
using UnityEngine;

namespace DataBus
{
    public class DataBus : MonoBehaviour, IDataBus
    {
        private List<IDataListener> _listeners = new List<IDataListener>();

        public void RegisterListener(IDataListener listener)
        {
            if (!_listeners.Contains(listener))
            {
                _listeners.Add(listener);
            }
        }

        public void UnregisterListener(IDataListener listener)
        {
            if (_listeners.Contains(listener))
            {
                _listeners.Remove(listener);
            }
        }

        public void NotifyDataReceived(TensorOrOtherDict data)
        {
            foreach (var listener in _listeners)
            {
                listener.OnDataReceived(data);
            }
        }
    }
}
