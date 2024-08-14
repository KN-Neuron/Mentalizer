using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.Game.Enums;
using System;

namespace Local.BNMManager.Game
{
    [Serializable]
    public struct Event 
    {
        public string Name;
        public Condition Condition;
        public bool isContinous;

        public bool ConditionMet(float value)
        {
            return Condition.Check(value);
        }
    }
}

