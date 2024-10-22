using System.Collections.Generic;
using Global.Utils;
using UnityEngine;

namespace Local.BNMManager.Preprocessing.PPEffects
{
    [System.Serializable]
    public class PPEffect 
    {
        public List<DataColumn> outputData;
        public List<bool> inputDataColumnStates;
        [SerializeField] private string preprocessingMethodName;
        [SerializeField] private Kwargs kwargs;
    }
}
