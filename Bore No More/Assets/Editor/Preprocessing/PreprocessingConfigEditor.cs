using UnityEditor;
using UnityEditorInternal;
using UnityEngine;
using SO.Preprocessing;
using System.Collections.Generic;
using Local.BNMManager.Preprocessing;
using Local.BNMManager.Preprocessing.PPEffects;

namespace Editor.Preprocessing
{
    [CustomEditor(typeof(PreprocessingConfig))]
    public class PreprocessingConfigEditor : UnityEditor.Editor
    {
        private SerializedProperty _preprocessingPipelinesProp;
        private List<ReorderableList> _reorderableLists = new List<ReorderableList>();
        private bool _showPipelineDetails = false;

        private void OnEnable()
        {
            _preprocessingPipelinesProp = serializedObject.FindProperty("preprocessingPipelines");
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
                SerializedProperty effectProp = ppEffectsProp.GetArrayElementAtIndex(effectIndex);

                rect.y += 2;
                EditorGUI.PropertyField(new Rect(rect.x, rect.y, rect.width - 60, EditorGUIUtility.singleLineHeight),
                                        effectProp.FindPropertyRelative("preprocessingType"), GUIContent.none);

                // TODO: display options for each effect type
            };

            reorderableList.onAddCallback = (ReorderableList list) =>
            {
                ReorderableList.defaultBehaviours.DoAddButton(list);
                ((PreprocessingConfig)target).preprocessingPipelines[index].ppEffects.Add(new PPEffect());
            };

            _reorderableLists.Insert(index, reorderableList);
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

        private void RemovePPEffect(int pipelineIndex, int effectIndex)
        {
            PreprocessingConfig config = (PreprocessingConfig)target;
            config.preprocessingPipelines[pipelineIndex].ppEffects.RemoveAt(effectIndex);

            // Update the SerializedObject to reflect the changes
            serializedObject.ApplyModifiedProperties();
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
