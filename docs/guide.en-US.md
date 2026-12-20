# Verify the example package

**English** · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Open the repository root in Unity 2022.3 or later. Wait for the Editor to finish compiling, then choose **Tools → VRCLearn → Package Example**. A dialog should show the Unity version you are running.

If the menu item is missing, check the Console for compilation errors and confirm that **VRCLearn Package Example** appears under **In Project** in Package Manager.

## VPM project dependencies

The [project manifest](../Packages/vpm-manifest.json) starts empty. The example includes no VRChat SDK, Bootstrap or Resolver. If you add VPM dependencies, restore them with a VPM client such as ALCOMD or VCC before opening Unity.

## Where to make changes

- Edit the [menu command](../Packages/com.vrclearn.example/Editor/PackageExample.cs) to change the dialog. Save the file and run the command again after Unity recompiles.
- Set the package name, display name and version in the [package manifest](../Packages/com.vrclearn.example/package.json). Keep the embedded package folder name aligned with the package ID.
- When you rename the package, replace `com.vrclearn.example` in [`Packages/.gitignore`](../Packages/.gitignore) and in the `package` input of [`.github/workflows/release-package.yml`](../.github/workflows/release-package.yml). The first rule keeps your sources under version control. The second selects the package to publish.
- Set the catalog URL and GitHub repository in [source.json](../source.json). The catalog reads published releases from the repositories in `githubRepos`.
- Update the [changelog](../CHANGELOG.md) for the version you plan to publish.

Keep repository guides and their images in `docs/`. Put documentation that ships in the package ZIP in `Documentation~/` inside the embedded package. The manual UnityPackage importer skips folders ending in `~`.

See the [package publishing guide](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/en-US/package.md) for the release workflow.
