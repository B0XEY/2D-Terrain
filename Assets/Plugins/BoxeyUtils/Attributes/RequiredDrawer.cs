using System;
using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    [AttributeUsage(AttributeTargets.Field)]
    public class RequiredAttribute : PropertyAttribute { }
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(RequiredAttribute))]
    public class RequiredDrawer : PropertyDrawer {
        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            var baseHeight = EditorGUI.GetPropertyHeight(property, label, true);
            return property.objectReferenceValue == null ? baseHeight + 40f : baseHeight;
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.ObjectReference)
            {
                EditorGUI.PropertyField(position, property, label, true);
                return;
            }

            bool isNull = property.objectReferenceValue == null;

            if (isNull) {
                var warningRect = new Rect(position.x, position.y, position.width, 40);
                EditorGUI.HelpBox(warningRect, "Required field missing!", MessageType.Error);
                position.y += 45;
            }

            EditorGUI.PropertyField(position, property, label, true);
        }
    }
#endif
}