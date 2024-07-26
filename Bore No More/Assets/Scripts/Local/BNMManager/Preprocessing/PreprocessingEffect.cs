using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Preprocessing
{
    [System.Serializable]
    public class PPEffect
    {
        public string name;
        public DataColumn outputData;
        public List<bool> inputDataColumnStates;

        public PPEffect()
        {
            inputDataColumnStates = new List<bool>();
        }
    }
}

