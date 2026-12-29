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

        private static void CheckColors(ButtonScheme scheme, string variant, bool dark, string expected)
        {
            Require(ButtonPalette.Variant(scheme) == variant, "Unexpected variant for " + scheme);
            var p = new ButtonPalette("#6CB6FF", scheme, dark);
            string actual = string.Join(" ", p.Primary, p.OnPrimary, p.Container, p.OnContainer, p.Outline);
            Require(actual == expected, $"Unexpected colors for {variant}, dark={dark}: {actual}");
        }

        public static void CheckReadmeLayouts()
        {
            string stem = "layout-" + Guid.NewGuid().ToString("N");
            string path = "docs/assets/" + stem;
            Directory.CreateDirectory("docs/assets");
            string Image() => RepositorySetup.Artwork("docs/", stem, "Fixture", "84", allowPng: true);
            try
            {
                Require(Image() == "", "Unexpected missing image link.");
                File.WriteAllText(path + ".png", "");
                Require(Image().Contains(path + ".png"), "Expected PNG when SVG is absent.");
                File.WriteAllText(path + ".svg", "");
                Require(Image().Contains(path + ".svg"), "Expected SVG to take priority.");
            }
            finally
            {
                File.Delete(path + ".svg");
                File.Delete(path + ".png");
            }

            const string title = "<h1 align=\"center\">Fixture</h1>\n\n";
            const string image = "<img src=\"assets/banners/en-US.svg\" alt=\"Fixture\">";
            Require(RepositorySetup.Heading(new Options().readmeLayout, "Fixture", image) ==
                title + "<p align=\"center\">\n  " + image + "\n</p>\n\n", "Expected title above banner by default.");
            Require(RepositorySetup.Heading(ReadmeLayout.TitleOnly, "Fixture", image) == title, "Unexpected banner.");
            Require(RepositorySetup.Heading(ReadmeLayout.BannerOnly, "Fixture", image) ==
                "<h1 align=\"center\">" + image + "</h1>\n\n", "Expected banner as heading.");
            foreach (ReadmeLayout mode in Enum.GetValues(typeof(ReadmeLayout)))
                Require(RepositorySetup.Heading(mode, "Fixture", "") == title, "Missing title for " + mode);
        }

        public static void Prerelease()
        {
            var o = new Options { title = "Preview", author = "Maker", email = "maker@example.org",
                id = Id, repository = "Studio/Fixture", remove = false };
            foreach (string invalid in new[] { "v1.2.3", "01.2.3", "1.2.3-", "1.2.3-rc.01", "1.2.3-rc.",
                "1.2.3-.beta", "1.2.3-a..b", "1.2.3-β", "1.2.3-rc_1", "1.2.3-beta+build" })
            {
                o.version = invalid;
                try { _ = new PackagePlan(o); }
                catch (InvalidOperationException error) when (error.Message == MakerText.InvalidVersion) { continue; }
                throw new Exception("Accepted invalid version " + invalid);
            }
            foreach (string version in new[] { "1.2.3", "0.1.0-alpha", "1.2.3-rc.0", "2.0.0-01a.test-build.15" })
            {
                o.version = version;
                _ = new PackagePlan(o);
            }
            o.version = "1.2.3-beta.1";
            o.initialize = true;
            new PackagePlan(o).Apply();
            Require(File.ReadAllText(o.Target + "/package.json").Contains(o.version), "Wrong manifest version.");
            Require(File.ReadAllText("CHANGELOG.md").Contains("[" + o.version + "]"), "Wrong changelog version.");
            string workflow = File.ReadAllText(".github/workflows/release-package.yml");
            Require(workflow.Contains(o.Target) && workflow.Contains("[0-9]+.[0-9]+.[0-9]+-*"), "Missing tag filter.");
            string readme = File.ReadAllText("README.md");
            Require(readme.Contains("/releases\"") && readme.Contains("include_prereleases") &&
                !readme.Contains("/releases/latest"), "Missing prerelease links.");
            Debug.Log("QA prerelease passed");
        }

        public static void Create()
        {
            CheckReadmeLayouts();
            var labels = new System.Collections.Generic.HashSet<string>();
            int saved = MakerText.Selected;
            try
            {
                for (int i = 0; i < MakerText.Names.Length; i++)
                {
                    MakerText.Selected = i;
                    string code = MakerText.Names[i];
                    Require(labels.Add(MakerText.CreatePackage), "Missing language " + code);
                    try { _ = new PackagePlan(new Options()); }
                    catch (InvalidOperationException error) when (error.Message == MakerText.UniqueId) { continue; }
                    throw new Exception("Missing localized validation for " + code);
                }
            }
            finally { MakerText.Selected = saved; }
            // Reference roles from VPM Builder (Material Color Utilities 0.4.0).
            Require(Enum.GetValues(typeof(ButtonScheme)).Length == 9, "Expected nine schemes.");
            Require(new Options().scheme == ButtonScheme.TonalSpot, "Unexpected default scheme.");
            CheckColors(ButtonScheme.TonalSpot, "tonal-spot", false, "#33618d #ffffff #d6e4f7 #3b4857 #73777f");
            CheckColors(ButtonScheme.TonalSpot, "tonal-spot", true, "#9ecafc #003256 #3b4857 #d6e4f7 #8c9199");
            CheckColors(ButtonScheme.Vibrant, "vibrant", false, "#0062a0 #ffffff #d8e2ff #394664 #6f7884");
            CheckColors(ButtonScheme.Vibrant, "vibrant", true, "#9bcaff #003256 #394664 #d8e2ff #89919e");
            CheckColors(ButtonScheme.Fidelity, "fidelity", false, "#0062a0 #ffffff #c2dcfd #48617d #717882");
            CheckColors(ButtonScheme.Fidelity, "fidelity", true, "#a7d0ff #003256 #324b66 #a1bbda #8a919c");
            CheckColors(ButtonScheme.Content, "content", false, "#0062a0 #ffffff #c2dcfd #48617d #717882");
            CheckColors(ButtonScheme.Content, "content", true, "#a7d0ff #003256 #324b66 #a1bbda #8a919c");
            CheckColors(ButtonScheme.Neutral, "neutral", false, "#565f6b #ffffff #dfe3eb #42474e #777778");
            CheckColors(ButtonScheme.Neutral, "neutral", true, "#bec7d5 #28313c #42474e #dfe3eb #919091");
            CheckColors(ButtonScheme.Monochrome, "monochrome", false, "#000000 #e2e2e2 #d4d4d4 #1b1b1b #777777");
            CheckColors(ButtonScheme.Monochrome, "monochrome", true, "#ffffff #1b1b1b #474747 #e2e2e2 #919191");
            CheckColors(ButtonScheme.Rainbow, "rainbow", false, "#0062a0 #ffffff #d6e4f7 #3b4857 #777777");
            CheckColors(ButtonScheme.Rainbow, "rainbow", true, "#9bcaff #003256 #3b4857 #d6e4f7 #919191");
            CheckColors(ButtonScheme.FruitSalad, "fruit-salad", false, "#00696e #ffffff #9cf0f5 #004f53 #6b7889");
            CheckColors(ButtonScheme.FruitSalad, "fruit-salad", true, "#4cd9e1 #003739 #004f53 #9cf0f5 #8492a4");
            CheckColors(ButtonScheme.Expressive, "expressive", false, "#496724 #ffffff #ffd7ee #5e3c53 #727785");
            CheckColors(ButtonScheme.Expressive, "expressive", true, "#afd282 #1f3700 #5e3c53 #ffd7ee #8c909f");
            Require(new ButtonPalette("#F3DEAD", ButtonScheme.Fidelity, true).Primary == "#fffbff",
                "Near-white gamut boundary mismatch.");
            Require(Embedded(), "Expected embedded package.");
            var o = new Options { title = "Sample", author = "Maker", email = "maker@example.org",
                id = "com.studio.empty", runtime = true };
            var plan = new PackagePlan(o);
            Require(!plan.Changes.Any(line => line.Contains("README")), "Unexpected repository edit.");
            plan.Apply();
            Require(PlayerSettings.companyName == "DefaultCompany" && PlayerSettings.productName == "PackageMaker",
                "Package-only creation changed project settings.");
            Debug.Log("QA create passed");
        }

        public static void Convert()
        {
            var o = new Options { title = "Fixture", author = "Maker", email = "maker@example.org",
                id = Id, repository = "Studio/Fixture", initialize = true, scheme = ButtonScheme.FruitSalad, source = "Assets/Fixture" };
            PlayerSettings.companyName = "Existing Studio";
            string guid = AssetDatabase.AssetPathToGUID("Assets/Fixture/Widget/Editor/Inspector.cs");
            Require(!string.IsNullOrEmpty(guid), "Missing asset GUID.");
            var plan = new PackagePlan(o);
            Require(plan.Changes.Any(line => line.Contains("productName")) &&
                !plan.Changes.Any(line => line.Contains("companyName")) && PlayerSettings.productName == "PackageMaker",
                "Project settings preview changed or included customized values.");
            Require(plan.Warnings.Any(line => line.Contains(MakerText.Hardcoded)), "Missing warning.");
            SessionState.SetString("PMFixtureInspector", guid);
            plan.Apply();
            Require(File.Exists(o.Target + "/package.json") && Directory.Exists(o.source),
                "Scripts moved before the destination package was registered.");
            foreach (var id in new[] { Maker, "../bad", Id })
            {
                o.id = id;
                try { _ = new PackagePlan(o); }
                catch (InvalidOperationException) { continue; }
                throw new Exception("Accepted invalid ID " + id);
            }
            Debug.Log("QA conversion scheduled");
        }

        public static void Finish()
        {
            string target = "Packages/" + Id;
            string guid = SessionState.GetString("PMFixtureInspector", "");
            Require(Registered(Id) && !Directory.Exists("Assets/Fixture") && !File.Exists("Assets/Fixture.meta") &&
                AssetDatabase.GUIDToAssetPath(guid) == target + "/Editor/Widget/Editor/Inspector.cs",
                "The converted script did not retain its asset reference.");
            CheckFixture();
            Require(File.ReadAllText(target + "/Editor/Widget/Editor/Inspector.cs.meta").Contains(guid), "GUID changed.");
            Require(File.ReadAllText(".github/workflows/release-package.yml").Contains(target), "Wrong workflow.");
            Require(File.ReadAllText("Packages/.gitignore").Contains("!/" + Id + "/"), "Wrong Git rule.");
            Require(File.ReadAllText("source.json").Contains("studio.github.io/Fixture/index.json"), "Wrong index.");
            Require(File.ReadAllText("source.json").Contains("\"fruit-salad\""), "Wrong theme variant.");
            Require(File.ReadAllText("docs/assets/buttons/en-US/vpm.svg").Contains("#00696e"),
                "Button palette does not match the listing.");
            foreach (string locale in new[] { "en-US", "ja-JP", "ko-KR", "zh-CN", "zh-TW" })
            {
                bool root = locale == "en-US";
                string text = File.ReadAllText(root ? "README.md" : "docs/README." + locale + ".md");
                Require(text.Contains("https://github.com/Studio/Fixture.git?path=/" + target) &&
                    text.Contains("img.shields.io/github/v/release/Studio/Fixture") &&
                    text.Contains("https://github.com/Studio/Fixture/releases/latest") &&
                    !text.Contains(Maker), "Wrong links in " + locale);
                string guide = (root ? "docs/" : "") + "guide." + locale + ".md";
                Require(text.StartsWith("<p align=\"center\">\n  ", StringComparison.Ordinal) &&
                    text.Contains("<strong>") && text.Contains("&nbsp; · &nbsp;") &&
                    text.Contains("<h1 align=\"center\">Fixture</h1>") &&
                    text.Contains("href=\"" + guide + "#installation\"") &&
                    text.Contains("href=\"" + guide + "\"") &&
                    !text.Contains("assets/icon.") && !text.Contains("assets/banners/") && !text.Contains("assets/demos/"),
                    "Unexpected text-only layout in " + locale);
                int previous = -1;
                foreach (string button in new[] { "vpm", "download", "upm" })
                {
                    string path = "assets/buttons/" + locale + "/" + button + ".svg";
                    int index = text.IndexOf((root ? "docs/" : "") + path, StringComparison.Ordinal);
                    Require(index > previous && File.Exists("docs/" + path), "Missing or misplaced " + path);
                    previous = index;
                }
                Require(text.IndexOf("img.shields.io", StringComparison.Ordinal) > previous,
                    "Expected version below installation buttons in " + locale);
            }
            Debug.Log("QA conversion passed");
            Require(PlayerSettings.companyName == "Existing Studio" && PlayerSettings.productName == "Fixture" &&
                PlayerSettings.WSA.packageName == Id && PlayerSettings.WSA.applicationDescription == "Fixture",
                "Unexpected project settings after reload.");
            RemoveTool(Id);
            Require(!File.Exists(PackagePlan.Tool + "/package.json") && Directory.Exists(PackagePlan.Tool + "/Editor"),
                "Tool sources must remain available during recompilation.");
            Debug.Log("QA removal passed");
        }
    }
}
