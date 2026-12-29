// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.Compilation;
using UnityEditor.PackageManager;
using PackageInfo = UnityEditor.PackageManager.PackageInfo;
using UnityEngine;

namespace VRCLearn.PackageMaker
{
    internal enum ReadmeLayout { TitleAndBanner, TitleOnly, BannerOnly }

    [Serializable]
    internal sealed class Options
    {
        public string id = "", title = "", version = "1.0.0", author = "", email = "", description = "";
        public string repository = "", source = "", color = "#6CB6FF";
        public ReadmeLayout readmeLayout = ReadmeLayout.TitleAndBanner;
        public ButtonScheme scheme = ButtonScheme.TonalSpot;
        public bool editor = true, runtime, assemblies = true, initialize, remove = true;
        public string Target => "Packages/" + id;
    }

    internal sealed class PackagePlan
    {
        internal const string Maker = "com.vrclearn.packagemaker";
        internal const string Tool = "Packages/" + Maker;
        internal readonly List<string> Changes = new List<string>();
        internal readonly List<string> Warnings = new List<string>();
        private readonly Dictionary<string, string> writes = new Dictionary<string, string>();
        private readonly List<(string from, string to)> moves = new List<(string, string)>();
        private readonly List<string> folders = new List<string>();
        private readonly List<Action> projectSettings = new List<Action>();
        private readonly Options options;
        private bool movesScripts;

        [Serializable] internal class Author { public string name, email; }
        [Serializable] private class Dependencies { }
        [Serializable] private class Manifest
        {
            public string name, displayName, version, description, unity = "2022.3";
            public Author author;
            public Dependencies vpmDependencies = new Dependencies();
        }

        internal static void Require(bool valid, string message)
        {
            if (!valid) throw new InvalidOperationException(message);
        }

        // Only accept project-relative paths. Never traverse a linked folder during cleanup.
        internal static void CheckPath(string path)
        {
            string current = "";
            foreach (string segment in path.Split('/'))
            {
                Require(segment.Length > 0 && segment != "." && segment != ".." &&
                    segment.IndexOfAny(Path.GetInvalidFileNameChars()) < 0, MakerText.InvalidPath + " " + path);
                current = Path.Combine(current, segment);
                if (File.Exists(current) || Directory.Exists(current))
                    Require((File.GetAttributes(current) & FileAttributes.ReparsePoint) == 0,
                        MakerText.Linked + " " + current);
            }
        }

        internal static bool Embedded()
        {
            var info = PackageInfo.FindForAssembly(typeof(PackagePlan).Assembly);
            return info != null && info.name == Maker && info.source == PackageSource.Embedded &&
                Path.GetFullPath(info.resolvedPath) == Path.GetFullPath(Tool);
        }

        internal static void RemoveTool(string id)
        {
            ValidateId(id);
            CheckPath(Tool);
            Require(Embedded() && Registered(id),
                MakerText.MissingPackage);
            Require(!EditorApplication.isCompiling && !EditorApplication.isUpdating && !EditorUtility.scriptCompilationFailed,
                MakerText.Compile);
            // Unity can still compile the previous assembly graph while resolving packages.
            // Unregister the manifest first and keep its sources until that compilation ends.
            File.Delete(Tool + "/package.json");
            CompilationPipeline.compilationFinished += FinishRemoval;
            Client.Resolve();
        }

        private static void FinishRemoval(object context)
        {
            CompilationPipeline.compilationFinished -= FinishRemoval;
            CheckPath(Tool);
            Require(!File.Exists(Tool + "/package.json"), MakerText.Embedded);
            Directory.Delete(Tool, true);
        }

        internal static bool Registered(string id)
        {
            var info = PackageInfo.FindForAssetPath("Packages/" + id + "/package.json");
            return info != null && info.name == id && info.source == PackageSource.Embedded;
        }

        private static void ValidateId(string id)
        {
            Require(id.Length <= 214 && id != Maker && Regex.IsMatch(id, @"\A[a-z0-9][a-z0-9_-]*(\.[a-z0-9][a-z0-9_-]*)+\z"),
                MakerText.UniqueId);
        }

        private const string Number = @"(?:0|[1-9][0-9]*)";
        private const string Identifier = @"(?:" + Number + @"|[0-9]*[A-Za-z-][A-Za-z0-9-]*)";
        private const string VersionPattern = @"\A" + Number + @"(?:\." + Number + @"){2}(?:-" +
            Identifier + @"(?:\." + Identifier + @")*)?\z";

