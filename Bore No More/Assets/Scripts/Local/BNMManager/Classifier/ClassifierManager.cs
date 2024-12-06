using System;
using Local.BNMManager.Classifier.Runtimes;
using UnityEngine;
using Local.BNMManager.DataBus;
using SO.Classifier;
using System.Threading.Tasks;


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

        public async Task Load(IConfig config)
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