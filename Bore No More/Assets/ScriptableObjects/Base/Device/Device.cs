using UnityEngine;
using System.Collections.Generic;
using Local.BNMManager.DeviceInterface;

namespace SO.Device
{


    [CreateAssetMenu(fileName = "Device", menuName = "ScriptableObjects/Device", order = 1)]
    public class Device : ScriptableObject
    {
        public string deviceName;
        public List<DeviceProperty> properties;
    }


}

