using System;
using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using SO.Preprocessing;
using System.Collections.Generic;
using System.Linq;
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
        private bool _showPipelineDetails = false;
        private FilterEffect a = new FilterEffect();
        
        private void OnEnable()
        {
            _preprocessingPipelinesProp = serializedObject.FindProperty("preprocessingPipelines");
            
            _availablePPEffects = AvailablePPEffects.PPEffects;
            _ppEffectOptions = _availablePPEffects.Select(effectType => effectType.FullName).ToArray();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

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

        private void DisplayFilterFields(Type effectType)
        {
            foreach(var field in effectType.GetFields())
            {
                // TODO: Support int, string, bool, list<T>
                // TODO: Support attributes
                if (field.FieldType == typeof(float))
                {
                     float x = EditorGUILayout.FloatField(field.Name, 0.0f);
                }
            }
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
                
                SerializedProperty effect = ppEffectsProp.GetArrayElementAtIndex(effectIndex);
                rect.y += 8;
                DisplayPPEffect(effect, rect);
            };

            reorderableList.onAddCallback = (ReorderableList list) =>
            {
                ReorderableList.defaultBehaviours.DoAddButton(list);
                ((PreprocessingConfig)target).preprocessingPipelines[index].ppEffects.Add(new PPEffect());
            };

            _reorderableLists.Insert(index, reorderableList);
        }

        private void DisplayPPEffect(SerializedProperty effect, Rect rect)
        {
            var effectMethodName = effect.FindPropertyRelative("preprocessingMethodName");
            var previousIndex = Array.IndexOf(_ppEffectOptions, effectMethodName.stringValue);
            previousIndex = previousIndex < 0 ? 0 : previousIndex;
            
            var selectedOption = EditorGUI.Popup(
                new Rect(rect.x, rect.y, rect.width - 60, EditorGUIUtility.singleLineHeight),
                previousIndex, 
                _ppEffectOptions
            );
            effectMethodName.stringValue = _ppEffectOptions[selectedOption];
            // TODO: display options for each effect type
            var effectType = _availablePPEffects[selectedOption];
            DisplayFilterFields(effectType);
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
