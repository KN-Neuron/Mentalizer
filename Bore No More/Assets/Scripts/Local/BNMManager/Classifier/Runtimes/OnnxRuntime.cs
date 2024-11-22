using System;
using System.Collections.Generic;
using Local.BNMManager.DataBus;
using Unity.Barracuda;
using UnityEngine;

namespace Local.BNMManager.Classifier.Runtimes
{
    public class OnnxRuntime : IRuntime
    {
        private Model _model;
        private IWorker _worker;
        private string _targetName;

        public void Load(NNModel model, string targetName)
        {
            Debug.Log("Loading ONNX model...");
            _targetName = targetName;
            _model = ModelLoader.Load(model);
            _worker = WorkerFactory.CreateWorker(WorkerFactory.Type.ComputePrecompiled, _model);
        }
        ~OnnxRuntime()
        {
            _worker.Dispose();
        }

        public Matrix Predict(Matrix data)
        {
            Debug.Log("Predicting with ONNX runtime...");
            Debug.Log($"data shape: {data.data[0].Length} x {data.data.Count}");

            // batch size x input size x sequence length TODO: replace 20 with data.data[0].Length
            Tensor input = new Tensor(new TensorShape(data.data.Count, 20), data.data.ToArray());
            _worker.Execute(input);
            Tensor output = _worker.PeekOutput(_targetName);
            input.Dispose();

            data.data = new List<float[]> { output.ToReadOnlyArray() };
            Debug.Log("Classifier output: " + string.Join(", ", data.data[0]));
            return data;
        }
    }
}