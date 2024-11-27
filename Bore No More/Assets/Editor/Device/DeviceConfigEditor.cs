using System;
using System.Linq;
using Local.BNMManager.Device.Streamers;
using UnityEngine;
using UnityEditor;
using SO.Device;

namespace Editor.Device
{

    [CustomEditor(typeof(DeviceConfig))]
    public class DeviceConfigEditor : UnityEditor.Editor
    {

        private bool _showDataColumns = false;
        
        private string[] _streamerOptions;
        private int _selectedOption;
        private Type[] _availableStreamers;
        private SerializedProperty _streamerName;
        private SerializedProperty _selectedDeviceProp;

        private void OnEnable()
        {
            
            _streamerName = serializedObject.FindProperty("streamerName");
            _selectedDeviceProp = serializedObject.FindProperty("selectedDevice");
            
            _availableStreamers = AvailableStreamers.Streamers;
            _streamerOptions = _availableStreamers.Select(streamerType => streamerType.FullName).ToArray();
            _selectedOption = Array.IndexOf(_streamerOptions, _streamerName.stringValue);
            _selectedOption = _selectedOption < 0 ? 0 : _selectedOption;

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

                var activeColumns = config.selectedDevice.columns.Count(column => column.isEnabled);
                _showDataColumns = EditorGUILayout.Foldout(_showDataColumns, $"Data Columns {activeColumns} / {config.selectedDevice.columns.Count}");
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
            GUIContent labelWithTooltip = new GUIContent("Streamer", "To display custom streamer, add its type to Type[] Streamers inside AvailableStreamers.cs");
            _selectedOption = EditorGUILayout.Popup(labelWithTooltip, _selectedOption, _streamerOptions);
            _streamerName.stringValue = _streamerOptions[_selectedOption];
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


