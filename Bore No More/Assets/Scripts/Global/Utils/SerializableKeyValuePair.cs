using System;

namespace Global.Utils
{
    [Serializable]
    public class SerializableKeyValuePair<T>
    {
        public string key;   
        public T value;
    }
}