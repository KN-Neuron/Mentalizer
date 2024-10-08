using Local.BNMManager;
using Local.BNMManager.Classifier;
using UnityEngine;


namespace SO.Classifier
{
    [CreateAssetMenu(fileName = "ClassifierConfig", menuName = "ScriptableObjects/Configs/ClassifierConfig", order = 1)]
    public class ClassifierConfig : ScriptableObject, IConfig
    {
        public ClassifiersDict classifiers = new();
        // public List<bool> dataColumnStates; // I assume each preprocessing pipeline gives only useful columns

    }
}