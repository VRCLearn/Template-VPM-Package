// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using static VRCLearn.PackageMaker.PackagePlan;

namespace VRCLearn.PackageMaker
{
    internal static class RepositorySetup
    {
        private const string Workflow = ".github/workflows/release-package.yml";
        private const string Ignore = "Packages/.gitignore";

        [Serializable] private class Listing
        {
            public string name, id, url, description;
            public Author author;
            public string[] githubRepos;
            public Theme theme;
        }

        [Serializable] private class Theme { public string color, variant; }

        internal static void Configure(PackagePlan plan, Options o)
        {
            Require(Regex.IsMatch(o.repository, @"\A[a-zA-Z0-9_-]+/(?!\.{1,2}\z)[a-zA-Z0-9_.-]+\z"),
                "Enter the GitHub repository as owner/repository.");
            Require(Regex.IsMatch(o.color, @"\A#[0-9a-fA-F]{6}\z"), "Use a six-digit hex color.");
            CheckPath(Workflow);
            CheckPath(Ignore);
            Require(File.Exists(Workflow) && File.Exists(Ignore), "Open a copy of Template-VPM-Package to initialize a repository.");
            string workflow = File.ReadAllText(Workflow);
            string ignore = File.ReadAllText(Ignore);
            Require(workflow.Contains("package: " + Tool + "\n") || workflow.Contains("package: " + Tool + "\r\n"),
                "The release workflow must target " + Tool);
            Require(ignore.Contains("!/" + Maker + "/"), "Missing template package rule in " + Ignore);
            plan.Write(Workflow, workflow.Replace("package: " + Tool, "package: " + o.Target));
            plan.Write(Ignore, ignore.Replace("!/" + Maker + "/", "!/" + o.id + "/"));
            var repo = o.repository.Split('/');
            string host = repo[0].ToLowerInvariant() + ".github.io";
            string site = "https://" + host + "/" + (repo[1].Equals(host, StringComparison.OrdinalIgnoreCase) ? "" : repo[1] + "/");
            var listing = new Listing {
                name = o.title, id = o.id + ".listing", url = site + "index.json", description = o.description,
                author = new Author { name = o.author, email = o.email }, githubRepos = new[] { o.repository },
                theme = new Theme { color = o.color, variant = o.scheme == ButtonScheme.Vibrant ? "vibrant" : "tonal-spot" }
            };
            plan.Write("source.json", JsonUtility.ToJson(listing, true) + "\n");
            plan.Write("CHANGELOG.md", "# Changelog\n\n## [" + o.version + "] - " +
                DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture) +
                "\n\n### Added\n\n- Initial release of " + o.title + ".\n");
            Documents(plan, o, site);
        }

        private static void Documents(PackagePlan plan, Options o, string site)
        {
            var buttons = new ReadmeButtons(o);
            var languages = new[] {
                ("en-US", "English", "Getting started", "Installation", "Usage"),
                ("ja-JP", "日本語", "はじめに", "インストール", "使い方"),
                ("ko-KR", "한국어", "시작하기", "설치", "사용법"),
                ("zh-CN", "简体中文", "使用指南", "安装", "使用方法"),
                ("zh-TW", "繁體中文", "使用指南", "安裝", "使用方式")
            };
            foreach (var (code, name, guide, install, usage) in languages)
            {
                bool root = code == "en-US";
                string docs = root ? "docs/" : "";
                string readme = root ? "README.md" : "docs/README." + code + ".md";
                string links = string.Join(" · ", languages.Select(lang => lang.Item1 == code ?
                    "**" + name + "**" : "[" + lang.Item2 + "](" +
                    (lang.Item1 == "en-US" ? "../README.md" : docs + "README." + lang.Item1 + ".md") + ")"));
                string header = buttons.Header(plan, code, docs, site, o.repository, out string gitSection);
                string gitUrl = "https://github.com/" + o.repository + ".git?path=/" + o.Target;
                string description = string.IsNullOrWhiteSpace(o.description) ? "" : o.description + "\n\n";
                plan.Write(readme, "<h1 align=\"center\">" + System.Net.WebUtility.HtmlEncode(o.title) +
                    "</h1>\n\n" + links + "\n\n" + header + description +
                    "[" + guide + "](" + docs + "guide." + code + ".md)\n\n" +
                    gitSection + "```text\n" + gitUrl + "\n```\n");
                plan.Write("docs/guide." + code + ".md", "# " + guide + "\n\n[" + o.title + "](" +
                    (root ? "../README.md" : "README." + code + ".md") + ")\n\n## " + install +
                    "\n\n[" + o.id + "](" + site + ")\n\n## " + usage + "\n");
            }
        }
    }
}
