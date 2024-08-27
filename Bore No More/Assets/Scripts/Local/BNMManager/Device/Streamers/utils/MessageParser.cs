using System;
using System.Globalization;
using UnityEngine;

namespace Local.BNMManager.Device.Streamers.utils
{
    public static class MessageParser
    {
        public static float[] ParseRow(string text, char separator)
        {
            string[] numbersStr = text.Split(separator);
            try
            {
                return Array.ConvertAll(numbersStr, s => float.Parse(s, CultureInfo.InvariantCulture));
            }
            catch (Exception e)
            {
                Debug.LogError($"Error during parsing: {e.Message} {text}");
                return new float[0];
            }
            
        }
    }
}