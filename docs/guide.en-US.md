# Open the guide

**English** · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Open the repository root in Unity 2022.3 or later. For use in another project, install the package from the VPM index. Choose **Tools → VRCLearn → Package Maker**. The window follows the system language. Use the language menu to save a different choice.

## Create package

Enter the package ID, display name, version, author and public email. Choose Editor, Runtime or both. Assembly definitions are optional.

Use the same version in `package.json`, the dated changelog heading and the Git tag. Use `1.0.0` for a stable release or `1.0.0-beta.1` for a prerelease. Omit the `v` prefix and build metadata. Prereleases leave GitHub Latest unchanged. Set `"stableOnly": true` in `source.json` to exclude prereleases from the VPM index.

## Convert assets

Select a folder under `Assets/`. Conversion moves its contents and `.meta` files. Editor folders are separated from runtime assets. Review hardcoded paths and assembly references. Disable generation if you have existing assembly definitions.

## Initialize repository

Initialization updates the template’s default company and product names from the author and display name. The Windows package name and description use the package ID and description. The preview lists the new values. Customized fields stay unchanged.

In a copy of this template, enter your GitHub owner/repository and theme color. Review the release workflow, Git rules, listing, changelog and five language versions of the README and guide. Only listed files are replaced.

Choose one of nine schemes under **Theme scheme**. The default is **Tonal Spot**. The five READMEs include a release badge and buttons for VPM, UnityPackage and Git. The SVGs in `docs/assets/buttons/` use the same theme as the VPM site and remain after tool removal. The badge and download link need a published release.

Under **Initialize repository**, **README layout** defaults to **Title and banner**, with the package name above the banner. Choose **Title only** to hide the banner or **Banner only** if the artwork includes the name.

Add optional artwork before initialization. Use `docs/assets/icon.svg` or `docs/assets/icon.png` for the shared 84 px icon and `docs/assets/banners/<locale>.svg` or `docs/assets/banners/<locale>.png` for each full-width banner. SVG takes priority when both formats exist. Place usage demos in `docs/assets/demos/<locale>/demo.svg`. Replace `<locale>` with a language code such as `en-US`. Languages without a banner show the package name. Missing icons and demos are omitted.

Review the changes before applying. There is no backup or Undo. After successful compilation, the removal button permanently deletes the embedded tool folder including local edits. Uncheck removal or close the window to keep it. Publish separately.

[Package Maker](../README.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/en-US/package.md)
