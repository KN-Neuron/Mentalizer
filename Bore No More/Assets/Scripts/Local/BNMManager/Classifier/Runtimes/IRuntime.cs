using System;
using Local.BNMManager.DataBus;

namespace Local.BNMManager.Classifier.Runtimes
{
    public interface IRuntime
    {
        public Matrix Predict(Matrix data);
    }
}