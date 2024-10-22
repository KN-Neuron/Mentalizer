using System;
using System.Collections.Generic;
using UnityEngine;

namespace Global.Utils
{
    
    [Serializable]
    public class Kwargs: ISerializationCallbackReceiver
    {
        [SerializeField] private List<SerializableKeyValuePair<string>> kwargs = new();
        
        public void Add(string key, string value)
        {
            kwargs.Add(new SerializableKeyValuePair<string> {key = key, value = value});
        }
        
        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
        }
    }
}