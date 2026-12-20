// SPDX-License-Identifier: MIT OR Apache-2.0
// Run only in a disposable copy of the template, inside the editor assembly.
using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using static VRCLearn.PackageMaker.PackagePlan;

namespace VRCLearn.PackageMaker
{
    public static class MakerChecks
    {
        private const string Id = "com.studio.fixture";
        private static void CheckFixture()
        {
            Require(File.Exists("docs/extra.md") && File.ReadAllText("docs/extra.md").Trim() == "keep" &&
                File.Exists("Packages/" + Id + "/Runtime/Asset.txt"), "Expected disposable fixture.");
        }

        public static void Create()
        {
            Require(Embedded(), "Expected embedded package.");
            var o = new Options { title = "Sample", author = "Maker", email = "maker@example.org",
                id = "com.studio.empty", runtime = true };
            var plan = new PackagePlan(o);
            Require(!plan.Changes.Any(line => line.Contains("README")), "Unexpected repository edit.");
            plan.Apply();
            Debug.Log("QA create passed");
        }

        public static void Convert()
        {
            var o = new Options { title = "Fixture", author = "Maker", email = "maker@example.org",
                id = Id, repository = "Studio/Fixture", initialize = true, source = "Assets/Fixture" };
            string guid = AssetDatabase.AssetPathToGUID("Assets/Fixture/Widget/Editor/Inspector.cs");
            Require(!string.IsNullOrEmpty(guid), "Missing asset GUID.");
            var plan = new PackagePlan(o);
            Require(plan.Warnings.Any(line => line.Contains("hardcoded")), "Missing warning.");
            plan.Apply();
            CheckFixture();
            Require(File.ReadAllText(o.Target + "/Editor/Widget/Editor/Inspector.cs.meta").Contains(guid), "GUID changed.");
            Require(File.ReadAllText(".github/workflows/release-package.yml").Contains(o.Target), "Wrong workflow.");
            Require(File.ReadAllText("Packages/.gitignore").Contains("!/" + Id + "/"), "Wrong Git rule.");
            Require(File.ReadAllText("source.json").Contains("studio.github.io/Fixture/index.json"), "Wrong index.");
            foreach (var id in new[] { Maker, "../bad", Id })
            {
                o.id = id;
                try { _ = new PackagePlan(o); }
                catch (InvalidOperationException) { continue; }
                throw new Exception("Accepted invalid ID " + id);
            }
            Debug.Log("QA conversion passed");
        }

        public static void Finish()
        {
            CheckFixture();
            RemoveTool(Id);
            Debug.Log("QA removal passed");
        }
    }
}
