using Local.BNMManager;
using Local.BNMManager.Preprocessing;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Barracuda;

namespace Local.BNMManager.Classifier
{
    [System.Serializable]
    public class ClassifierPipeline
    {
        public List<bool> dataColumnStates;
        public NNModel model;
        public List<string> outputNames; 
    }
}


