using System;
using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class CreateObjectAttribute : PropertyAttribute { }
    
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(CreateObjectAttribute))]
    public class CreateScriptableObjectDrawer : PropertyDrawer {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            EditorGUI.BeginProperty(position, label, property);
        
            var fieldRect = new Rect(position.x, position.y, position.width - 50, 18);
            var buttonRect = new Rect(position.x + position.width - 45, position.y, 45, 18);
        
            EditorGUI.PropertyField(fieldRect, property, label);
        
            if (GUI.Button(buttonRect, "New")) {
                CreateNewScriptableObject(property);
            }
        
            EditorGUI.EndProperty();
        }
        private void CreateNewScriptableObject(SerializedProperty property) {
            var objectType = fieldInfo.FieldType;
            if (objectType.IsArray || objectType.IsGenericType) {
                Debug.LogError("CreateScriptableObjectAttribute does not support arrays or generic types.");
                return;
            }

            var asset = ScriptableObject.CreateInstance(objectType);
            var path = "Assets/New " + objectType.Name + ".asset";
            path = AssetDatabase.GenerateUniqueAssetPath(path);
        
            AssetDatabase.CreateAsset(asset, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        
            EditorGUIUtility.PingObject(asset);
            property.objectReferenceValue = asset;
            property.serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}