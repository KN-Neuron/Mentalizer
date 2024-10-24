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
                    // TODO: DisplayClassifierConfig(_classifierConfig, _preprocessingConfig);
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
            if (classifierConfig.objectReferenceValue == null  || preprocessingConfig.objectReferenceValue == null)
                return;


            PreprocessingConfig preprocessingConfigInstance = (PreprocessingConfig)preprocessingConfig.objectReferenceValue;

            SerializedObject configObject = new SerializedObject(classifierConfig.objectReferenceValue);
            SerializedProperty classifierPipelines = configObject.FindProperty("classifierPipelines");

            for (int i = 0; i < classifierPipelines.arraySize; i++)
            {
                EditorGUILayout.BeginVertical(EditorStyles.helpBox, GUILayout.ExpandWidth(true));
                SerializedProperty pipeline = classifierPipelines.GetArrayElementAtIndex(i);
                SerializedProperty dataColumnStates = pipeline.FindPropertyRelative("dataColumnStates");
                SerializedProperty model = pipeline.FindPropertyRelative("model");
                SerializedProperty outputNames = pipeline.FindPropertyRelative("outputNames");

                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Classifier Pipeline " + (i + 1), EditorStyles.boldLabel);

                if(preprocessingConfigInstance !=null)
                {
                    var preprocessingPipelines = preprocessingConfigInstance.preprocessingPipelines;
                    var lastPipeline = preprocessingPipelines[preprocessingPipelines.Count - 1];
                    var lastPPEffect = lastPipeline.ppEffects[lastPipeline.ppEffects.Count - 1];


                    EnsureDataColumnStatesInitialized(dataColumnStates, lastPPEffect.outputData.Count);

                    _lastPPEffectOutputFoldout = EditorGUILayout.Foldout(_lastPPEffectOutputFoldout, "Preprocessing output", _lastPPEffectOutputFoldout);

                    if(_lastPPEffectOutputFoldout)
                    {
                        DisplayInputColumns(dataColumnStates, lastPPEffect);
                    }
                }

                for (int j = 0; j < dataColumnStates.arraySize; j++)
                {
                    SerializedProperty input = dataColumnStates.GetArrayElementAtIndex(j);
                    SerializedProperty selectedPipeline = input.FindPropertyRelative("selectedPipeline");

                    /*  EditorGUILayout.PropertyField(selectedPipeline, new GUIContent("Preprocessing Pipeline " + (j + 1)));*/

                    /* if (selectedPipeline.objectReferenceValue != null)
                     {
                         PreprocessingPipeline pipelineInstance = (PreprocessingPipeline)selectedPipeline.objectReferenceValue;

                         if (pipelineInstance != null && pipelineInstance.ppEffects != null && pipelineInstance.ppEffects.Count > 0)
                         {
                             // Get the last preprocessing effect's output
                             var lastEffect = pipelineInstance.ppEffects[pipelineInstance.ppEffects.Count - 1];
                             var outputData = lastEffect.outputData;


                         }
                     }
                    */
                }
                EditorGUILayout.PropertyField(model);

/*                NNModel modelInstance = model.objectReferenceValue as NNModel;

                var loadedModel = ModelLoader.Load(modelInstance);*/


                int outputCount=0;
/*
                if (loadedModel != null)
                {
                    outputCount = loadedModel.outputs.Count;
                }
                else
                {
                    outputCount = 0;
                }*/

                outputNames.arraySize = outputCount;
                for (int k = 0; k < outputNames.arraySize; k++)
                {
                    SerializedProperty outputName = outputNames.GetArrayElementAtIndex(k);
                    outputName.stringValue = EditorGUILayout.TextField("Output " + (k + 1) + " Name", outputName.stringValue);
                }
               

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