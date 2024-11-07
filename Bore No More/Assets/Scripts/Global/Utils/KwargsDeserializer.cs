using System;
using System.Reflection;
using Local.BNMManager.Preprocessing.PPEffects;

namespace Global.Utils
{
    public static class KwargsDeserializer
    {
        public static PPEffect Deserialize(Type effectType, Kwargs effectConfigKwargs)
        {
            if (Activator.CreateInstance(effectType) is not PPEffect effect)
            {
                throw new Exception($"Failed to create instance of {effectType}");
            }
            _setKwargs(effect, effectConfigKwargs);
            return effect;
        }
        
        private static void _setKwargs(PPEffect effect, Kwargs effectConfigKwargs)
        {
            var effectType = effect.GetType();
            foreach (var (key, value) in effectConfigKwargs)
            {
                var field = effectType.GetField(key);
                field.SetValue(effect, _deserializeValue(field, value));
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
