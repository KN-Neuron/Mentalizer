using UnityEngine;
using System.Collections.Generic;
using Local.BNMManager;
using UnityEngine.Serialization;

namespace SO.Device
{


    [CreateAssetMenu(fileName = "Device", menuName = "ScriptableObjects/Device", order = 1)]
    public class Device : ScriptableObject
    {
        public string deviceName;
        [FormerlySerializedAs("properties")] public List<DataColumn> columns; 
        
    }


}

