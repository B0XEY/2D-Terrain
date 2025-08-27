using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    public class EnumButtonsAttribute : PropertyAttribute { }
#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(EnumButtonsAttribute))]
    public class EnumButtonDrawer : PropertyDrawer {
        private static readonly Color selectedColor = new Color(0.8f, 0.8f, 0.8f);
        private const float buttonHeight = 20f;   // Height of each button row
        private const float padding = 5f; // Padding between buttons

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.Enum) {
                EditorGUI.PropertyField(position, property, label);
                return;
            }
            
            var enumNames = property.enumDisplayNames;
            var currentValue = property.enumValueIndex;
            int buttonCount = enumNames.Length;
            
            // Calculate button widths dynamically based on content size
            float totalWidth = position.width;
            float[] buttonWidths = new float[buttonCount];
            float maxWidth = 0f;
            
            for (int i = 0; i < buttonCount; i++) {
                buttonWidths[i] = GUI.skin.button.CalcSize(new GUIContent(enumNames[i])).x + padding;
                maxWidth = Mathf.Max(maxWidth, buttonWidths[i]);
            }
            
            int buttonsPerRow = Mathf.FloorToInt(totalWidth / maxWidth);
            buttonsPerRow = Mathf.Max(1, buttonsPerRow);
            int rowCount = Mathf.CeilToInt((float)buttonCount / buttonsPerRow);
            
            position.height = buttonHeight * rowCount;
            
            for (int i = 0; i < buttonCount; i++) {
                int row = i / buttonsPerRow;
                int col = i % buttonsPerRow;
                float buttonWidth = totalWidth / buttonsPerRow;
                
                var buttonRect = new Rect(
                    position.x + col * buttonWidth, 
                    position.y + row * buttonHeight, 
                    buttonWidth, 
                    buttonHeight
                );
                
                var originalColor = GUI.backgroundColor;
                if (i == currentValue) {
                    GUI.backgroundColor = selectedColor;
                }
                if (GUI.Button(buttonRect, enumNames[i], EditorStyles.miniButton)) {
                    property.enumValueIndex = i;
                }
                GUI.backgroundColor = originalColor;
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            if (property.propertyType != SerializedPropertyType.Enum) {
                return base.GetPropertyHeight(property, label);
            }
            
            var enumNames = property.enumDisplayNames;
            int buttonCount = enumNames.Length;
            float totalWidth = EditorGUIUtility.currentViewWidth - 40; // Adjust for padding
            
            float maxWidth = 0f;
            for (int i = 0; i < buttonCount; i++) {
                maxWidth = Mathf.Max(maxWidth, GUI.skin.button.CalcSize(new GUIContent(enumNames[i])).x + padding);
            }
            
            int buttonsPerRow = Mathf.FloorToInt(totalWidth / maxWidth);
            buttonsPerRow = Mathf.Max(1, buttonsPerRow);
            int rowCount = Mathf.CeilToInt((float)buttonCount / buttonsPerRow);
            
            return buttonHeight * rowCount;
        }
    }
#endif
}