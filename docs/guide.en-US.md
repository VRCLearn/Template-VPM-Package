# Open the guide

**English** · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Open the repository root in Unity 2022.3 or later. For use in another project, install the package from the VPM index. Choose **Tools → VRCLearn → Package Maker**. The window follows the system language. Use the language menu to save a different choice.

## Create package

Enter the package ID, display name, stable version, author and public email. Choose Editor, Runtime or both. Assembly definitions are optional.

## Convert assets

Select a folder under `Assets/`. Conversion moves its contents and `.meta` files. Editor folders are separated from runtime assets. Review hardcoded paths and assembly references. Disable generation if you have existing assembly definitions.

## Initialize repository

Initialization updates the template’s default company and product names from the author and display name. The Windows package name and description use the package ID and description. The preview lists the new values. Customized fields stay unchanged.

In a copy of this template, enter your GitHub owner/repository and theme color. Review the release workflow, Git rules, listing, changelog and five language versions of the README and guide. Only listed files are replaced.

Choose one of nine schemes under **Theme scheme**. The default is **Tonal Spot**. The five READMEs include a release badge and buttons for VPM, UnityPackage and Git. The SVGs in `docs/assets/buttons/` use the same theme as the VPM site and remain after tool removal. The badge and download link need a published release.

Before initialization, add any artwork you want to include. Use `docs/assets/icon.png` for the 84 px icon, `docs/assets/demos/<locale>/overview.svg` for a full-width title banner and `docs/assets/demos/<locale>/demo.svg` for a usage example. Replace `<locale>` with a language code such as `en-US`. Without a banner, the package name appears as the title. Missing images are omitted.

Review the changes before applying. There is no backup or Undo. After successful compilation, the removal button permanently deletes the embedded tool folder including local edits. Uncheck removal or close the window to keep it. Publish separately.

[Package Maker](../README.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/en-US/package.md)