        internal PackagePlan(Options o)
        {
            options = o;
            ValidateId(o.id);
            CheckPath(o.Target);
            Require(!Regex.IsMatch(o.id, @"\A(con|prn|aux|nul|com[1-9]|lpt[1-9])\."), MakerText.Portable);
            Require(!Directory.Exists(o.Target) && !File.Exists(o.Target) &&
                !PackageInfo.GetAllRegisteredPackages().Any(p => p.name == o.id), MakerText.Exists);
            Require(Regex.IsMatch(o.version, VersionPattern), MakerText.InvalidVersion);
            Require(!string.IsNullOrWhiteSpace(o.title) && !string.IsNullOrWhiteSpace(o.author) &&
                Regex.IsMatch(o.email, @"\A[^@\s]+@[^@\s]+\z"), MakerText.Identity);
            var manifest = new Manifest {
                name = o.id, displayName = o.title, version = o.version, description = o.description,
                author = new Author { name = o.author, email = o.email }
            };
            Write(o.Target + "/package.json", JsonUtility.ToJson(manifest, true) + "\n");
            bool editor = o.editor && o.source.Length == 0, runtime = o.runtime && o.source.Length == 0;
            if (o.source.Length != 0)
            {
                ConvertAssets(o, ref editor, ref runtime);
                if (!o.initialize)
                    Warnings.Add(MakerText.Track);
            }
            Require(editor || runtime, MakerText.SelectLayout);
            if (runtime) AssemblyFolder("Runtime", false);
            if (editor) AssemblyFolder("Editor", runtime);
            if (o.initialize)
            {
                RepositorySetup.Configure(this, o);
                PlanProjectSettings(o);
                if (o.remove)
                {
                    CheckPath(Tool);
                    Require(Embedded(), MakerText.Embedded);
                    Changes.Add(MakerText.Delete + "   " + Tool + "/ " + MakerText.All);
                }
            }
        }

        private void PlanProjectSettings(Options o)
        {
            void Set(string field, string value, Action<string> apply)
            {
                Changes.Add(MakerText.Replace + "   ProjectSettings/ProjectSettings.asset · " + field + " → " + value);
                projectSettings.Add(() => apply(value));
            }

            if (PlayerSettings.companyName == "DefaultCompany")
                Set("companyName", o.author, value => PlayerSettings.companyName = value);
            if (PlayerSettings.productName == "PackageMaker")
                Set("productName", o.title, value => PlayerSettings.productName = value);
            if (PlayerSettings.WSA.packageName == "PackageMaker")
            {
                string name = o.id.Replace('_', '-');
                Set("metroPackageName", name.Substring(0, Math.Min(50, name.Length)), value => PlayerSettings.WSA.packageName = value);
            }
            if (PlayerSettings.WSA.applicationDescription == "PackageMaker")
                Set("metroApplicationDescription", string.IsNullOrWhiteSpace(o.description) ? o.title : o.description,
                    value => PlayerSettings.WSA.applicationDescription = value);
        }

        private void AssemblyFolder(string part, bool referenceRuntime)
        {
            string path = options.Target + "/" + part;
            folders.Add(path);
            if (!options.assemblies)
            {
                Changes.Add(MakerText.DirectoryLabel + "   " + path);
                return;
            }
            string name = options.id + "." + part;
            string references = referenceRuntime ? "\"" + options.id + ".Runtime\"" : "";
            string platforms = part == "Editor" ? "\"Editor\"" : "";
            Write(path + "/" + name + ".asmdef", "{\n    \"name\": \"" + name +
                "\",\n    \"references\": [" + references + "],\n    \"includePlatforms\": [" + platforms + "]\n}\n");
        }

