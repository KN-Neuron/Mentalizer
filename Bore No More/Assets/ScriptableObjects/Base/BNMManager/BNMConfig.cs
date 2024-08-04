using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SO.Device;
using SO.Classifier;
using SO.GameIntegration;
using SO.Preprocessing;
using Local.BNMManager;

namespace SO.BNMManager
{
    [CreateAssetMenu(fileName = "BNMConfig", menuName = "ScriptableObjects/Configs/BNMConfig", order = 1)]
    public class BNMConfig : ScriptableObject
    {
        //DeviceIM config
        public DeviceConfig deviceConfig;
        //PreprocessingM config
        public PreprocessingConfig preprocessingConfig;
        //ClassifierM config
        public ClassifierConfig classifierConfig;
        //GameIM config
        public GameIntegrationConfig gameIntegrationConfig;

    }

}


