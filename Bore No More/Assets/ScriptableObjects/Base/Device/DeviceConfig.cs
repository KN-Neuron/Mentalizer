using Local.BNMManager.Device.Streamers;
using Local.BNMManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SO.Device
{
    [CreateAssetMenu(fileName = "DeviceConfig", menuName = "ScriptableObjects/Configs/DeviceConfig", order = 2)]
    public class DeviceConfig : ScriptableObject, IConfig
    {
        public Device selectedDevice;

        public StreamerType streamerType;

        [Header("Connection Settings")] public string ipAddress;
        public int port;
        [Tooltip("In seconds")] public int connectionTimeout;
        public Format format;
        public string delimiter;
        public int bytesBufferSize;
    }

    public enum Format
    {
        Ascii,
        UTF8,
    }
}