using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Local.BNMManager.Preprocessing;
using Local.BNMManager;

namespace SO.Preprocessing
{
    [System.Serializable]
    [CreateAssetMenu(fileName = "PreprocessingConfig", menuName = "ScriptableObjects/Configs/PreprocessingConfig", order = 1)]
    public class PreprocessingConfig : ScriptableObject, IConfig
    {
        public List<PreprocessingPipeline> preprocessingPipelines = new List<PreprocessingPipeline>();
    }
}



