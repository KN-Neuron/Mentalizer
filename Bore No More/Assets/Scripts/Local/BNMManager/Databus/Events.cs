using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.DataBus
{
    public interface IEvent { }


    // to create a new type of event, create a new struct that implements IEvent and is a struct and has data that we want to pass
    public struct Events : IEvent { }

    public struct DataReceivedEvent : IEvent
    {
        public string data;
        public DataReceivedEvent(string data)
        {
            this.data = data;
        }
        
    }

}

