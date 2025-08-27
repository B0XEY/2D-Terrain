using System;
using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    [AttributeUsage(AttributeTargets.Field, Inherited = true, AllowMultiple = true)]
    public class ShowIfAttribute : PropertyAttribute {
        public readonly string Condition;
        public ShowIfAttribute(string condition) {
            Condition = condition;
        }
    }

#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(ShowIfAttribute))]
    public class ShowIfDrawer : PropertyDrawer {
        private ShowIfAttribute ShowIfAttribute => (ShowIfAttribute)attribute;

        private (bool conditionMet, string errorMessage) EvaluateCondition(SerializedProperty property) {
            string condition = ShowIfAttribute.Condition;
            bool conditionMet = false;
            string errorMessage = null;

            if (condition.Contains("==")) {
                string[] parts = condition.Split(new[] { "==" }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length != 2) {
                    errorMessage = "Invalid condition format. Use 'property == value'.";
                } else {
                    string leftProp = parts[0].Trim();
                    string rightValue = parts[1].Trim();
                    SerializedProperty leftProperty = property.serializedObject.FindProperty(leftProp);

                    if (leftProperty == null) {
                        errorMessage = $"Property '{leftProp}' not found.";
                    } else {
                        switch (leftProperty.propertyType) {
                            case SerializedPropertyType.Boolean:
                                if (bool.TryParse(rightValue, out bool boolValue)) {
                                    conditionMet = leftProperty.boolValue == boolValue;
                                } else {
                                    errorMessage = $"Could not parse '{rightValue}' as boolean.";
                                }
                                break;
                            case SerializedPropertyType.Enum:
                                string[] enumNames = leftProperty.enumNames;
                                int targetIndex = Array.IndexOf(enumNames, rightValue);
                                if (targetIndex == -1) {
                                    errorMessage = $"Enum value '{rightValue}' not found in '{leftProp}'.";
                                } else {
                                    conditionMet = leftProperty.enumValueIndex == targetIndex;
                                }
                                break;
                            case SerializedPropertyType.Integer:
                                if (int.TryParse(rightValue, out int intValue)) {
                                    conditionMet = leftProperty.intValue == intValue;
                                } else {
                                    errorMessage = $"Could not parse '{rightValue}' as integer.";
                                }
                                break;
                            default:
                                errorMessage = $"Unsupported property type for comparison: {leftProperty.propertyType}.";
                                break;
                        }
                    }
                }
            } else {
                SerializedProperty boolProperty = property.serializedObject.FindProperty(condition);
                if (boolProperty == null) {
                    errorMessage = $"Boolean property '{condition}' not found.";
                } else if (boolProperty.propertyType != SerializedPropertyType.Boolean) {
                    errorMessage = $"Property '{condition}' is not a boolean.";
                } else {
                    conditionMet = boolProperty.boolValue;
                }
            }

            return (conditionMet, errorMessage);
        }

        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            var evaluation = EvaluateCondition(property);

            if (!string.IsNullOrEmpty(evaluation.errorMessage)) {
                EditorGUI.HelpBox(position, evaluation.errorMessage, MessageType.Error);
            } else if (evaluation.conditionMet) {
                EditorGUI.PropertyField(position, property, label);
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label) {
            var evaluation = EvaluateCondition(property);
            if (!string.IsNullOrEmpty(evaluation.errorMessage)) {
                return EditorGUIUtility.singleLineHeight;
            }
            return evaluation.conditionMet ? EditorGUI.GetPropertyHeight(property, label) : 0f;
        }
    }
#endif
}