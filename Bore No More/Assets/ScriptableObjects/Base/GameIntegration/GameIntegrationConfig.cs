using Local.BNMManager;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SO.GameIntegration
{
    [CreateAssetMenu(fileName = "GameIntegrationConfig", menuName = "ScriptableObjects/Configs/GameIntegrationConfig", order = 1)]
    public class GameIntegrationConfig : ScriptableObject, IConfig
    {
        public List<Local.BNMManager.Game.Event> events= new List<Local.BNMManager.Game.Event>();
    }
}

