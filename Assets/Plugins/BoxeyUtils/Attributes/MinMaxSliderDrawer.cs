using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    public class MinMaxSliderAttribute : PropertyAttribute {
        public float Min { get; }
        public float Max { get; }

        public MinMaxSliderAttribute(float min, float max) {
            Min = min;
            Max = max;
        }
    }
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(MinMaxSliderAttribute))]
    public class MinMaxSliderDrawer : PropertyDrawer {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            var range = attribute as MinMaxSliderAttribute;;

            if (property.propertyType == SerializedPropertyType.Vector2)
            {
                var value = property.vector2Value;
                var minValue = value.x;
                var maxValue = value.y;

                var labelWidth = EditorGUIUtility.labelWidth;
                var labelRect = new Rect(position.x, position.y, labelWidth, position.height);
                var sliderRect = new Rect(position.x + labelWidth, position.y, position.width - labelWidth, position.height);

                // Draw label
                EditorGUI.LabelField(labelRect, label);

                // Draw MinMaxSlider
                EditorGUI.MinMaxSlider(sliderRect, ref minValue, ref maxValue, range.Min, range.Max);

                // Clamp values
                value.x = Mathf.Clamp(minValue, range.Min, range.Max);
                value.y = Mathf.Clamp(maxValue, range.Min, range.Max);

                // Tooltip on hover
                if (sliderRect.Contains(Event.current.mousePosition))
                {
                    GUI.Label(sliderRect, new GUIContent("", $"Min: {value.x:F2}, Max: {value.y:F2}"));
                }

                // Assign back to property
                property.vector2Value = value;
            }
            else
            {
                EditorGUI.LabelField(position, label.text, "Use MinMaxSlider with Vector2");
            }
        }
    }
#endif
}