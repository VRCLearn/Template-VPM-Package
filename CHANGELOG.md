# Changelog

## [Unreleased]

### Added

- Package Maker accepts prerelease versions such as `1.1.0-beta.1`. A matching tag publishes a GitHub prerelease and keeps Latest on the stable release.
- Projects initialized with a prerelease version link to the releases page and include prereleases in the version badge.

## [1.0.0] - 2026-12-27

### Added

- Create VPM packages and convert Unity asset folders with **Tools → VRCLearn → Package Maker**.
- Use Package Maker in English, Japanese, Korean, Simplified Chinese or Traditional Chinese. The editor remembers your language choice.
- Preview repository changes and generate publishing settings and documentation in five languages.
- Keep the warning about irreversible changes visible above the Apply changes button while scrolling through the preview.
- Generate localized README files with a version badge, VPM and UnityPackage buttons, and Git installation instructions.
- Choose a centered README layout with a title, a localized banner, or both. The default shows the title above the banner. Languages without a banner display the package name.
- Add a shared icon and localized banners in SVG or PNG. Package Maker prefers SVG when both formats exist. Place banners in `docs/assets/banners/` and usage demos in `docs/assets/demos/`.
- Choose any of the nine VPM color schemes for the website and matching light and dark README buttons. Button assets remain in the project after setup.
- Optionally remove the embedded tool after the new package compiles.

### Changed

- Preview and update default Unity project names and Windows package details during repository initialization. Preserve custom values.

### Fixed

- Register the destination package before moving C# scripts so Unity recompiles them at their new paths.
- Keep Package Maker sources available until Unity finishes recompiling after package removal.
