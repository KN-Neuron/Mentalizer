using System;
using Local.BNMManager.DataBus;
using Unity.Barracuda;

namespace Local.BNMManager.Classifier.Runtimes
{
    public class TFRuntime: IRuntime
    {
        public Matrix Predict(Matrix data)
        {
            throw new System.NotImplementedException();
        }

        public void Load(NNModel model, string targetName)
        {
            throw new NotImplementedException();
        }
    }
}