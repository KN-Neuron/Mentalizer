using System;
using Local.BNMManager.Classifier.Runtimes;
using UnityEngine;
using Local.BNMManager.DataBus;
using SO.Classifier;

namespace Local.BNMManager.Classifier
{
    public class ClassifierManager : MonoBehaviour, ISubManager
    {
        private EventBinding<DataPreprocessedEvent> _dataPreprocessedBinding;
        private ClassifierConfig _config;

        private void _receiveData(DataPreprocessedEvent busEvent)
        {
            Debug.Log($"Processing data in Classifier...");
            ClassifierRecord dataRecipient;
            try
            {
                dataRecipient = _config.classifiers[busEvent.Data.name];
            }
            catch (Exception e)
            {
                Debug.LogError($"Non-existing classifier: {busEvent.Data.name}. Make sure you set correct name in the PreprocessingPipeline.");
                return;
            }

            var prediction = dataRecipient.runtime.Predict(busEvent.Data); 
            if (prediction == null) return;
            _sendData(new DataClassifiedEvent(prediction));
        }

        private void _sendData(DataClassifiedEvent busEvent)
        {
            EventBus<DataClassifiedEvent>.Raise(busEvent);
        }

        public void Load(IConfig config)
        {
            _config = config as ClassifierConfig;
            
            var runtimeType = Type.GetType(_config!.runtimeName);
            if (runtimeType == null)
            {
                Debug.LogError($"Non-existing runtime: {_config.runtimeName}");
                return;
            }

            foreach (var (_, classifierRecord) in _config.classifiers)
            {
                classifierRecord.Load((IRuntime)Activator.CreateInstance(runtimeType));    
                Debug.Log(classifierRecord.runtime.ToString());
            }

        }

        public void Init()
        {
            _dataPreprocessedBinding = new EventBinding<DataPreprocessedEvent>(_receiveData);
            EventBus<DataPreprocessedEvent>.Register(_dataPreprocessedBinding);
        }

        public void Bind()
        {
        }
    }
}