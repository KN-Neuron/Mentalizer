using System;
using System.Reflection;
using UnityEngine;

namespace Global.Utils
{
    public static class KwargsDeserializer<T>
    {
        public static T Deserialize(Type type, Kwargs configKwargs)
        {
            if (Activator.CreateInstance(type) is not T obj)
            {
                throw new Exception($"Failed to create instance of {type}");
            }
            _setKwargs(obj, configKwargs);
            return obj;
        }
        
        private static void _setKwargs(T obj, Kwargs configKwargs)
        {
            var type = obj.GetType();
            foreach (var (key, value) in configKwargs)
            {
                var field = type.GetField(key);
                if (field == null)
                {
                    Debug.LogError($"Non-existing field: {key} for {type}");
                    continue;
                }
                field.SetValue(obj, _deserializeValue(field, value));
            }
        }

        private static object _deserializeValue(FieldInfo field, string value)
        {
                switch (field.FieldType)
                { 
                    case { } t when t == typeof(float):
                        float.TryParse(value, out var floatValue);
                        return floatValue;
                    case { } t when t == typeof(int):
                        int.TryParse(value, out var intValue);
                        return intValue;
                    default:
                        throw new Exception($"Unsupported type {field.FieldType.Name}");
                }
        }
    }
}
