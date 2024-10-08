using System;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Classifier.Runtimes
{
    [Serializable]
    public class TFRuntime: IRuntime
    {
        public Matrix Predict(Matrix data)
        {
            throw new System.NotImplementedException();
        }
    }
}