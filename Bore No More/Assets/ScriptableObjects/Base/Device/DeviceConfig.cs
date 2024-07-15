using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SO.Device
{


    [CreateAssetMenu(fileName = "DeviceConfig", menuName = "ScriptableObjects/DeviceConfig", order = 2)]
    public class DeviceConfig : ScriptableObject
    {
        public Device selectedDevice;
    }

}