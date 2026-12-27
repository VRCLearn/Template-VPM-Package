// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.PackageMaker
{
    internal sealed class MakerWindow : EditorWindow
    {
        [SerializeField] private Options data = new Options();
        [SerializeField] private DefaultAsset folder;
        [SerializeField] private bool convert, created;
        private Vector2 scroll;
        private PackagePlan preview;
        private string error;

        [Serializable]
        private sealed class Manifest
        {
            public string version = "";
        }

        private string heading;

        private void OnEnable()
        {
            var package = UnityEditor.PackageManager.PackageInfo.FindForAssembly(typeof(MakerWindow).Assembly);
            string version = package?.version;
            if (package == null)
            {
                // Manual UnityPackage imports live under Assets, outside the package registry.
                string script = AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(this));
                string root = Path.GetDirectoryName(Path.GetDirectoryName(script));
                string manifest = Path.Combine(root, "package.json");
                if (File.Exists(manifest))
                    version = JsonUtility.FromJson<Manifest>(File.ReadAllText(manifest))?.version;
            }
            heading = "VRCLearn Package Maker " + version;
        }

        [MenuItem("Tools/VRCLearn/Package Maker")]
        private static void Open()
        {
            var window = GetWindow<MakerWindow>("Package Maker");
            window.minSize = new Vector2(440, 420);
        }

        private void OnInspectorUpdate()
        {
            if (created) Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.BeginHorizontal();
            GUILayout.Space(12);
            EditorGUILayout.BeginVertical();
            EditorGUILayout.BeginHorizontal();
            GUILayout.Label(heading, EditorStyles.boldLabel);
            GUILayout.FlexibleSpace();
            int language = EditorGUILayout.Popup(MakerText.Language, MakerText.Names, GUILayout.Width(110));
            EditorGUILayout.EndHorizontal();
            if (language != MakerText.Language)
            {
                MakerText.Language = language;
                error = null;
                preview = null;
                scroll = Vector2.zero;
                GUIUtility.ExitGUI();
            }
            EditorGUILayout.Space(6);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (created) Result();
            else if (preview == null) Form();
            else Review();
            EditorGUILayout.EndScrollView();
            if (preview != null && (convert || data.initialize))
                EditorGUILayout.HelpBox(MakerText.Irreversible, MessageType.Warning);
            if (error != null) EditorGUILayout.HelpBox(error, MessageType.Error);
            EditorGUILayout.Space(8);
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
                EditorApplication.isCompiling || EditorApplication.isUpdating))
            {
                try { Actions(); }
                catch (ExitGUIException) { throw; }
                catch (Exception e) { error = e.Message; preview = null; }
            }
            EditorGUILayout.Space(12);
            EditorGUILayout.EndVertical();
            GUILayout.Space(12);
            EditorGUILayout.EndHorizontal();
        }

        private void Form()
        {
            EditorGUI.BeginChangeCheck();
            convert = GUILayout.Toolbar(convert ? 1 : 0, new[] { MakerText.CreatePackage, MakerText.ConvertAssets }) == 1;
            EditorGUILayout.Space(8);
            if (convert)
            {
                folder = (DefaultAsset)EditorGUILayout.ObjectField(MakerText.SourceFolder, folder, typeof(DefaultAsset), false);
                EditorGUILayout.HelpBox(MakerText.MoveNotice, MessageType.Info);
            }
            data.id = EditorGUILayout.TextField(MakerText.PackageId, data.id).Trim();
            data.title = EditorGUILayout.TextField(MakerText.DisplayName, data.title);
            data.description = EditorGUILayout.TextField(MakerText.Description, data.description);
            data.version = EditorGUILayout.TextField(MakerText.Version, data.version).Trim();
            data.author = EditorGUILayout.TextField(MakerText.Author, data.author);
            data.email = EditorGUILayout.TextField(MakerText.Email, data.email).Trim();
            EditorGUILayout.Space(10);
            GUILayout.Label(MakerText.Layout, EditorStyles.boldLabel);
            if (!convert)
            {
                data.editor = EditorGUILayout.Toggle("Editor", data.editor);
                data.runtime = EditorGUILayout.Toggle("Runtime", data.runtime);
            }
            data.assemblies = EditorGUILayout.Toggle(MakerText.Assemblies, data.assemblies);
            EditorGUILayout.Space(10);
            data.initialize = EditorGUILayout.ToggleLeft(MakerText.Initialize, data.initialize, EditorStyles.boldLabel);
            if (data.initialize)
            {
                data.repository = EditorGUILayout.TextField(MakerText.Repository, data.repository).Trim();
                data.scheme = (ButtonScheme)EditorGUILayout.EnumPopup(MakerText.Scheme, data.scheme);
                data.color = EditorGUILayout.TextField(MakerText.Color, data.color).Trim();
                data.readmeLayout = (ReadmeLayout)EditorGUILayout.Popup(MakerText.ReadmeLayoutLabel,
                    (int)data.readmeLayout, MakerText.ReadmeLayoutNames);
                data.remove = EditorGUILayout.ToggleLeft(MakerText.Remove, data.remove);
                EditorGUILayout.HelpBox(MakerText.Overwrite, MessageType.Warning);
            }
            if (EditorGUI.EndChangeCheck()) error = null;
        }

        private PackagePlan Build()
        {
            data.source = convert ? AssetDatabase.GetAssetPath(folder) : "";
            if (convert) PackagePlan.Require(!string.IsNullOrEmpty(data.source), MakerText.SelectSource);
            return new PackagePlan(data);
        }

        private void Review()
        {
            GUILayout.Label(MakerText.Review, EditorStyles.boldLabel);
            foreach (string line in preview.Changes) GUILayout.Label(line, EditorStyles.wordWrappedLabel);
            foreach (string warning in preview.Warnings) EditorGUILayout.HelpBox(warning, MessageType.Warning);
        }

        private bool Ready()
        {
            return PackagePlan.Registered(data.id) &&
                !EditorUtility.scriptCompilationFailed && !EditorApplication.isCompiling && !EditorApplication.isUpdating;
        }

        private void Result()
        {
            GUILayout.Label(data.Target, EditorStyles.boldLabel);
            if (!Ready())
                EditorGUILayout.HelpBox(MakerText.Waiting, MessageType.Info);
            else
                EditorGUILayout.HelpBox(MakerText.Registered, MessageType.Info);
            if (data.initialize && data.remove)
                EditorGUILayout.HelpBox(string.Format(MakerText.DeleteNotice, PackagePlan.Tool), MessageType.Warning);
        }

        private void Actions()
        {
            if (created)
            {
                using (new EditorGUI.DisabledScope(!Ready()))
                {
                    bool remove = data.initialize && data.remove;
                    if (GUILayout.Button(remove ? MakerText.FinishRemove : MakerText.Finish, GUILayout.Height(30)))
                    {
                        if (remove) PackagePlan.RemoveTool(data.id);
                        Close();
                        GUIUtility.ExitGUI();
                    }
                }
                return;
            }
            if (preview == null)
            {
                if (GUILayout.Button(MakerText.Review, GUILayout.Height(30)))
                {
                    error = null;
                    preview = Build();
                    scroll = Vector2.zero;
                }
                return;
            }
            EditorGUILayout.BeginHorizontal();
            bool back = GUILayout.Button(MakerText.Back, GUILayout.Height(30));
            bool apply = GUILayout.Button(MakerText.Apply, GUILayout.Height(30));
            EditorGUILayout.EndHorizontal();
            if (back) { preview = null; scroll = Vector2.zero; }
            if (!apply) return;
            var current = Build();
            PackagePlan.Require(current.Changes.SequenceEqual(preview.Changes) && current.Warnings.SequenceEqual(preview.Warnings),
                MakerText.Changed);
            current.Apply(e =>
            {
                if (!this) return;
                created = false;
                error = e.Message;
                Repaint();
            });
            created = true;
            preview = null;
            scroll = Vector2.zero;
            GUIUtility.ExitGUI();
        }
    }
}
