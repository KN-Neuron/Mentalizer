using System;
using System.Collections.Generic;
using Local.BNMManager.DataBus;
using Unity.Barracuda;
using UnityEngine;
using UnityEngine.Assertions;

namespace Local.BNMManager.Classifier.Runtimes
{
    public class OnnxRuntime : IRuntime
    {
        private Model _model;
        private IWorker _worker;
        private string _targetName;
        private string _classifierName;
        
        public void Load(NNModel model, string targetName)
        {
            Debug.Log("Loading ONNX model...");
            _targetName = targetName;
            _model = ModelLoader.Load(model);
            _worker = WorkerFactory.CreateWorker(WorkerFactory.Type.ComputePrecompiled, _model);
            _classifierName = model.name;
        }
        ~OnnxRuntime()
        {
            _worker.Dispose();
        }

        public Matrix Predict(Matrix data)
        {
            Debug.Log("Predicting with ONNX runtime...");
            Debug.Log($"data shape: {data.GetShapeAsString()}");

            Tensor input = new Tensor(new TensorShape(data.data.Count, data.data[0].Length), data.data.ToArray());
            try
            {
                _worker.Execute(input);
            }
            catch (AssertionException e)
            {
                Debug.LogError($"Error while inferencing {_classifierName}. Make sure the shapes of input data and the model match. \nError: {e}");
                return null;
            }
            Tensor output = _worker.PeekOutput(_targetName);
            input.Dispose();

            data.data = new List<float[]> { output.ToReadOnlyArray() };
            Debug.Log("Classifier output: " + string.Join(", ", data.data[0]));
            return data;
        }
    }
}