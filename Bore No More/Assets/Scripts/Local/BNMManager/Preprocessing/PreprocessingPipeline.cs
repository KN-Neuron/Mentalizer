using System;
using System.Collections.Generic;
using System.Linq;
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
            Debug.Log("ppEffects count" + ppEffects.Count);
            ppEffects.CopyTo(effects);
          //  ppEffects.Clear();
            Debug.Log("ppEffects count" + ppEffects.Count);
            foreach (var effect in effects)
            {
                Debug.Log("Creating effect: " + effect.EffectName);
                ppEffects.Add(_instantiateEffect(effect));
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
               // Check fieldName type and convert its value accordingly 
               field.SetValue(effect, value);
            }
            return null;
        }

        // Method to process received data
        public Matrix ProcessData(Matrix data)
        {
            Debug.Log("Starting recursive data processing in PreprocessingPipeline...");
            foreach (var row in data.data)
            {
                Debug.Log("Row: " + string.Join(", ", row));
            }
            // Start the recursive processing from the first effect
            if (ppEffects.Count > 0)
            {
                Matrix result = ProcessEffectRecursively(0, data);
                Debug.Log("result: " + result.data);
                EventBus<DataPreprocessedEvent>.Raise(
                new DataPreprocessedEvent(
                   result
               ));
            }
            return null;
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

            // Process the data with the current effect
            Matrix processedData = effect.ProcessData(data);

            // Process the next effect with the processed data
            return ProcessEffectRecursively(effectIndex + 1, processedData);
        }

        // Callback method for the event
        private void OnDataReceived(DataReceivedEvent dataEvent)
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