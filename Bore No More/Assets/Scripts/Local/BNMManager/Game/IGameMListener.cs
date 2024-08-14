using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Game
{
    public interface IGameMListener
    {
        void OnEventTriggered(string eventName, EventPackage eventState);
    }
}
