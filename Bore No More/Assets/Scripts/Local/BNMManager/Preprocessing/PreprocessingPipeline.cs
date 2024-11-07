using System;
using System.Collections.Generic;
using Global.Utils;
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
        public string classifierName; 
        private EventBinding<DataReceivedEvent> _dataReceivedBinding;

        public PreprocessingPipeline()
        {
            _dataReceivedBinding = new EventBinding<DataReceivedEvent>(_onDataReceived);
            EventBus<DataReceivedEvent>.Register(_dataReceivedBinding);
        }

        public void CreateEffects()
        {
            var effects = new PPEffect[ppEffects.Count];
            ppEffects.CopyTo(effects);
            ppEffects.Clear();
            
            foreach (var effect in effects)
            {
                var deserializedEffect = _instantiateEffect(effect);
                deserializedEffect.AssignBaseFieldsFrom(effect);
                Debug.Log($"Created effect: {deserializedEffect}");
                ppEffects.Add(deserializedEffect);
            }
        }

        private PPEffect _instantiateEffect(PPEffect effectConfig)
        {
            var effectType = Type.GetType(effectConfig.EffectName);
            if (effectType == null)
            {
                Debug.LogError($"Non-existing effect: {effectConfig.EffectName}");
                return null;
            }
            
            return KwargsDeserializer.Deserialize(effectType, effectConfig.kwargs);
        }

        // Method to process received data
        private void _processData(List<float[]> data)
        {
            Debug.Log("Processing data in PreprocessingPipeline...");

           // tutaj docelowo chyba to w pythonie brrr robione

            Debug.Log("Data processing complete.");

            EventBus<DataPreprocessedEvent>.Raise(new DataPreprocessedEvent(data));
        }

        // Callback method for the event
        private void _onDataReceived(DataReceivedEvent dataEvent)
        {
            // Pass the received data to the pipeline for processing
            _processData(dataEvent.Data.data);
        }

        public static explicit operator PreprocessingPipeline(Object v)
        {
            throw new NotImplementedException();
        }
    }
}