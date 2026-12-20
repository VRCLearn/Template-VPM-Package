# 验证示例软件包

[English](guide.en-US.md) · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · **简体中文** · [繁體中文](guide.zh-TW.md)

使用 Unity 2022.3 或更高版本打开仓库根目录。编译完成后，选择 **Tools → VRCLearn → Package Example**，确认弹窗显示当前 Unity 版本。

找不到菜单时，检查 Console 中的编译错误，并确认 Package Manager 的 **In Project** 列表中有 **VRCLearn Package Example**。

## 开发工程的 VPM 依赖

[工程清单](../Packages/vpm-manifest.json)初始不含依赖。示例未预装 VRChat SDK、Bootstrap 或 Resolver。添加 VPM 依赖后，其他开发者克隆仓库时，可先用 ALCOMD 或 VCC 恢复依赖，再打开 Unity。

## 需要修改的文件

- 编辑[菜单命令](../Packages/com.vrclearn.example/Editor/PackageExample.cs)中的弹窗内容。保存并等待 Unity 重新编译，再次执行命令。
- 在[清单文件](../Packages/com.vrclearn.example/package.json)中设置包名、显示名称和版本号。软件包文件夹名称应与包 ID 一致。
- 重命名软件包时，请同时替换 [`Packages/.gitignore`](../Packages/.gitignore) 和 [`.github/workflows/release-package.yml`](../.github/workflows/release-package.yml) 的 `package` 参数中的 `com.vrclearn.example`。前者让 Git 收录包源码，后者指定要发布的包。
- 在 [source.json](../source.json) 中设置目录地址和 GitHub 仓库。目录会读取 `githubRepos` 中各仓库的公开发行版。
- 为即将发布的版本更新[更新日志](../CHANGELOG.md)。

仓库指南和图片放在 `docs/`。需随 ZIP 分发的文档放在嵌入式软件包的 `Documentation~/`。手动导入用的 UnityPackage 不包含以 `~` 结尾的目录。

[软件包发布指南](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/zh-CN/package.md)
