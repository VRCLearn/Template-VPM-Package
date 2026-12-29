# 使用指南

[English](guide.en-US.md) · [日本語](guide.ja-JP.md) · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · **繁體中文**

使用 Unity 2022.3 或更新版本開啟儲存庫根目錄。在其他專案中可透過 VPM 安裝。選擇 **Tools → VRCLearn → Package Maker**。視窗預設跟隨系統語言，也可以在右上角選擇語言，工具會記住你的選擇。

## Create package

填寫套件 ID、顯示名稱、版本號、作者和公開電子郵件。選擇 Editor、Runtime 或兩者，可選擇產生組件定義。

`package.json`、變更記錄中含日期的版本標題和 Git 標籤須使用相同版本號。正式版例如 `1.0.0`，預發行版例如 `1.0.0-beta.1`。請省略 `v` 前綴和建置中繼資料。預發行版不會變更 GitHub 的 Latest 標記。如需讓 VPM 索引僅收錄正式版，請在 `source.json` 設定 `"stableOnly": true`。

## Convert assets

選擇 `Assets/` 下的資料夾。工具會連同 `.meta` 一起移動資源，分離 Editor 目錄。請檢查寫死的路徑與組件參照。已有組件定義時請關閉自動產生功能。

## Initialize repository

初始化時，工具會以作者和顯示名稱更新預設的公司名稱和產品名稱，並依套件 ID 和簡介設定 Windows 套件名稱和說明。預覽會列出新值。已自訂的欄位維持不變。

在範本副本中填寫 GitHub 擁有者/儲存庫名稱及主題色。檢查發佈工作流程、Git 忽略規則、VPM 索引設定、更新記錄、五種語言的 README 和指南。只取代清單中列出的檔案。

在 **Theme scheme** 中選擇配色方案，共 9 種，預設使用 **Tonal Spot**（調性點綴）。五種語言的 README 都會包含版本徽章及 VPM、UnityPackage、Git 三個按鈕。按鈕採用與發佈頁相同的配色，SVG 儲存在 `docs/assets/buttons/`，移除工具後仍會保留。發佈首個版本後，徽章和下載連結才會生效。

初始化儲存庫時，**README 版面配置**預設為**標題＋橫幅**，套件名稱顯示在橫幅上方。選擇**僅標題**可隱藏橫幅。若圖片已包含套件名稱，可選擇**僅橫幅**。

初始化前可視需要加入圖片。共用的 84 像素圖示放在 `docs/assets/icon.svg` 或 `docs/assets/icon.png`，各語言的全寬橫幅放在 `docs/assets/banners/<locale>.svg` 或 `docs/assets/banners/<locale>.png`。兩種格式並存時優先使用 SVG。操作示範圖放在 `docs/assets/demos/<locale>/demo.svg`。請將 `<locale>` 換成 `zh-TW` 等語言代碼。缺少橫幅的語言會顯示套件名稱，缺少圖示或示範圖時則省略該圖片。

套用前請檢查變更。此操作不會備份，也無法復原。編譯成功後，按下移除按鈕會永久刪除整個內嵌工具目錄，包括本機修改。如要保留工具，請取消勾選或關閉視窗。發佈需另行執行。

[Package Maker](README.zh-TW.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/zh-TW/package.md)
