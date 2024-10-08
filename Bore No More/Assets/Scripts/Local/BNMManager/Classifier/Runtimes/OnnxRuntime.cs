using System;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Classifier.Runtimes
{
    [Serializable]
    public class OnnxRuntime: IRuntime
    {
        public Matrix Predict(Matrix data)
        {
            throw new System.NotImplementedException();
        }
    }
}