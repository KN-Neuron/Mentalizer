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
        private int _selectedOption;
        private Type[] _availableRuntimes;
        private SerializedProperty _classifiers;
        private SerializedProperty _runtimeName;

        private void OnEnable()
        {
            _runtimeName = serializedObject.FindProperty("runtimeName");
            _classifiers = serializedObject.FindProperty("classifiers");
            
            _availableRuntimes = AvailableRuntimes.Runtimes;
            _runtimeOptions = _availableRuntimes.Select(runtimeType => runtimeType.FullName).ToArray();
            _selectedOption = Array.IndexOf(_runtimeOptions, _runtimeName.stringValue);
            _selectedOption = _selectedOption < 0 ? 0 : _selectedOption;
        }


        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            DisplayFields();

            serializedObject.ApplyModifiedProperties();
        }

        private void DisplayFields()
        { 
            GUIContent labelWithTooltip = new GUIContent("Steamer", "To display custom runtime, add its type to Type[] Runtimes inside AvailableRuntimes.cs");
            _selectedOption = EditorGUILayout.Popup(labelWithTooltip, _selectedOption, _runtimeOptions);
            _runtimeName.stringValue = _runtimeOptions[_selectedOption];
            
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(_classifiers.FindPropertyRelative("values"), new GUIContent("Classifiers"));
        }
    }
}