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
            copy.columns = new List<DataColumn>();

            foreach (var property in original.columns)
            {
                DataColumn propertyCopy = new DataColumn
                {
                    dataColumnName = property.dataColumnName,
                    isEnabled = property.isEnabled
                };
                copy.columns.Add(propertyCopy);
            }

            return copy;
        }
    }
}