        private void ConvertAssets(Options o, ref bool editor, ref bool runtime)
        {
            string src = o.source;
            CheckPath(src);
            CheckPath(src + ".meta");
            Require(src.StartsWith("Assets/", StringComparison.Ordinal) && Directory.Exists(src) &&
                File.Exists(src + ".meta"), MakerText.Imported);
            bool onlyEditor = src.Split('/').Any(IsEditor);
            string root = o.Target + (onlyEditor ? "/Editor" : "/Runtime");
            editor |= onlyEditor;
            runtime |= !onlyEditor;
            Move(src, root);
            var editors = new List<string>();
            var pending = new Stack<string>();
            pending.Push(src);
            while (pending.Count > 0)
            {
                string dir = pending.Pop();
                string relative = dir.Substring(src.Length).TrimStart('/');
                bool inEditor = onlyEditor || relative.Split('/').Any(IsEditor);
                foreach (string entry in Directory.EnumerateFileSystemEntries(dir))
                {
                    string path = entry.Replace('\\', '/');
                    CheckPath(path);
                    string suffix = path.Substring(src.Length);
                    if (Directory.Exists(path))
                    {
                        if (!inEditor && IsEditor(Path.GetFileName(path)))
                        {
                            editor = true;
                            editors.Add(suffix);
                        }
                        pending.Push(path);
                    }
                    else if (path.EndsWith(".asmdef", StringComparison.OrdinalIgnoreCase) || path.EndsWith(".asmref", StringComparison.OrdinalIgnoreCase))
                    {
                        Require(!o.assemblies, string.Format(MakerText.AssemblyConflict, path));
                        Warnings.Add(MakerText.References + " " + path);
                    }
                    else if (path.EndsWith(".cs", StringComparison.OrdinalIgnoreCase))
                    {
                        movesScripts = true;
                        string code = File.ReadAllText(path);
                        if (code.Contains("Assets/")) Warnings.Add(MakerText.Hardcoded + " " + path);
                        if (!inEditor && code.Contains("UnityEditor")) Warnings.Add(MakerText.EditorOnly + " " + path);
                    }
                }
            }
            foreach (string suffix in editors)
            {
                bool direct = editors.Count == 1 && IsEditor(suffix.Substring(1));
                Move(root + suffix, o.Target + "/Editor" + (direct ? "" : suffix));
            }
            Warnings.Add(MakerText.ReviewReferences);
        }

        private static bool IsEditor(string name) => name.Equals("Editor", StringComparison.OrdinalIgnoreCase);

        private void Move(string from, string to)
        {
            moves.Add((from, to));
            Changes.Add(MakerText.Move + "   " + from + " → " + to + "   (+ .meta)");
        }

        internal void Write(string path, string content)
        {
            CheckPath(path);
            Require(!Directory.Exists(path), MakerText.FileExpected + " " + path);
            writes.Add(path, content);
            Changes.Add((File.Exists(path) ? MakerText.Replace + "   " : MakerText.Create + "   ") + path);
        }

        internal void Apply(Action<Exception> onConversionError = null)
        {
            Require(!Directory.Exists(options.Target), MakerText.TargetExists);
            if (!movesScripts)
            {
                ApplyFiles();
                Client.Resolve();
                AssetDatabase.Refresh();
                return;
            }

            // Register the destination before moving scripts so Unity sees both paths in one refresh.
            string manifest = options.Target + "/package.json";
            Directory.CreateDirectory(options.Target);
            File.WriteAllText(manifest, writes[manifest]);
            writes.Remove(manifest);
            Events.registeredPackages += OnRegistered;
            try { Client.Resolve(); }
            catch
            {
                Events.registeredPackages -= OnRegistered;
                throw;
            }

            void OnRegistered(PackageRegistrationEventArgs args)
            {
                if (!args.added.Any(p => p.name == options.id)) return;
                Events.registeredPackages -= OnRegistered;
                try
                {
                    Require(Registered(options.id), MakerText.MissingPackage);
                    CheckPath(options.Target);
                    CheckPath(options.source);
                    ApplyFiles();
                    AssetDatabase.Refresh();
                    // The previous incremental compilation graph still names the old Assets paths.
                    CompilationPipeline.RequestScriptCompilation(RequestScriptCompilationOptions.CleanBuildCache);
                }
                catch (Exception e)
                {
                    Debug.LogException(e);
                    onConversionError?.Invoke(e);
                }
            }
        }

        private void ApplyFiles()
        {
            AssetDatabase.DisallowAutoRefresh();
            try
            {
                foreach (var move in moves)
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(move.to));
                    Directory.Move(move.from, move.to);
                    if (File.Exists(move.from + ".meta")) File.Move(move.from + ".meta", move.to + ".meta");
                }
                foreach (string folder in folders) Directory.CreateDirectory(folder);
                foreach (var file in writes)
                {
                    string parent = Path.GetDirectoryName(file.Key);
                    if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
                    File.WriteAllText(file.Key, file.Value);
                }
                foreach (var apply in projectSettings) apply();
            }
            finally { AssetDatabase.AllowAutoRefresh(); }
        }
    }
}
