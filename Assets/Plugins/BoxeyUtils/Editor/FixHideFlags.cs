using UnityEditor;
using UnityEngine;

namespace BoxeyUtils.Editor {
#if UNITY_EDITOR
    public class FixHideFlags : EditorWindow {
        private string _folderPath = "";
        private bool _isFixing = false;

        [MenuItem("Tools/Fix HideFlags")]
        private static void ShowWindow() {
            var window = GetWindow<FixHideFlags>("Fix HideFlags");
            window.minSize = new Vector2(400, 110);
            window.maxSize = new Vector2(400, 110);
        }

        private void OnGUI() {
            GUILayout.Space(10);
            GUILayout.Label("Fix HideFlags for UI Images", EditorStyles.boldLabel);

            GUILayout.Space(10);
            GUILayout.Label("Select the folder path to fix HideFlags", EditorStyles.label);

            GUILayout.Space(10);
            if (GUILayout.Button("Select Folder", GUILayout.Height(40))) {
                var selectedPath = EditorUtility.OpenFolderPanel("Select Folder", Application.dataPath, "");
                if (!string.IsNullOrEmpty(selectedPath)) {
                    _folderPath = "Assets" + selectedPath.Substring(Application.dataPath.Length);
                }
            }
            if (!string.IsNullOrEmpty(_folderPath)) {
                minSize = new Vector2(400, 190);
                maxSize = new Vector2(400, 190);
                GUILayout.Space(10);
                GUILayout.Label($"Selected Folder: {_folderPath}", EditorStyles.label);
                GUILayout.Space(10);
                var buttonText = _isFixing ? "Fix HideFlags (Done)" : "Fix HideFlags";
                if (GUILayout.Button(buttonText, GUILayout.Height(40))) {
                    if (!_isFixing) {
                        FixFlags(_folderPath);
                        _isFixing = true;
                        EditorApplication.delayCall += () => {
                            _isFixing = false;
                            Repaint();
                        };
                    }
                }
                EditorApplication.delayCall -= () => {
                    _isFixing = false;
                    Repaint();
                };
            }
        }
        private static void FixFlags(string path) {
            var assetPaths = AssetDatabase.FindAssets("t:Texture2D", new[] { path });
            foreach (var assetPath in assetPaths) {
                var asset = AssetDatabase.LoadAssetAtPath<Texture2D>(AssetDatabase.GUIDToAssetPath(assetPath));
                if (asset != null && (asset.hideFlags & HideFlags.DontSave) != 0) {
                    asset.hideFlags &= ~HideFlags.DontSave;
                    EditorUtility.SetDirty(asset);
                    Debug.Log($"Fixed HideFlags for: {asset.name}");
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
    }
#endif
}