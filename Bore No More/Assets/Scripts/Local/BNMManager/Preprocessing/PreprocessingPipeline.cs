using System;
using System.Collections.Generic;
using Local.BNMManager.DataBus;
using Local.BNMManager.Preprocessing.PPEffects;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Local.BNMManager.Preprocessing
{
    [Serializable]
    public class PreprocessingPipeline
    {
        public List<bool> dataColumnStates = new();
        public List<PPEffect> ppEffects = new();
        public string classifierName; // TODO: ELABORATE ON THIS
        private EventBinding<DataReceivedEvent> _dataReceivedBinding;

        public PreprocessingPipeline()
        {
            _dataReceivedBinding = new EventBinding<DataReceivedEvent>(OnDataReceived);
            EventBus<DataReceivedEvent>.Register(_dataReceivedBinding);
        }

        public void CreateEffects()
        {
            var effects = new PPEffect[ppEffects.Count];
            ppEffects.CopyTo(effects);
            // ppEffects.Clear();
            
            foreach (var effect in effects)
            {
                // ppEffects.Add(_instantiateEffect(effect));
            }
        }

        private PPEffect _instantiateEffect(PPEffect effectConfig)
        {
            var type = Type.GetType(effectConfig.EffectName);
            if (type == null)
            {
                Debug.LogError($"Non-existing effect: {effectConfig.EffectName}");
                return null;
            }

            var effect = Activator.CreateInstance(type);
            
            foreach(var field in type.GetFields())
            {
                var value = effectConfig.kwargs.Get(field.Name);
               // TODO: Check fieldName type and convert its value accordingly 
               field.SetValue(effect, value);
            }
            return null;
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

        public static explicit operator PreprocessingPipeline(Object v)
        {
            throw new NotImplementedException();
        }
    }
}