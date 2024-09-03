using System.Collections.Generic;
using UnityEngine;
using Python.Runtime;

namespace Local.BNMManager.Preprocessing
{
    [System.Serializable]
    public enum PreprocessingType
    {
        Filter,
        NotchFilter
    }

    [System.Serializable]
    public class PPEffect
    {
        public PreprocessingType preprocessingType;
        public List<DataColumn> outputData;
        public List<bool> inputDataColumnStates;
        public PreprocessingDelegate preprocessingMethod;

        public PPEffect()
        {
            inputDataColumnStates = new List<bool>();
        }

        public delegate dynamic PreprocessingDelegate(dynamic data, dynamic options);
    }
}
