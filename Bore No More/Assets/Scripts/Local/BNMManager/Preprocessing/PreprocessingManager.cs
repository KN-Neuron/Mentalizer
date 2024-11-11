using SO.Preprocessing;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Preprocessing
{
    public class PreprocessingManager : MonoBehaviour, ISubManager
    {
        PreprocessingConfig _config;
        // TODO: pipelinesThreads
        
        public void Load(IConfig config)
        {
            _config = config as PreprocessingConfig;
            foreach (var pipeline in _config!.preprocessingPipelines)
            {
                pipeline.CreateEffects(); 
                // TODO: run in separate thread        
            } 
        }

        public void Init()
        {
        }

        public void Bind()
        {
        }
    }
}