using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Editor {
#if UNITY_EDITOR
    [CustomEditor(typeof(MonoBehaviour), true)]
    public class HideScriptFieldInspector : UnityEditor.Editor {
        public override void OnInspectorGUI() {
            serializedObject.Update();
            var property = serializedObject.GetIterator();
            property.NextVisible(true); // Skip the script field.

            do {
                if (property.name == "m_Script") continue; // Skip the script field.
                EditorGUILayout.PropertyField(property, true); // Draw the property.
            } while (property.NextVisible(false)); // Move to the next property.

            serializedObject.ApplyModifiedProperties();
        }
    }
#endif
}