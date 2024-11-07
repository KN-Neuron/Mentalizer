using System;

namespace Global.Utils
{
    [Serializable]
    public class SerializableKeyValuePair<T>
    {
        public string key;   
        public T value;

        public void Deconstruct(out string deconstructedKey, out T deconstructedValue)
        {
            deconstructedKey = key;
            deconstructedValue = value;
        }
    }
}