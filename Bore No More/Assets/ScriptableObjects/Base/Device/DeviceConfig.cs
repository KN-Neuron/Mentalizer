using System.Collections;
using System.Collections.Generic;
using Local.BNMManager;
using UnityEngine;
using UnityEngine.Serialization;


namespace SO.Device
{


    [CreateAssetMenu(fileName = "DeviceConfig", menuName = "ScriptableObjects/Configs/DeviceConfig", order = 2)]
    public class DeviceConfig : ScriptableObject
    {
        public Device selectedDevice;
        
        [Header("Connection Settings")]
        public string ipAddress;
        public int port;
        [Tooltip("In seconds")]public int connectionTimeout;
        public Format format;
        public string delimiter;
        public int bytesBufferSize;
    }

    public enum Format
    {
        Ascii,
    }
}