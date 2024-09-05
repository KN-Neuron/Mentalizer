using Local.BNMManager;
using Local.BNMManager.Classifier;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace SO.Classifier
{
    [CreateAssetMenu(fileName = "ClassifierConfig", menuName = "ScriptableObjects/Configs/ClassifierConfig", order = 1)]
    public class ClassifierConfig : ScriptableObject, IConfig
    {
        public List<ClassifierPipeline> classifierPipelines = new List<ClassifierPipeline>();
    }
}