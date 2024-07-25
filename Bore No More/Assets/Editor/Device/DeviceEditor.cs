
using UnityEditor;
using UnityEngine;

namespace Editor.Device
{
    [CustomEditor(typeof(SO.Device.Device))]
    public class DeviceEditor: UnityEditor.Editor
    {
        private bool _showColumns = true;
        private SerializedProperty _columns;
        
        private void OnEnable()
        {
            _columns = serializedObject.FindProperty("columns");
        }

        private void DisplayColumns()
        {
            EditorGUILayout.BeginVertical(GUI.skin.box);
            for (int i = 0; i < _columns.arraySize; i++)
            {
                SerializedProperty property = _columns.GetArrayElementAtIndex(i);
                EditorGUILayout.PropertyField(property.FindPropertyRelative("dataColumnName"), new GUIContent($"{i:D2}: Column Name"));
            }
            EditorGUILayout.EndVertical();
            
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Add DataColumn"))
            {
                _columns.arraySize++;
            }
            if (GUILayout.Button("Remove DataColumn"))
            {
                _columns.arraySize--;
            }
            EditorGUILayout.EndHorizontal();
        }
        public override void OnInspectorGUI()
        {
            serializedObject.Update();
            
            EditorGUILayout.PropertyField(serializedObject.FindProperty("deviceName"));
            EditorGUILayout.Space();

            _showColumns = EditorGUILayout.Foldout(_showColumns, $"Data Columns ({_columns.arraySize})");
            if (_showColumns)
            {
                DisplayColumns();
            }
            
            serializedObject.ApplyModifiedProperties();
        }
    }
}