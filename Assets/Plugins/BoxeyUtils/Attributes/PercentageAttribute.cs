using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    public class PercentageAttribute : PropertyAttribute {
        
    }
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(PercentageAttribute))]
    public class PercentagePropertyDrawer : PropertyDrawer {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType == SerializedPropertyType.Float) {
                var value = property.floatValue;
                EditorGUI.BeginChangeCheck();

                // Draw the slider
                value = EditorGUI.Slider(position, label, value, 0f, 1f);

                if (EditorGUI.EndChangeCheck()) {
                    property.floatValue = value;
                }

                // Set the control name for focus checking
                GUI.SetNextControlName(property.name);
                var percentageText = $"{value * 100f:0.00}%";
                position.x += 100;
                EditorGUI.TextField(position, percentageText);
                
            }else {
                EditorGUI.LabelField(position, label.text, "Use Percentage with float.");
            }
        }
    }
#endif
}