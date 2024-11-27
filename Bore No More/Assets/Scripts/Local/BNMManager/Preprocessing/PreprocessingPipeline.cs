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
            Debug.Log("ppEffects count" + ppEffects.Count);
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
            
            return KwargsDeserializer<PPEffect>.Deserialize(effectType, effectConfig.kwargs);
        }

        // Method to process received data
        public void ProcessData(Matrix data)
        {
            Debug.Log($"Starting recursive data {data.GetShapeAsString()} processing in PreprocessingPipeline...");
            // Start the recursive processing from the first effect
            if (ppEffects.Count > 0)
            {
                Matrix result = ProcessEffectRecursively(0, data);
                if (result == null) return;
                
                result.name = classifierName; 
                Debug.Log($"Preprocessing result: {result.GetShapeAsString()} for {result.name}");
                EventBus<DataPreprocessedEvent>.Raise(
                new DataPreprocessedEvent(
                   result
               ));
            }
        }

        // Recursive method to process each effect in sequence
        private Matrix ProcessEffectRecursively(int effectIndex, Matrix data)
        {
            // Base case: if all effects have been processed, return
            if (effectIndex >= this.ppEffects.Count)
            {
                return data;
            }

            // Get the current effect to process
            var effect = this.ppEffects[effectIndex];

            (Matrix processedData, bool proceed) = effect.ProcessData(data);
            if (!proceed) return processedData;
            
            // Process the next effect with the processed data
            return ProcessEffectRecursively(effectIndex + 1, processedData);
        }

        // Callback method for the event
        private void _onDataReceived(DataReceivedEvent dataEvent)
        {
            // Pass the received data to the pipeline for processing
            ProcessData(dataEvent.Data);
        }

        public static explicit operator PreprocessingPipeline(Object v)
        {
            throw new NotImplementedException();
        }
    }
}