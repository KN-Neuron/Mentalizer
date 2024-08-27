using SO.Device;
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

            foreach (var dataRow in data)
            {
                // Apply preprocessing effects on the data row
                foreach (var effect in ppEffects)
                {
                   // effect.ApplyEffect(dataRow);
                }

                // Example: Filtering based on dataColumnStates
                for (int i = 0; i < dataRow.Length; i++)
                {
                    if (!dataColumnStates[i])
                    {
                        dataRow[i] = 0; // Example action: Zero out the data if the column is disabled
                    }
                }
            }

            Debug.Log("Data processing complete.");
        }

        // Callback method for the event
        private void OnDataReceived(DataReceivedEvent dataEvent)
        {
            // Pass the received data to the pipeline for processing
            ProcessData(dataEvent.Data);
        }
    }
}
