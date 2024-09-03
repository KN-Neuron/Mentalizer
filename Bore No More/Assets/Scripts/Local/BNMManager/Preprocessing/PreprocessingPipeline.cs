using SO.Device;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Preprocessing
{
    [System.Serializable]
    public class PreprocessingPipeline
    {
        public List<bool> dataColumnStates;
        public List<PPEffect> ppEffects;


        public PreprocessingPipeline()
        {
            ppEffects = new List<PPEffect>();
            dataColumnStates = new List<bool>(); 
        }

        public static explicit operator PreprocessingPipeline(UnityEngine.Object v)
        {
            throw new NotImplementedException();
        }
    }
}
