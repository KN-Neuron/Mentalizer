using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SO.BNMManager;
using UnityEditor;
using static UnityEngine.GraphicsBuffer;
using System;
using SO.Device;
using Global.Utils;

namespace Editor.BNMManager
{


    [CustomEditor(typeof(BNMConfig))]
    public class BNMConfigEditor : UnityEditor.Editor
    {
        private SerializedProperty _deviceConfig;
        private SerializedProperty _preprocessingConfig;
        private SerializedProperty _classifierConfig;
        private SerializedProperty _gameIntegrationConfig;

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
            EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
            EditorGUILayout.PropertyField(_deviceConfig);

            if (_deviceConfig.objectReferenceValue != null)
            {
                EditorGUILayout.Space();
         
                EditorGUILayout.LabelField("Device Selected", EditorStyles.boldLabel);
                DisplayDeviceSelected(_deviceConfig);
                EditorGUILayout.EndVertical();


                EditorGUILayout.Space();

                EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                EditorGUILayout.LabelField("Preprocessing Configuration", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(_preprocessingConfig);
                if (_preprocessingConfig.objectReferenceValue != null)
                {
                    DisplayPreprocessingConfig(_preprocessingConfig, _deviceConfig);
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                EditorGUILayout.LabelField("Classifier Configuration", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(_classifierConfig);
                if (_classifierConfig.objectReferenceValue != null)
                {
                    DisplayClassifierConfig(_classifierConfig);
                }
                EditorGUILayout.EndVertical();

                EditorGUILayout.Space();
                EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                EditorGUILayout.LabelField("Game Integration Configuration", EditorStyles.boldLabel);
                EditorGUILayout.PropertyField(_gameIntegrationConfig);
                if (_gameIntegrationConfig.objectReferenceValue != null)
                {
                    DisplayGameIntegrationConfig(_gameIntegrationConfig);
                }
                EditorGUILayout.EndVertical();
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
            SerializedObject configObject = new SerializedObject(preprocessingConfig.objectReferenceValue);
            SerializedProperty pipelines = configObject.FindProperty("preprocessingPipelines");

            SerializedObject deviceConfigObject = new SerializedObject(deviceConfig.objectReferenceValue);
            SerializedProperty selectedDevice = deviceConfigObject.FindProperty("selectedDevice");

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
                    SO.Device.Device selectedDeviceInstance = deviceConfigInstance.selectedDevice;

                    if (dataColumnStates.arraySize == 0)
                    {
                        dataColumnStates.arraySize = selectedDeviceInstance.properties.Count;
                    }

                    EditorGUILayout.LabelField("Device Data Columns", EditorStyles.boldLabel);
                    for (int j = 0; j < selectedDeviceInstance.properties.Count; j++)
                    {
                        SerializedProperty stateProperty = dataColumnStates.GetArrayElementAtIndex(j);
                        stateProperty.boolValue = EditorGUILayout.Toggle(selectedDeviceInstance.properties[j].dataColumnName, stateProperty.boolValue);
                    }
                }

           

                for (int j = 0; j < ppEffects.arraySize; j++)
                {
                    EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                    SerializedProperty effect = ppEffects.GetArrayElementAtIndex(j);
                    SerializedProperty effectInputDataColumnStates = effect.FindPropertyRelative("inputDataColumnStates");

                    EditorGUILayout.PropertyField(effect, new GUIContent("Effect " + (j + 1)));

                    if (deviceConfigInstance != null && deviceConfigInstance.selectedDevice != null)
                    {
                        SO.Device.Device selectedDeviceInstance = deviceConfigInstance.selectedDevice;

                        if (effectInputDataColumnStates.arraySize == 0)
                        {
                            effectInputDataColumnStates.arraySize = selectedDeviceInstance.properties.Count;
                        }

                    }
                    EditorGUILayout.EndVertical();
                }
            

                EditorGUILayout.EndVertical();
            }



            configObject.ApplyModifiedProperties();
        }

        private void DisplayClassifierConfig(SerializedProperty classifierConfig)
        {
     /*       SerializedObject configObject = new SerializedObject(classifierConfig.objectReferenceValue);
            SerializedProperty classifiers = configObject.FindProperty("classifiers");

            EditorGUILayout.PropertyField(classifiers, true);

            configObject.ApplyModifiedProperties();*/
        }

        private void DisplayGameIntegrationConfig(SerializedProperty gameIntegrationConfig)
        {
/*            SerializedObject configObject = new SerializedObject(gameIntegrationConfig.objectReferenceValue);
            SerializedProperty eventsList = configObject.FindProperty("eventsList");

            EditorGUILayout.PropertyField(eventsList, true);

            configObject.ApplyModifiedProperties();*/
        }
    }

}

