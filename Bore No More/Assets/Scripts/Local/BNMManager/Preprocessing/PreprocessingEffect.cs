using System.Collections.Generic;
using UnityEngine;
using Python.Runtime;

namespace Local.BNMManager.Preprocessing
{
    [System.Serializable]
    public class PPEffect
    {
        public string name;
        public List<DataColumn> outputData;
        public List<bool> inputDataColumnStates;
        public PreprocessingDelegate preprocessingMethod;

        public PPEffect()
        {
            inputDataColumnStates = new List<bool>();
        }

        public delegate dynamic PreprocessingDelegate(dynamic data, int sfreq);
    }
}
