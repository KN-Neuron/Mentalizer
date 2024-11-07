using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Global.Utils
{
    
    [Serializable]
    public class Kwargs : IEnumerable<SerializableKeyValuePair<string>>
    {
        // TODO: Replace with Dictionary
        [SerializeField] private List<SerializableKeyValuePair<string>> kwargs = new();

        public void Set(string key, string value)
        {
            foreach (var item in kwargs)
            {
                if (item.key == key)
                {
                    item.value = value;
                    return;
                }
            } 
            Add(key, value);
        }
        
        public string Get(string key)
        {
            return kwargs
                .Where(kwarg => kwarg.key == key)
                .Select(kwarg => kwarg.value)
                .FirstOrDefault() ?? "";
        }
        public void Add(string key, string value)
        {
            kwargs.Add(new SerializableKeyValuePair<string> {key = key, value = value});
        }

        public IEnumerator<SerializableKeyValuePair<string>> GetEnumerator()
        {
            return kwargs.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}