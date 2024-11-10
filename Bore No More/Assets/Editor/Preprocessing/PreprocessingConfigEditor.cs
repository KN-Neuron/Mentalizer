using System;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using SO.Preprocessing;
using System.Collections.Generic;
using System.Linq;
using Global.Utils;
using Local.BNMManager.Preprocessing;
using Local.BNMManager.Preprocessing.PPEffects;

namespace Editor.Preprocessing
{
    [CustomEditor(typeof(PreprocessingConfig))]
    public class PreprocessingConfigEditor : UnityEditor.Editor
    {
        private string[] _ppEffectOptions;
        private Type[] _availablePPEffects;
        private SerializedProperty _preprocessingPipelinesProp;
        private List<ReorderableList> _reorderableLists = new List<ReorderableList>();
        private bool _showPipelineDetails;
        private bool _removedPipeline;
        
        private void OnEnable()
        {
            _preprocessingPipelinesProp = serializedObject.FindProperty("preprocessingPipelines");
            _availablePPEffects = AvailablePPEffects.PPEffects;
            _ppEffectOptions = _availablePPEffects.Select(effectType => effectType.FullName).ToArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            _removedPipeline = false;
            EditorGUILayout.LabelField("Preprocessing Pipelines", EditorStyles.boldLabel);

            // Ensure the "Add Pipeline" button is always visible
            if (GUILayout.Button("Add Preprocessing Pipeline"))
            {
                AddPipeline();
            }

            EditorGUILayout.Space();

            InitializeReorderableLists();
            
            for (int i = 0; i < _preprocessingPipelinesProp.arraySize; i++)
            {
                SerializedProperty pipelineProp = _preprocessingPipelinesProp.GetArrayElementAtIndex(i);

                _showPipelineDetails = EditorGUILayout.Foldout(_showPipelineDetails, $"Pipeline {i + 1}");

                if (_showPipelineDetails)
                {
                    EditorGUILayout.BeginVertical(GUI.skin.box);
                    DisplayPipeline(pipelineProp, i);
                    EditorGUILayout.EndVertical();
                }
            }

            serializedObject.ApplyModifiedProperties();
        }

        private void DisplayFilterFields(Type effectType, Kwargs kwargs)
        {
            KwargsSerializer.DisplayOnUnityEditor(kwargs, effectType);
        }
        private void InitializeReorderableLists()
        {
            _reorderableLists.Clear();
            for (int i = 0; i < _preprocessingPipelinesProp.arraySize; i++)
            {
                CreateReorderableList(i);
            }
        }

        private void CreateReorderableList(int index)
        {
            SerializedProperty pipelineProp = _preprocessingPipelinesProp.GetArrayElementAtIndex(index);
            SerializedProperty ppEffectsProp = pipelineProp.FindPropertyRelative("ppEffects");

            ReorderableList reorderableList = new ReorderableList(serializedObject, ppEffectsProp, true, true, true, true);

            reorderableList.drawHeaderCallback = (Rect rect) =>
            {
                EditorGUI.LabelField(rect, "PPEffects");
            };

            reorderableList.drawElementCallback = (Rect rect, int effectIndex, bool isActive, bool isFocused) =>
            {
                // Prevent drawing pipelines if any was removed. Next frame will recreate them anyway.
                if (_removedPipeline) return;
                SerializedProperty effect = ppEffectsProp.GetArrayElementAtIndex(effectIndex);
                rect.y += 8;
                DisplayPPEffect(effect, rect, index, effectIndex);
            };

            reorderableList.onAddCallback = (ReorderableList list) =>
            {
                ReorderableList.defaultBehaviours.DoAddButton(list);
                ((PreprocessingConfig)target).preprocessingPipelines[index].ppEffects.Add(new PPEffect());
            };

            _reorderableLists.Insert(index, reorderableList);
        }

        private void DisplayPPEffect(SerializedProperty effect, Rect rect, int pipelineIdx, int effectIdx)
        {
            var effectMethodName = effect.FindPropertyRelative("effectName");
            var previousIndex = Array.IndexOf(_ppEffectOptions, effectMethodName.stringValue);
            previousIndex = previousIndex < 0 ? 0 : previousIndex;

            // Popup for selecting the effect type
            var selectedOption = EditorGUI.Popup(
                new Rect(rect.x, rect.y, rect.width - 60, EditorGUIUtility.singleLineHeight),
                previousIndex,
                _ppEffectOptions
            );
            effectMethodName.stringValue = _ppEffectOptions[selectedOption];

            // Get the effect type name for display
            var effectType = _availablePPEffects[selectedOption];
            string effectLabel = effectType.Name + " Parameters"; // Display specific effect name

            // Check if the selected effect has changed
            if (selectedOption != previousIndex)
            {
                // Save changes to SerializedObject
                serializedObject.ApplyModifiedProperties();

                // Clear the kwargs to reset them based on the new effect type
                ((PreprocessingConfig)target).preprocessingPipelines[pipelineIdx].ppEffects[effectIdx].kwargs.Clear();

                // Get the current kwargs for the new selection
                Kwargs kwargs = ((PreprocessingConfig)target).preprocessingPipelines[pipelineIdx].ppEffects[effectIdx].kwargs;

                // Display the fields for the new effect type with specific effect label
                EditorGUILayout.Space();
                EditorGUILayout.LabelField(effectLabel, EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical(GUI.skin.box);
                DisplayFilterFields(effectType, kwargs);
                EditorGUILayout.EndVertical();
            }
            else
            {
                // Display the fields for the existing effect type with specific effect label
                Kwargs kwargs = ((PreprocessingConfig)target).preprocessingPipelines[pipelineIdx].ppEffects[effectIdx].kwargs;

                EditorGUILayout.Space();
                EditorGUILayout.LabelField(effectLabel, EditorStyles.boldLabel);
                EditorGUILayout.BeginVertical(GUI.skin.box);
                DisplayFilterFields(effectType, kwargs);
                EditorGUILayout.EndVertical();
            }
        }


        private void AddPipeline()
        {
            PreprocessingConfig config = (PreprocessingConfig)target;
            config.preprocessingPipelines.Add(new PreprocessingPipeline());
        }

        private void RemovePipeline(int index)
        {
            PreprocessingConfig config = (PreprocessingConfig)target;
            config.preprocessingPipelines.RemoveAt(index);
            _removedPipeline = true;
        }

        private void DisplayPipeline(SerializedProperty pipelineProp, int index)
        {
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Remove Pipeline"))
            {
                RemovePipeline(index);
            }
            EditorGUILayout.EndHorizontal();

            if (index < _reorderableLists.Count)
            {
                _reorderableLists[index].DoLayoutList();
            }
        }
    }
}
