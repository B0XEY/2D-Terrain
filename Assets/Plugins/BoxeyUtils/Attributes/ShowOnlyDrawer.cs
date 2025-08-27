 using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    public class ShowOnlyAttribute : PropertyAttribute{ }
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(ShowOnlyAttribute))]
    public class ShowOnlyDrawer : PropertyDrawer{
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.isArray && property.propertyType != SerializedPropertyType.String) {
                property.isExpanded = EditorGUI.Foldout(new Rect(position.x, position.y, position.width, EditorGUIUtility.singleLineHeight), property.isExpanded, label);
                if (property.isExpanded) {
                    EditorGUI.indentLevel++;
                    for (int i = 0; i < property.arraySize; i++) {
                        SerializedProperty element = property.GetArrayElementAtIndex(i);
                        Rect elementRect = new Rect(position.x, position.y + (i + 1) * EditorGUIUtility.singleLineHeight, position.width, EditorGUIUtility.singleLineHeight);
                        EditorGUI.BeginDisabledGroup(true);
                        EditorGUI.PropertyField(elementRect, element, true);
                        EditorGUI.EndDisabledGroup();
                    }
                    EditorGUI.indentLevel--;
                }
            } else {
                EditorGUI.BeginDisabledGroup(true);
                EditorGUI.PropertyField(position, property, label, true);
                EditorGUI.EndDisabledGroup();
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            if (property.isArray && property.propertyType != SerializedPropertyType.String && property.isExpanded) {
                float totalHeight = EditorGUIUtility.singleLineHeight; // Foldout height
                for (int i = 0; i < property.arraySize; i++) {
                    totalHeight += EditorGUI.GetPropertyHeight(property.GetArrayElementAtIndex(i), true);
                }
                return totalHeight;
            }
            return EditorGUI.GetPropertyHeight(property, true);
        }
    }
#endif
}