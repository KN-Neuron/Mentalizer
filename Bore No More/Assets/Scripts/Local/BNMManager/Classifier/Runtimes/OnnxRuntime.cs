using System;
using System.Collections.Generic;
using Local.BNMManager.DataBus;
using Unity.Barracuda;
using UnityEngine;

namespace Local.BNMManager.Classifier.Runtimes
{
    [Serializable]
    public class OnnxRuntime : IRuntime
    {
        private Model _model;
        private IWorker _worker;

        public void Load(NNModel model)
        {
            Debug.Log("Loading ONNX model...");
            _model = ModelLoader.Load(model);
            _worker = WorkerFactory.CreateWorker(WorkerFactory.Type.ComputePrecompiled, _model);
        }
        ~OnnxRuntime()
        {
            _worker.Dispose();
        }

        public Matrix Predict(Matrix data)
        {
/*            Debug.Log("Predicting with ONNX runtime...");
            Debug.Log($"data shape: {data.data[0].Length} x {data.data.Count}");*/

            // batch size x input size x sequence length TODO: replace 40 with data.data[0].Length
            Tensor input = new Tensor(new TensorShape(1, 40, data.data.Count), data.data.ToArray());
            _worker.Execute(input);
            Tensor output = _worker.PeekOutput();
            input.Dispose();

            // what is output consists of multiple batches? then we need to iterate over them???
            data.data = new List<float[]>() { output.ToReadOnlyArray() };
/*            Debug.Log("Classifier output: " + string.Join(", ", data.data[0]));*/
            return data;
        }
    }
}