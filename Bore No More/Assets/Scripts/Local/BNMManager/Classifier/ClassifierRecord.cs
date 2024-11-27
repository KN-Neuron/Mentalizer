using System;
using Local.BNMManager.Classifier.Runtimes;
using Unity.Barracuda;
using UnityEngine;

namespace Local.BNMManager.Classifier

{
    [Serializable]
    public record ClassifierRecord
    {
        public string name;
        public IRuntime runtime;
        public NNModel model;
        [Tooltip("The name of the output tensor in the model. You can find this in the model inspector.")]
        public string targetName;
        public string[] outputNames;

        public void Load(IRuntime runtime)
        {
            this.runtime = runtime;
            runtime.Load(model, targetName);
            
        }
    }
}