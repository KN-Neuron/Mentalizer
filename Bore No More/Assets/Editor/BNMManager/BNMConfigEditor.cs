using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using SO.BNMManager;
using SO.Device;
using Local.BNMManager.Preprocessing;
using SO.Preprocessing;
using Local.BNMManager;
using Local.BNMManager.Preprocessing.PPEffects;
using Unity.Barracuda;

namespace Editor.BNMManager
{
    [CustomEditor(typeof(BNMConfig))]
    public class BNMConfigEditor : UnityEditor.Editor
    {
        private SerializedProperty _deviceConfig;
        private SerializedProperty _preprocessingConfig;
        private SerializedProperty _classifierConfig;
        private SerializedProperty _gameIntegrationConfig;

        // State variables for foldout sections
        private bool _deviceConfigFoldout = false;
        private bool _preprocessingConfigFoldout = false;
        private bool _classifierConfigFoldout = false;
        private bool _gameIntegrationConfigFoldout = false;
        private bool _deviceDataColumnsFoldout = false;
        private bool _lastPPEffectOutputFoldout = false;

        private void OnEnable()
        {
            _deviceConfig = serializedObject.FindProperty("deviceConfig");
            _preprocessingConfig = serializedObject.FindProperty("preprocessingConfig");
            _classifierConfig = serializedObject.FindProperty("classifierConfig");
            _gameIntegrationConfig = serializedObject.FindProperty("gameIntegrationConfig");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            _deviceConfigFoldout = EditorGUILayout.Foldout(_deviceConfigFoldout, "Device Configuration", _deviceConfigFoldout);
            if (_deviceConfigFoldout)
            {
                EditorGUILayout.PropertyField(_deviceConfig);
                if (_deviceConfig.objectReferenceValue != null)
                {
                    EditorGUILayout.Space();
                    DisplayDeviceSelected(_deviceConfig);
                }
            }

            EditorGUILayout.Space();

            _preprocessingConfigFoldout = EditorGUILayout.Foldout(_preprocessingConfigFoldout, "Preprocessing Configuration", _preprocessingConfigFoldout);
            if (_preprocessingConfigFoldout)
            {
                EditorGUILayout.PropertyField(_preprocessingConfig);
                if (_preprocessingConfig.objectReferenceValue != null)
                {
                    DisplayPreprocessingConfig(_preprocessingConfig, _deviceConfig);
                }
            }

            EditorGUILayout.Space();

            _classifierConfigFoldout = EditorGUILayout.Foldout(_classifierConfigFoldout, "Classifier Configuration", _classifierConfigFoldout);
            if (_classifierConfigFoldout)
            {
                EditorGUILayout.PropertyField(_classifierConfig);
                if (_classifierConfig.objectReferenceValue != null)
                {
                    DisplayClassifierConfig(_classifierConfig, _preprocessingConfig);
                }
            }

            EditorGUILayout.Space();

            _gameIntegrationConfigFoldout = EditorGUILayout.Foldout(_gameIntegrationConfigFoldout, "Game Integration Configuration", _gameIntegrationConfigFoldout);
            if (_gameIntegrationConfigFoldout)
            {
                EditorGUILayout.PropertyField(_gameIntegrationConfig);
                if (_gameIntegrationConfig.objectReferenceValue != null)
                {
                    DisplayGameIntegrationConfig(_gameIntegrationConfig);
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DisplayDeviceSelected(SerializedProperty deviceConfig)
        {
            SerializedObject deviceConfigObject = new SerializedObject(deviceConfig.objectReferenceValue);
            SerializedProperty selectedDevice = deviceConfigObject.FindProperty("selectedDevice");

            EditorGUILayout.PropertyField(selectedDevice);

            if (selectedDevice.objectReferenceValue != null)
            {
                SerializedObject selectedDeviceObject = new SerializedObject(selectedDevice.objectReferenceValue);
                selectedDeviceObject.Update();
            }

            deviceConfigObject.ApplyModifiedProperties();
        }

        private void DisplayPreprocessingConfig(SerializedProperty preprocessingConfig, SerializedProperty deviceConfig)
        {
            if (deviceConfig.objectReferenceValue == null) return;

            SerializedObject configObject = new SerializedObject(preprocessingConfig.objectReferenceValue);
            SerializedProperty pipelines = configObject.FindProperty("preprocessingPipelines");

            DeviceConfig deviceConfigInstance = (DeviceConfig)deviceConfig.objectReferenceValue;

            for (int i = 0; i < pipelines.arraySize; i++)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                SerializedProperty pipeline = pipelines.GetArrayElementAtIndex(i);
                SerializedProperty ppEffects = pipeline.FindPropertyRelative("ppEffects");
                SerializedProperty dataColumnStates = pipeline.FindPropertyRelative("dataColumnStates");

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Preprocessing Pipeline " + (i + 1), EditorStyles.boldLabel);

                if (deviceConfigInstance != null && deviceConfigInstance.selectedDevice != null)
                {
                    EnsureDataColumnStatesInitialized(dataColumnStates, deviceConfigInstance.selectedDevice.columns.Count);

                    EditorGUILayout.PropertyField(pipeline.FindPropertyRelative("classifierName"));
                    _deviceDataColumnsFoldout = EditorGUILayout.Foldout(_deviceDataColumnsFoldout, "Device Data Columns", _deviceDataColumnsFoldout);
                    if (_deviceDataColumnsFoldout)
                    {
                        DisplayInputColumns(dataColumnStates, deviceConfigInstance.selectedDevice);
                    }
                }

                for (int j = 0; j < ppEffects.arraySize; j++)
                {
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                    SerializedProperty effect = ppEffects.GetArrayElementAtIndex(j);
                    EditorGUILayout.PropertyField(effect, new GUIContent("Effect " + (j + 1)));
                    EditorGUILayout.EndVertical();
                }

                EditorGUILayout.EndVertical();
            }

            configObject.ApplyModifiedProperties();
        }

        private void EnsureDataColumnStatesInitialized(SerializedProperty dataColumnStates, int columnCount)
        {
            if (dataColumnStates.arraySize != columnCount)
            {
                dataColumnStates.arraySize = columnCount;
                for (int i = 0; i < columnCount; i++)
                {
                    dataColumnStates.GetArrayElementAtIndex(i).boolValue = false;
                }
            }
        }

        private void DisplayInputColumns(SerializedProperty dataColumnStates, SO.Device.Device selectedDevice)
        {
            if (selectedDevice == null || dataColumnStates == null) return;

            for (int j = 0; j < selectedDevice.columns.Count; j++)
            {
                SerializedProperty stateProperty = dataColumnStates.GetArrayElementAtIndex(j);
                stateProperty.boolValue = EditorGUILayout.Toggle(selectedDevice.columns[j].dataColumnName, stateProperty.boolValue);
            }
        }

        private void DisplayInputColumns(SerializedProperty dataColumnStates, PPEffect ppEffect)
        {
            if (ppEffect == null || dataColumnStates == null) return;

            for(int j=0; j< ppEffect.outputData.Count; j++)
            {
                SerializedProperty stateProperty = dataColumnStates.GetArrayElementAtIndex(j);
                stateProperty.boolValue = EditorGUILayout.Toggle(ppEffect.outputData[j].dataColumnName, stateProperty.boolValue);
            }
        }

        private void DisplayClassifierConfig(SerializedProperty classifierConfig, SerializedProperty preprocessingConfig)
        { 
            SerializedObject configObject = new SerializedObject(classifierConfig.objectReferenceValue);
            SerializedProperty classifiers = configObject.FindProperty("classifiers");
            
            EditorGUILayout.PropertyField(classifiers, true); 
            EditorGUILayout.Space();
            configObject.ApplyModifiedProperties();
        }

        private void DisplayGameIntegrationConfig(SerializedProperty gameIntegrationConfig)
        {
            if (gameIntegrationConfig.objectReferenceValue == null) return;

            SerializedObject configObject = new SerializedObject(gameIntegrationConfig.objectReferenceValue);
            SerializedProperty eventsList = configObject.FindProperty("events");

            EditorGUILayout.PropertyField(eventsList, true);

            configObject.ApplyModifiedProperties();
        }
    }
}