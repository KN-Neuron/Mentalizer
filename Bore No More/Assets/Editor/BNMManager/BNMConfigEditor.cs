using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using SO.BNMManager;
using SO.Device;
using Local.BNMManager.Preprocessing;
using SO.Preprocessing;
using Local.BNMManager;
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
                    DisplayClassifierConfig(_classifierConfig, _deviceConfig, _preprocessingConfig);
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
                    DisplayInputColumns(dataColumnStates, deviceConfigInstance.selectedDevice);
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
            if (selectedDevice == null) return;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField("Device Data Columns", EditorStyles.boldLabel);
            for (int j = 0; j < selectedDevice.columns.Count; j++)
            {
                SerializedProperty stateProperty = dataColumnStates.GetArrayElementAtIndex(j);
                stateProperty.boolValue = EditorGUILayout.Toggle(selectedDevice.columns[j].dataColumnName, stateProperty.boolValue);
            }
            EditorGUILayout.EndVertical();
        }

        private void DisplayInputColumns(List<DataColumn> dataColumns,SO.Device.Device selectedDevice )
        {
            if (selectedDevice == null) return;

            EditorGUILayout.BeginVertical(GUI.skin.box);
            EditorGUILayout.LabelField("Device Data Columns", EditorStyles.boldLabel);
            for (int j = 0; j < selectedDevice.columns.Count; j++)
            {
                DataColumn column = selectedDevice.columns[j];
                bool isEnabled = true;
                isEnabled = EditorGUILayout.Toggle(column.dataColumnName, isEnabled);
            }
            EditorGUILayout.EndVertical();
        }

        private void DisplayClassifierConfig(SerializedProperty classifierConfig, SerializedProperty deviceConfig, SerializedProperty preprocessingConfig)
        {
            if (classifierConfig.objectReferenceValue == null || deviceConfig.objectReferenceValue == null || preprocessingConfig.objectReferenceValue == null)
                return;

            DeviceConfig deviceConfigInstance = (DeviceConfig)deviceConfig.objectReferenceValue;
            PreprocessingConfig preprocessingInstance = (PreprocessingConfig)preprocessingConfig.objectReferenceValue;

            SerializedObject configObject = new SerializedObject(classifierConfig.objectReferenceValue);
            SerializedProperty classifierPipelines = configObject.FindProperty("classifierPipelines");

            for (int i = 0; i < classifierPipelines.arraySize; i++)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                SerializedProperty pipeline = classifierPipelines.GetArrayElementAtIndex(i);


                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Classifier Pipeline " + (i + 1), EditorStyles.boldLabel);

                if (deviceConfigInstance != null && deviceConfigInstance.selectedDevice != null)
                {
/*                    var preprocessingPipeline = preprocessingInstance.preprocessingPipelines[0];
                    var lastPreprocessingEffect = preprocessingPipeline.ppEffects[preprocessingPipeline.ppEffects.Count - 1].outputData;
*/
                    DisplayInputColumns(new List<DataColumn>(), deviceConfigInstance.selectedDevice);
                }


                SerializedProperty model = pipeline.FindPropertyRelative("model");

                if (model != null)
                    EditorGUILayout.PropertyField(model);
                else
                    EditorGUILayout.ObjectField("Model", null, typeof(NNModel), false);



                EditorGUILayout.EndVertical();
            }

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
