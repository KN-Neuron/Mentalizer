using System;
using System.Collections.Generic;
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
            busEvent.Data.name = "bnm"; // TODO: Each Preprocessing pipeline should set the name of the data
            Debug.Log($"Processing data in Classifier...");
            var dataRecipient = _config.classifiers[busEvent.Data.name];
            if (dataRecipient == null)
            {
                Debug.LogError($"Non-existing classifier: {busEvent.Data.name}");
                return;
            }

            var prediction = dataRecipient.runtime.Predict(busEvent.Data); 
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

            foreach (KeyValuePair<string, ClassifierRecord> item in _config.classifiers)
            {
                item.Value.Load((IRuntime)Activator.CreateInstance(runtimeType));    
                Debug.Log(item.Value.runtime.ToString());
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