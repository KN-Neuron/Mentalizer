using UnityEngine;
using System.Collections.Generic;
using Local.BNMManager;
using SO.Device;

namespace Global.Utils
{
    public static class DeviceCopyUtility
    {
        public static Device CopyDevice(Device original)
        {
            Device copy = ScriptableObject.CreateInstance<Device>();
            copy.deviceName = original.deviceName;
            copy.properties = new List<DataBlob>();

            foreach (var property in original.properties)
            {
                DataBlob propertyCopy = new DataBlob
                {
                    dataColumnName = property.dataColumnName,
                    isEnabled = property.isEnabled
                };
                copy.properties.Add(propertyCopy);
            }

            return copy;
        }
    }
}
