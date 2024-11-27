using System;
using Local.BNMManager.DataBus;
using Unity.Barracuda;

namespace Local.BNMManager.Classifier.Runtimes
{
    public interface IRuntime
    {
        public Matrix Predict(Matrix data);
        public void Load(NNModel model, string targetName);
    }
}