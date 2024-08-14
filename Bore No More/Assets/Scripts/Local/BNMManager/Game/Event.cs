using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.Game.Enums;
using System;

namespace Local.BNMManager.Game
{
    [Serializable]
    public class Event 
    {
        public string Name;
        public Condition Condition;
        public bool isContinous;
        private bool hasTriggered=false;
        private float lastTriggeredTime=0;
        public float triggerCooldown = 1f;

        public void Reset()
        {
            hasTriggered = false;
            lastTriggeredTime = 0;
        }

        public bool ConditionMet(float value)
        {
            bool result = Condition.Check(value);
            Debug.Log($"Event {Name} condition met: {result}");
            return result;
        }

        public bool CanTrigger(float currentTime)
        {
            Debug.Log($"Checking if can trigger {Name} with last triggered time {lastTriggeredTime} and current time {currentTime} and cooldown {triggerCooldown}");
            if (isContinous)
            {
                return true;
            }
            else
            {
                bool canTrigger = !hasTriggered || (currentTime - lastTriggeredTime) > triggerCooldown;
                Debug.Log($"Can Trigger: {canTrigger}");
                if (canTrigger)
                {
                    hasTriggered = true;
                    lastTriggeredTime = currentTime;
                }
                return canTrigger;
            }
        }
    }
}

