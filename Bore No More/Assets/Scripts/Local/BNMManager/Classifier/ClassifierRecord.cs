using System;
using Local.BNMManager.Classifier.Runtimes;
using Unity.Barracuda;

namespace Local.BNMManager.Classifier

{
    [Serializable]
    public record ClassifierRecord
    {
        public string name;
        public IRuntime runtime;
        public NNModel model;
        public string[] outputNames;

        public void Load(IRuntime runtime)
        {
            this.runtime = runtime;
            runtime.Load(model);
            
        }
    }
}