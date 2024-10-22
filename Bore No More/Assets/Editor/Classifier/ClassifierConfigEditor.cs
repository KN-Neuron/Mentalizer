using System;
using System.Linq;
using Local.BNMManager.Classifier.Runtimes;
using SO.Classifier;
using UnityEngine;
using UnityEditor;

namespace Editor.Classifier
{
    [CustomEditor(typeof(ClassifierConfig))]
    public class ClassifierConfigEditor : UnityEditor.Editor
    {
        private string[] _runtimeOptions;
        private int _selectedOption = 0;
        private Type[] _availableRuntimes;
        private SerializedProperty _classifiers;
        private SerializedProperty _runtimeName;

        private void OnEnable()
        {
            _availableRuntimes = AvailableRuntimes.Runtimes;
            _runtimeOptions = _availableRuntimes.Select(runtimeType => runtimeType.FullName).ToArray();
            _classifiers = serializedObject.FindProperty("classifiers");
            _runtimeName = serializedObject.FindProperty("runtimeName");
        }


        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DisplayFields();

            serializedObject.ApplyModifiedProperties();
        }

        private void DisplayFields()
        {
            _selectedOption = EditorGUILayout.Popup("Runtime", _selectedOption, _runtimeOptions);
            _runtimeName.stringValue = _runtimeOptions[_selectedOption];
            
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_classifiers.FindPropertyRelative("values"), new GUIContent("Classifiers"));
        }
    }
}