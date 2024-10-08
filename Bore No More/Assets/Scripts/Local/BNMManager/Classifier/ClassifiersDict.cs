using System;
using System.Collections.Generic;
using UnityEngine;

namespace Local.BNMManager.Classifier
{
    [Serializable]
    public class ClassifiersDict : Dictionary<string, ClassifierRecord>, ISerializationCallbackReceiver
    {
        [SerializeField] private List<ClassifierRecord> values = new();
        private readonly string NEW_CLASSIFIER_NAME = "New Classifier";
        
        public void OnBeforeSerialize()
        {
            values.Clear();
            foreach (KeyValuePair<string, ClassifierRecord> pair in this)
            {
                values.Add(pair.Value);
            }
        }

        // load dictionary from lists
        public void OnAfterDeserialize()
        {
            this.Clear();
            foreach (var classifier in values)
            {
                // by default, new elements get the name of the previous element (or "" if it's the first element) 
                if (this.ContainsKey(classifier.name) || classifier.name == "")
                {
                    classifier.name = NEW_CLASSIFIER_NAME;
                }

                int failerCounter = 0;
                while (this.ContainsKey(classifier.name))
                {
                    classifier.name = $"{NEW_CLASSIFIER_NAME} ({++failerCounter})";
                }
                this.Add(classifier.name, classifier);
            }
        }
    }
}