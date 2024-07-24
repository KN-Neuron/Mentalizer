using UnityEngine;
using UnityEditor;
using SO.Device;
using static UnityEngine.GraphicsBuffer;


namespace Editor.Device
{

    [CustomEditor(typeof(DeviceConfig))]
    public class DeviceConfigEditor : UnityEditor.Editor
    {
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

                foreach (var property in config.selectedDevice.properties)
                {
                    property.isEnabled = EditorGUILayout.Toggle(property.dataColumnName, property.isEnabled);
                }
            }

            serializedObject.ApplyModifiedProperties();
        }
    }

}


