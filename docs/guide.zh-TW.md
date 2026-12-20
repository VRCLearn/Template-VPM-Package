# 驗證範例套件

[English](guide.en-US.md) · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · **繁體中文**

使用 Unity 2022.3 或更新版本開啟儲存庫根目錄。編譯完成後，選擇 **Tools → VRCLearn → Package Example**，確認對話框顯示目前的 Unity 版本。

若找不到選單，請檢查 Console 中的編譯錯誤，並確認 Package Manager 的 **In Project** 清單中有 **VRCLearn Package Example**。

## 開發專案的 VPM 相依套件

[專案資訊清單](../Packages/vpm-manifest.json)一開始沒有相依套件。範例未預裝 VRChat SDK、Bootstrap 或 Resolver。加入 VPM 相依套件後，其他開發者複製儲存庫時，可先用 ALCOMD 或 VCC 還原相依套件，再開啟 Unity。

## 要修改的檔案

- 編輯[選單指令](../Packages/com.vrclearn.example/Editor/PackageExample.cs)中的對話框內容。儲存並等候 Unity 重新編譯，再次執行指令。
- 在[資訊清單](../Packages/com.vrclearn.example/package.json)中設定套件名稱、顯示名稱及版本號碼。套件資料夾名稱應與套件 ID 一致。
- 重新命名套件時，請一併替換 [`Packages/.gitignore`](../Packages/.gitignore) 與 [`.github/workflows/release-package.yml`](../.github/workflows/release-package.yml) 的 `package` 參數中的 `com.vrclearn.example`。前者讓 Git 納入套件原始碼，後者指定要發布的套件。
- 在 [source.json](../source.json) 中設定目錄網址和 GitHub 儲存庫。目錄會讀取 `githubRepos` 中各儲存庫的公開發行版本。
- 為即將發布的版本更新[變更紀錄](../CHANGELOG.md)。

儲存庫指南及圖片放在 `docs/`。需隨 ZIP 散布的文件放在內嵌套件的 `Documentation~/`。供手動匯入的 UnityPackage 不包含以 `~` 結尾的目錄。

[套件發布指南](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/zh-TW/package.md)
