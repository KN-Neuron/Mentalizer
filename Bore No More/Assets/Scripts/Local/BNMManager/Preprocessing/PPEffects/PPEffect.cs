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
        [SerializeField] private string effectName;
        public Kwargs kwargs;
        
        public string EffectName => effectName;

        // TODO: Check if its possible to make this method abstract
        public void ProcessData(List<float[]> data)
        {
            throw new System.NotImplementedException();
        }
        
        public void AssignBaseFieldsFrom(PPEffect parent)
        // Deserialized effect doesn't contain parent fields, so we need to assign them for ScriptableObject 
        {
            outputData = parent.outputData;
            inputDataColumnStates = parent.inputDataColumnStates;
            effectName = parent.effectName;
            kwargs = parent.kwargs;
        }
        
    }
}
