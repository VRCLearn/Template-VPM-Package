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
            GUILayout.Label(heading, EditorStyles.boldLabel);
            EditorGUILayout.Space(6);
            scroll = EditorGUILayout.BeginScrollView(scroll);
            if (created) Result();
            else if (preview == null) Form();
            else Review();
            EditorGUILayout.EndScrollView();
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
            convert = GUILayout.Toolbar(convert ? 1 : 0, new[] { "Create package", "Convert assets" }) == 1;
            EditorGUILayout.Space(8);
            if (convert)
            {
                folder = (DefaultAsset)EditorGUILayout.ObjectField("Source folder", folder, typeof(DefaultAsset), false);
                EditorGUILayout.HelpBox("Moves the selected Assets folder and its metadata into Packages. Editor folders are separated automatically.", MessageType.Info);
            }
            data.id = EditorGUILayout.TextField("Package ID", data.id).Trim();
            data.title = EditorGUILayout.TextField("Display name", data.title);
            data.description = EditorGUILayout.TextField("Description", data.description);
            data.version = EditorGUILayout.TextField("Package version", data.version).Trim();
            data.author = EditorGUILayout.TextField("Author", data.author);
            data.email = EditorGUILayout.TextField("Public email", data.email).Trim();
            EditorGUILayout.Space(10);
            GUILayout.Label("Package layout", EditorStyles.boldLabel);
            if (!convert)
            {
                data.editor = EditorGUILayout.Toggle("Editor", data.editor);
                data.runtime = EditorGUILayout.Toggle("Runtime", data.runtime);
            }
            data.assemblies = EditorGUILayout.Toggle("Generate asmdefs", data.assemblies);
            EditorGUILayout.Space(10);
            data.initialize = EditorGUILayout.ToggleLeft("Initialize repository", data.initialize, EditorStyles.boldLabel);
            if (data.initialize)
            {
                data.repository = EditorGUILayout.TextField("GitHub owner/repo", data.repository).Trim();
                data.scheme = (ButtonScheme)EditorGUILayout.EnumPopup("Theme scheme", data.scheme);
                data.color = EditorGUILayout.TextField("Theme color", data.color).Trim();
                data.remove = EditorGUILayout.ToggleLeft("Remove Package Maker after setup", data.remove);
                EditorGUILayout.HelpBox("Replaces the template listing, release target, Git ignore rule, changelog and five sets of documentation and button images. Review the paths before applying.", MessageType.Warning);
            }
            if (EditorGUI.EndChangeCheck()) error = null;
        }

        private PackagePlan Build()
        {
            data.source = convert ? AssetDatabase.GetAssetPath(folder) : "";
            if (convert) PackagePlan.Require(!string.IsNullOrEmpty(data.source), "Select a source folder.");
            return new PackagePlan(data);
        }

        private void Review()
        {
            GUILayout.Label("Review changes", EditorStyles.boldLabel);
            foreach (string line in preview.Changes) GUILayout.Label(line, EditorStyles.wordWrappedLabel);
            foreach (string warning in preview.Warnings) EditorGUILayout.HelpBox(warning, MessageType.Warning);
            if (convert || data.initialize)
                EditorGUILayout.HelpBox("These changes cannot be undone in Unity. No backup is created.", MessageType.Warning);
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
                EditorGUILayout.HelpBox("Waiting for Unity to import the package and compile successfully. Check the Console for errors.", MessageType.Info);
            else
                EditorGUILayout.HelpBox("Unity has registered the package. Check your changes before committing.", MessageType.Info);
            if (data.initialize && data.remove)
                EditorGUILayout.HelpBox("Finish permanently deletes " + PackagePlan.Tool + " and everything inside it. Close this window to keep the tool.", MessageType.Warning);
        }

        private void Actions()
        {
            if (created)
            {
                using (new EditorGUI.DisabledScope(!Ready()))
                {
                    bool remove = data.initialize && data.remove;
                    if (GUILayout.Button(remove ? "Finish and remove Package Maker" : "Finish", GUILayout.Height(30)))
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
                if (GUILayout.Button("Review changes", GUILayout.Height(30)))
                {
                    error = null;
                    preview = Build();
                    scroll = Vector2.zero;
                }
                return;
            }
            EditorGUILayout.BeginHorizontal();
            bool back = GUILayout.Button("Back", GUILayout.Height(30));
            bool apply = GUILayout.Button("Apply changes", GUILayout.Height(30));
            EditorGUILayout.EndHorizontal();
            if (back) { preview = null; scroll = Vector2.zero; }
            if (!apply) return;
            var current = Build();
            PackagePlan.Require(current.Changes.SequenceEqual(preview.Changes) && current.Warnings.SequenceEqual(preview.Warnings),
                "The project changed. Review it again.");
            current.Apply();
            created = true;
            preview = null;
            scroll = Vector2.zero;
            GUIUtility.ExitGUI();
        }
    }
}
