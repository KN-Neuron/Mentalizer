using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.DataBus
{
    public interface IEvent { }


    // to create a new type of event, create a new struct that implements IEvent and is a struct and has data that we want to pass
    public struct Events : IEvent { }

    public struct DataReceivedEventTest : IEvent
    {
        public string data;
        public DataReceivedEventTest(string data)
        {
            this.data = data;
        }
        
    }

    public struct DataReceivedEvent : IEvent
    {
        public List<float[]> Data { get; }

        public DataReceivedEvent(List<float[]> data)
        {
            Data = data;
        }
    }

    public struct DataPreprocessedEvent : IEvent
    {
        public List<float[]> Data { get; }

        public DataPreprocessedEvent(List<float[]> data)
        {
            Data = data;
        }
    }

}

