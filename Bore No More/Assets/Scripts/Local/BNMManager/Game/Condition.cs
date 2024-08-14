using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Game
{
    [System.Serializable]
    public class Condition
    {
        public Enums.Criteria criteria;
        public float value;

        public bool Check(float newValue)
        {
            Debug.Log($"Checking condition {criteria} with value {value} and new value {newValue}");
            switch (criteria)
            {
                case Enums.Criteria.GreaterThan:
                    Debug.Log($"Greater than: {newValue > value}");
                    return newValue > value;
                case Enums.Criteria.LessThan:
                    return newValue < value;
                case Enums.Criteria.Equal:
                    return Mathf.Approximately(newValue, value);
                case Enums.Criteria.GreaterOrEqual:
                    return newValue >= value;
                case Enums.Criteria.LessOrEqual:
                    return newValue <= value;
                default:
                    return false;
            }
        }
   
    }
}

