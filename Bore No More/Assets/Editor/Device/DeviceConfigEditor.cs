using UnityEngine;
using UnityEditor;
using SO.Device;

namespace Editor.Device
{

    [CustomEditor(typeof(DeviceConfig))]
    public class DeviceConfigEditor : UnityEditor.Editor
    {

        private bool _showDataColumns = false;
        
        private SerializedProperty _selectedDeviceProp;

        private void OnEnable()
        {
            _selectedDeviceProp = serializedObject.FindProperty("selectedDevice");
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            EditorGUILayout.PropertyField(_selectedDeviceProp);

            DeviceConfig config = (DeviceConfig)target;
            if (config.selectedDevice != null)
            {
                EditorGUILayout.Space();
                EditorGUILayout.LabelField("Device Properties", EditorStyles.boldLabel);

                _showDataColumns = EditorGUILayout.Foldout(_showDataColumns, $"Data Columns ({config.selectedDevice.columns.Count})");
                if (_showDataColumns)
                {
                    DisplayColumns(config);
                }
                
            }
            DisplayFields();
            serializedObject.ApplyModifiedProperties();
        }

        private void DisplayFields()
        {
            EditorGUILayout.PropertyField(serializedObject.FindProperty("streamerType"));
            EditorGUILayout.Space();
            EditorGUILayout.PropertyField(serializedObject.FindProperty("ipAddress"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("port"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("connectionTimeout"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("format"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("delimiter"));
            EditorGUILayout.PropertyField(serializedObject.FindProperty("bytesBufferSize"));
        }
        private void DisplayColumns(DeviceConfig config)
        {
            int counter = 0;
            EditorGUILayout.BeginVertical(GUI.skin.box);
            foreach (var property in config.selectedDevice.columns)
            {
                property.isEnabled = EditorGUILayout.Toggle($"{counter:D2}: {property.dataColumnName}", property.isEnabled);
                counter++;
            }
            EditorGUILayout.EndVertical();
        }
    }

}


