using SO.Device;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.Device.Streamers;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Preprocessing
{
    [System.Serializable]
    public class PreprocessingPipeline
    {
        public List<bool> dataColumnStates;
        public List<PPEffect> ppEffects;
        private EventBinding<DataReceivedEvent> _dataReceivedBinding;

        public PreprocessingPipeline()
        {
            ppEffects = new List<PPEffect>();
            dataColumnStates = new List<bool>();

            _dataReceivedBinding = new EventBinding<DataReceivedEvent>(OnDataReceived);
            EventBus<DataReceivedEvent>.Register(_dataReceivedBinding);
        }

        // Destructor to ensure unsubscribe
        ~PreprocessingPipeline()
        {
            EventBus<DataReceivedEvent>.Unregister(_dataReceivedBinding);
        }

        // Method to process received data
        public void ProcessData(List<float[]> data)
        {
            Debug.Log("Processing data in PreprocessingPipeline...");

           // tutaj docelowo chyba to w pythonie brrr robione

            Debug.Log("Data processing complete.");

            EventBus<DataPreprocessedEvent>.Raise(new DataPreprocessedEvent(data));
        }

        // Callback method for the event
        private void OnDataReceived(DataReceivedEvent dataEvent)
        {
            // Pass the received data to the pipeline for processing
            ProcessData(dataEvent.Data.data);
        }

        public static explicit operator PreprocessingPipeline(UnityEngine.Object v)
        {
            throw new NotImplementedException();
        }
    }
}
