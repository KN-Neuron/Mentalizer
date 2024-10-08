using System.Collections.Generic;

namespace Local.BNMManager.Device.Streamers.utils
{
    public static class Flusher<T>
    {
        public static List<T> Flush(FreezableList<T> newData)
        {
            if (newData.Count == 0) return null;
            newData.Freeze(); // Freeze the list to prevent new data from being added
            var data = new List<T>(newData);
            newData.Clear(); 
            newData.Unfreeze(); // Unfreeze the list to allow new data to be added
            return data;
        }
    }
}