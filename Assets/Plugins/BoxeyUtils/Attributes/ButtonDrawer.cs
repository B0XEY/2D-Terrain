using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Attributes {
    [AttributeUsage(AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
    public class ButtonAttribute : PropertyAttribute{
        public readonly string CustomLabel;
        public ButtonAttribute(string customLabel = ""){
            CustomLabel = customLabel;
        }
    }
#if UNITY_EDITOR
    [CustomEditor(typeof(MonoBehaviour), true)]
    public class ButtonDrawer : UnityEditor.Editor {
        public override void OnInspectorGUI(){
            DrawDefaultInspector();
            var methods = target.GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public);
            foreach (var method in methods){
                var buttonAttributes = (ButtonAttribute[])method.GetCustomAttributes(typeof(ButtonAttribute), true);
                if (buttonAttributes.Length > 0){
                    var label = string.IsNullOrEmpty(buttonAttributes[0].CustomLabel) ? ObjectNames.NicifyVariableName(method.Name) : buttonAttributes[0].CustomLabel;
                    if (GUILayout.Button(label)){
                        method.Invoke(target, null);
                    }
                }
            }
        }
    }
#endif
}