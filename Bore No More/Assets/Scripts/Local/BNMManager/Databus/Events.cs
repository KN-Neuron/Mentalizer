using Local.BNMManager.Device.Streamers;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEditor.PlayerSettings;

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
        public Matrix Data { get; }

        public DataReceivedEvent(Matrix data)
        {
            Data = data;
        }

        public DataReceivedEvent(List<float[]> data)
        {
            Data = new Matrix();
            Data.data = data;
        }
    }

    public struct DataPreprocessedEvent : IEvent
    {
        public Matrix Data { get; }

        public DataPreprocessedEvent(List<float[]> data)
        {
            Data = new Matrix();
            Data.data = data;
        }

        public DataPreprocessedEvent(Matrix data)
        {
            Data = data;
        }

    }


    public struct DataClassifiedEvent : IEvent
    {
        //przyda siê jakiœ identyfikator klasyfikatora(topic) np nazwa klasyfikatora albo cos w ten deseñ, ¿eby GameManager wiedzia³ który klasyfikator wywo³a³ event
        //proponuje ¿eby wynikiem klasyfikatora by³ Matrix(), bo klasyfikator bêdzie wypluwa³ liste floatów wiêc pasuje ~Kuba
        public Matrix Data { get; }

        public DataClassifiedEvent(List<float[]> data)
        {
            Data = new Matrix();
            Data.data = data;
        }
        public DataClassifiedEvent(Matrix data)
        {
            Data = data;
        }
    }


}

