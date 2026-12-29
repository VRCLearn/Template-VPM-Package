// SPDX-License-Identifier: MIT OR Apache-2.0
using System;

namespace VRCLearn.PackageMaker
{
    internal sealed class ReadmeButtons
    {
        private readonly ButtonPalette light, dark;
        private readonly bool prerelease;

        internal ReadmeButtons(Options options)
        {
            light = new ButtonPalette(options.color, options.scheme, false);
            dark = new ButtonPalette(options.color, options.scheme, true);
            prerelease = options.version.Contains("-");
        }

        private string Releases(string repository) =>
            "https://github.com/" + repository + (prerelease ? "/releases" : "/releases/latest");

        internal string Header(PackagePlan plan, string code, string prefix, string site,
            string repository, out string gitSection)
        {
            var (vpm, download, git, vpmWidth, downloadWidth, gitWidth, instructions) = Labels(code);
            string folder = "assets/buttons/" + code + "/";
            string Button(string file, string label, int width, string url, string icon)
            {
                string path = folder + file + ".svg";
                plan.Write("docs/" + path, Svg(code, file, label, width, icon));
                return $"  <a href=\"{url}\"><img src=\"{prefix}{path}\" alt=\"{label}\"></a>\n";
            }
            gitSection = (code == "en-US" ? "" : "<a id=\"install-via-git\"></a>\n\n") + "## " + git + "\n\n" + instructions + "\n\n";
            return "<p align=\"center\">\n" +
                Button("vpm", vpm, vpmWidth, site, "M5 12h14M12 5v14") +
                Button("download", download, downloadWidth, Releases(repository), "M12 3v12m-5-5 5 5 5-5M4 16v4h16v-4") +
                Button("upm", git, gitWidth, "#install-via-git", "M8 6 2 12l6 6m8-12 6 6-6 6M14 3l-4 18") +
                "</p>\n\n";
        }

        internal string VersionBadge(string repository)
        {
            string filter = prerelease ? "include_prereleases&amp;" : "";
            return $"<a href=\"{Releases(repository)}\"><img src=\"https://img.shields.io/github/v/release/{repository}?{filter}label=version&amp;color={light.Primary.Substring(1)}\" alt=\"Version\"></a>";
        }

        private static (string, string, string, int, int, int, string) Labels(string code)
        {
            const string menu = "**Window → Package Manager → + → Add package from git URL**";
            switch (code)
            {
                case "en-US": return ("Install with VPM", "Download .unitypackage", "Install via Git", 174, 230, 154,
                    $"In Unity, choose {menu}, paste the URL below and select **Add**.");
                case "ja-JP": return ("VPM でインストール", ".unitypackage をダウンロード", "Git でインストール", 204, 264, 192,
                    $"Unity で {menu} を選び、次の URL を貼り付けて **Add** を押します。");
                case "ko-KR": return ("VPM으로 설치", ".unitypackage 다운로드", "Git으로 설치", 162, 222, 150,
                    $"Unity에서 {menu} 을 선택하고 아래 URL을 붙여넣은 후 **Add** 를 누릅니다.");
                case "zh-CN": return ("通过 VPM 安装", "下载 .unitypackage", "通过 Git 安装", 166, 194, 154,
                    $"在 Unity 中选择 {menu}，粘贴下方地址并点击 **Add**。");
                case "zh-TW": return ("透過 VPM 安裝", "下載 .unitypackage", "透過 Git 安裝", 166, 194, 154,
                    $"在 Unity 中選擇 {menu}，貼上下方網址並按下 **Add**。");
                default: throw new ArgumentException("Unknown language " + code);
            }
        }

        private string Svg(string code, string file, string label, int width, string icon)
        {
            bool outlined = file == "upm";
            string Style(ButtonPalette palette)
            {
                string fill = outlined ? "none; stroke:" + palette.Outline :
                    file == "vpm" ? palette.Primary : palette.Container;
                string ink = outlined ? palette.Primary : file == "vpm" ? palette.OnPrimary : palette.OnContainer;
                return $"rect {{ fill:{fill} }} path {{ stroke:{ink} }} text {{ fill:{ink} }}";
            }
            string bounds = outlined ? $"x=\"2.5\" y=\"4.5\" width=\"{width-5}\" height=\"39\" rx=\"19.5\"" :
                $"x=\"2\" y=\"4\" width=\"{width-4}\" height=\"40\" rx=\"20\"";
            return $@"<svg xmlns=""http://www.w3.org/2000/svg"" width=""{width}"" height=""48"" viewBox=""0 0 {width} 48"" lang=""{code}"">
  <title>{label}</title>
  <style>
    {Style(light)}
    @media (prefers-color-scheme: dark) {{ {Style(dark)} }}
  </style>
  <rect {bounds}/>
  <path transform=""translate(18 15) scale(.75)"" d=""{icon}"" fill=""none"" stroke-width=""2"" stroke-linecap=""round"" stroke-linejoin=""round""/>
  <text x=""44"" y=""29"" font-family=""Roboto,Segoe UI,Arial,sans-serif"" font-size=""14"" font-weight=""500"" letter-spacing="".1"">{label}</text>
</svg>
";
        }
    }
}
