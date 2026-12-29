# 使用指南

[English](guide.en-US.md) · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · **简体中文** · [繁體中文](guide.zh-TW.md)

用 Unity 2022.3 或更高版本打开仓库根目录。在其他工程中可通过 VPM 安装。选择 **Tools → VRCLearn → Package Maker**。窗口默认跟随系统语言，也可以在右上角选择语言，工具会记住你的选择。

## Create package

填写包 ID、显示名称、版本号、作者和公开邮箱。选择 Editor、Runtime 或两者，可选生成程序集定义。

`package.json`、更新日志中带日期的版本标题和 Git 标签须使用相同版本号。正式版示例为 `1.0.0`，预发布版示例为 `1.0.0-beta.1`。请省略 `v` 前缀和构建元数据。预发布不会改变 GitHub 的 Latest 标记。若希望 VPM 索引仅收录正式版，在 `source.json` 中设置 `"stableOnly": true`。

## Convert assets

选择 `Assets/` 下的文件夹。工具会连同 `.meta` 一起移动资源，分离 Editor 目录。请检查硬编码路径和程序集引用。已有程序集定义时请关闭自动生成。

## Initialize repository

初始化时，工具会用作者和显示名称更新默认的公司名和产品名，并根据包 ID 和简介设置 Windows 包名和说明。预览中会列出新值。已自定义的字段保持不变。

在模板副本中填写 GitHub 所有者/仓库名和主题色。检查发布工作流、Git 忽略规则、VPM 索引配置、更新日志、五语 README 和指南。只替换清单中列出的文件。

在 **Theme scheme** 中选择配色方案，共 9 种，默认使用 **Tonal Spot**（调性点缀）。五语 README 会包含版本徽章及 VPM、UnityPackage、Git 三个按钮。按钮采用与发布页相同的配色，SVG 保存在 `docs/assets/buttons/`，移除工具后仍会保留。发布首个版本后，徽章和下载链接才会生效。

初始化仓库时，**README 布局**默认为**标题＋横幅**，包名显示在横幅上方。选择**仅标题**可隐藏横幅。如果图片已包含包名，可选择**仅横幅**。

初始化前可按需添加图片。共用的 84 像素图标放在 `docs/assets/icon.svg` 或 `docs/assets/icon.png`，各语言的通栏横幅放在 `docs/assets/banners/<locale>.svg` 或 `docs/assets/banners/<locale>.png`。两种格式同时存在时优先使用 SVG。操作演示图放在 `docs/assets/demos/<locale>/demo.svg`。将 `<locale>` 换成 `zh-CN` 等语言代码。缺少横幅的语言显示包名，缺少图标或演示图时省略对应图片。

应用前请检查变更。此操作不备份，也不能撤销。编译成功后，点击移除按钮会永久删除整个嵌入式工具目录，包括本地修改。要保留工具，请取消勾选或关闭窗口。发布需另外执行。

[Package Maker](README.zh-CN.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/zh-CN/package.md)
