using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public class InlineButtonAttribute : PropertyAttribute {
        public string MethodName { get; }
        public string ButtonLabel { get; }

        public InlineButtonAttribute(string methodName, string buttonLabel) {
            MethodName = methodName;
            ButtonLabel = buttonLabel;
        }
    }

#if UNITY_EDITOR
    [CustomPropertyDrawer(typeof(InlineButtonAttribute))]
    public class InlineButtonDrawer : PropertyDrawer {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label) {
            var attr = (InlineButtonAttribute)attribute;

            EditorGUI.BeginProperty(position, label, property);

            var padding = 8f;
            var buttonWidth = GUI.skin.button.CalcSize(new GUIContent(attr.ButtonLabel)).x + padding;
            var fieldWidth = position.width - buttonWidth - 2;

            var fieldRect = new Rect(position.x, position.y, fieldWidth, 18);
            var buttonRect = new Rect(position.x + fieldWidth + 2, position.y, buttonWidth, 18);

            EditorGUI.PropertyField(fieldRect, property, label);

            if (GUI.Button(buttonRect, attr.ButtonLabel)) {
                var target = property.serializedObject.targetObject;
                var method = target.GetType().GetMethod(attr.MethodName, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (method != null) {
                    method.Invoke(target, null);
                } else {
                    Debug.LogError($"[InlineButton] Method '{attr.MethodName}' not found on {target.GetType().Name}");
                }
            }

            EditorGUI.EndProperty();
        }
    }
#endif
}