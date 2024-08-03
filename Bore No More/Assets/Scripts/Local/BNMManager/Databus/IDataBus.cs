using Local.BNMManager.Device.Streamers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace DataBus
{
    public interface IDataBus
    {
        void RegisterListener(IDataListener listener);
        void UnregisterListener(IDataListener listener);
        void NotifyDataReceived(TensorOrOtherDict data);
    }

    public interface IDataListener
    {
        void OnDataReceived(TensorOrOtherDict data);
    }
}
