// SPDX-License-Identifier: MIT OR Apache-2.0
using System;
using UnityEditor;
using UnityEngine;

namespace VRCLearn.PackageMaker
{
    internal static class MakerText
    {
        private const string Preference = "VRCLearn.PackageMaker.Language";
        private static readonly string[] Codes = { "en-US", "ja-JP", "ko-KR", "zh-CN", "zh-TW" };
        internal static readonly string[] Names = { "English", "日本語", "한국어", "简体中文", "繁體中文" };

        private static int SystemIndex()
        {
            switch (Application.systemLanguage)
            {
                case SystemLanguage.Japanese: return 1;
                case SystemLanguage.Korean: return 2;
                case SystemLanguage.Chinese:
                case SystemLanguage.ChineseSimplified: return 3;
                case SystemLanguage.ChineseTraditional: return 4;
                default: return 0;
            }
        }

        internal static int Selected = Array.IndexOf(Codes, EditorPrefs.GetString(Preference, ""));
        internal static int Language
        {
            get => Selected < 0 ? SystemIndex() : Selected;
            set
            {
                EditorPrefs.SetString(Preference, Codes[value]);
                Selected = value;
            }
        }

        private static string Pick(string en, string ja, string ko, string cn, string tw)
        {
            switch (Language)
            {
                case 1: return ja;
                case 2: return ko;
                case 3: return cn;
                case 4: return tw;
                default: return en;
            }
        }

        internal static string CreatePackage => Pick(
            "Create package",
            "パッケージ作成",
            "패키지 만들기",
            "创建软件包",
            "建立套件");

        internal static string ConvertAssets => Pick(
            "Convert assets",
            "アセット変換",
            "에셋 변환",
            "转换资源",
            "轉換資源");

        internal static string SourceFolder => Pick(
            "Source folder",
            "元のフォルダー",
            "원본 폴더",
            "源文件夹",
            "來源資料夾");

        internal static string MoveNotice => Pick(
            "Moves the Selected Assets folder and its metadata into Packages. Editor folders are separated automatically.",
            "選択した Assets 配下のフォルダーをメタデータごと Packages に移動し、Editor フォルダーを分離します。",
            "선택한 Assets 폴더와 메타데이터를 Packages로 이동하고 Editor 폴더를 자동으로 분리합니다.",
            "将选中的 Assets 子目录及其元数据移入 Packages，自动分离 Editor 目录。",
            "將選取的 Assets 子資料夾及中繼資料移至 Packages，並自動分離 Editor 資料夾。");

        internal static string PackageId => Pick(
            "Package ID",
            "パッケージ ID",
            "패키지 ID",
            "包 ID",
            "套件 ID");

        internal static string DisplayName => Pick(
            "Display name",
            "表示名",
            "표시 이름",
            "显示名称",
            "顯示名稱");

        internal static string Description => Pick(
            "Description",
            "説明",
            "설명",
            "简介",
            "簡介");

        internal static string Version => Pick(
            "Package version",
            "バージョン",
            "패키지 버전",
            "包版本",
            "套件版本");

        internal static string Author => Pick(
            "Author",
            "作者",
            "작성자",
            "作者",
            "作者");

        internal static string Email => Pick(
            "Public email",
            "公開メールアドレス",
            "공개 이메일",
            "公开邮箱",
            "公開電子郵件");

        internal static string Layout => Pick(
            "Package layout",
            "パッケージ構成",
            "패키지 구조",
            "目录结构",
            "目錄結構");

        internal static string Assemblies => Pick(
            "Generate asmdefs",
            "アセンブリ定義を生成",
            "어셈블리 정의 생성",
            "生成程序集定义",
            "產生組件定義");

        internal static string Initialize => Pick(
            "Initialize repository",
            "リポジトリを初期化",
            "저장소 초기화",
            "初始化仓库",
            "初始化儲存庫");

        internal static string Repository => Pick(
            "GitHub owner/repo",
            "GitHub 所有者/リポジトリ",
            "GitHub 소유자/저장소",
            "GitHub 所有者/仓库",
            "GitHub 擁有者/儲存庫");

        internal static string ReadmeLayoutLabel => Pick(
            "README layout", "README レイアウト", "README 레이아웃", "README 布局", "README 版面配置");

        internal static string[] ReadmeLayoutNames => new[] {
            Pick("Title and banner", "タイトルとバナー", "제목과 배너", "标题＋横幅", "標題＋橫幅"),
            Pick("Title only", "タイトルのみ", "제목만", "仅标题", "僅標題"),
            Pick("Banner only", "バナーのみ", "배너만", "仅横幅", "僅橫幅")
        };

        internal static string Scheme => Pick(
            "Theme scheme",
            "配色方式",
            "색 구성표",
            "配色方案",
            "配色方案");

        internal static string Color => Pick(
            "Theme color",
            "テーマカラー",
            "테마 색상",
            "主题色",
            "主題色");

        internal static string Remove => Pick(
            "Remove Package Maker after setup",
            "設定後に Package Maker を削除",
            "설정 후 Package Maker 제거",
            "设置完成后移除 Package Maker",
            "設定完成後移除 Package Maker");

        internal static string Overwrite => Pick(
            "Updates default project settings and replaces the template listing, release target, Git ignore rule, changelog and five sets of documentation and button images. Review the paths before applying.",
            "プロジェクト設定の既定値を更新し、配布リスト、公開対象、Git の除外設定、変更履歴、5 言語の文書とボタン画像を置き換えます。適用前にパスを確認してください。",
            "프로젝트 설정의 기본값을 업데이트하고 목록, 배포 대상, Git 제외 규칙, 변경 기록 및 5개 언어의 문서와 버튼 이미지를 교체합니다. 적용 전에 경로를 확인하세요.",
            "将更新工程设置中的默认值，替换索引配置、发布目标、Git 忽略规则、更新日志和五语文档及按钮图片。应用前请核对路径。",
            "將更新專案設定中的預設值，取代索引設定、發佈目標、Git 忽略規則、變更紀錄及五種語言的文件與按鈕圖片。套用前請檢查路徑。");

        internal static string SelectSource => Pick(
            "Select a source folder.",
            "元のフォルダーを選択してください。",
            "원본 폴더를 선택하세요.",
            "请选择源文件夹。",
            "請選擇來源資料夾。");

        internal static string Review => Pick(
            "Review changes",
            "変更を確認",
            "변경 사항 검토",
            "检查变更",
            "檢查變更");

        internal static string Irreversible => Pick(
            "These changes cannot be undone in Unity. No backup is created.",
            "Unity では元に戻せません。バックアップは作成されません。",
            "Unity에서 되돌릴 수 없습니다. 백업이 생성되지 않습니다.",
            "无法在 Unity 中撤销这些变更。工具不会创建备份。",
            "無法在 Unity 中復原這些變更。工具不會建立備份。");

        internal static string Waiting => Pick(
            "Waiting for Unity to import the package and compile successfully. Check the Console for errors.",
            "Unity のインポートとコンパイルの完了を待っています。Console でエラーを確認してください。",
            "Unity가 패키지를 가져와 컴파일하는 중입니다. Console에서 오류를 확인하세요.",
            "正在等待 Unity 导入包并编译成功。请检查 Console 中的错误。",
            "正在等待 Unity 匯入套件並編譯成功。請檢查 Console 中的錯誤。");

        internal static string Registered => Pick(
            "Unity has registered the package. Check your changes before committing.",
            "パッケージを登録しました。コミット前に変更を確認してください。",
            "패키지가 등록되었습니다. 커밋 전에 변경 사항을 확인하세요.",
            "Unity 已注册软件包。提交前请检查变更。",
            "Unity 已註冊套件。提交前請檢查變更。");

        internal static string DeleteNotice => Pick(
            "Finish permanently deletes {0} and everything inside it. Close this window to keep the tool.",
            "完了すると {0} とその内容をすべて削除します。ツールを残すにはこのウィンドウを閉じてください。",
            "완료하면 {0} 폴더와 모든 내용이 영구 삭제됩니다. 도구를 유지하려면 창을 닫으세요.",
            "完成后会永久删除 {0} 及其中的全部内容。如需保留工具，请关闭此窗口。",
            "完成後會永久刪除 {0} 及其中的全部內容。若要保留工具，請關閉此視窗。");

        internal static string FinishRemove => Pick(
            "Finish and remove Package Maker",
            "完了して Package Maker を削除",
            "완료 후 Package Maker 제거",
            "完成并移除 Package Maker",
            "完成並移除 Package Maker");

        internal static string Finish => Pick(
            "Finish",
            "完了",
            "완료",
            "完成",
            "完成");

        internal static string Back => Pick(
            "Back",
            "戻る",
            "뒤로",
            "返回",
            "返回");

        internal static string Apply => Pick(
            "Apply changes",
            "変更を適用",
            "변경 사항 적용",
            "应用变更",
            "套用變更");

        internal static string Changed => Pick(
            "The project changed. Review it again.",
            "プロジェクトが変更されました。再確認してください。",
            "프로젝트가 변경되었습니다. 다시 확인하세요.",
            "工程已发生变化，请重新检查。",
            "專案已變更，請重新檢查。");

        internal static string InvalidPath => Pick(
            "Invalid path",
            "無効なパス",
            "잘못된 경로",
            "路径无效",
            "路徑無效");

        internal static string Linked => Pick(
            "Linked paths are unsupported. Check",
            "リンク先は使用できません",
            "연결된 경로는 지원되지 않습니다",
            "不支持链接路径，请检查",
            "不支援連結路徑，請檢查");

        internal static string MissingPackage => Pick(
            "Expected the embedded Package Maker and the new package.",
            "埋め込みの Package Maker と新しいパッケージが必要です。",
            "내장 Package Maker와 새 패키지가 필요합니다.",
            "未找到嵌入式 Package Maker 或新包。",
            "找不到內嵌的 Package Maker 或新套件。");

        internal static string Compile => Pick(
            "Wait for a successful compilation before removing Package Maker.",
            "コンパイル成功後に Package Maker を削除してください。",
            "컴파일이 성공한 후 Package Maker를 제거하세요.",
            "请等编译成功后再移除 Package Maker。",
            "請等編譯成功後再移除 Package Maker。");

        internal static string UniqueId => Pick(
            "Use a unique lowercase package ID such as com.studio.tool.",
            "com.studio.tool のような一意の小文字 ID を指定してください。",
            "com.studio.tool 같은 고유한 소문자 ID를 입력하세요.",
            "请使用唯一的小写包 ID，例如 com.studio.tool。",
            "請使用唯一的小寫套件 ID，例如 com.studio.tool。");

        internal static string Portable => Pick(
            "Use a portable package ID.",
            "各 OS で使える ID を指定してください。",
            "운영체제에 관계없이 유효한 ID를 사용하세요.",
            "请使用跨平台有效的包 ID。",
            "請使用跨平台有效的套件 ID。");

        internal static string Exists => Pick(
            "Package already exists.",
            "パッケージは既に存在します。",
            "이미 존재하는 패키지입니다.",
            "软件包已存在。",
            "套件已存在。");

        internal static string InvalidVersion => Pick(
            "Enter a version such as 1.0.0 or 1.0.0-beta.1.",
            "1.0.0 または 1.0.0-beta.1 のようなバージョンを指定してください。",
            "1.0.0 또는 1.0.0-beta.1 형식으로 버전을 입력하세요.",
            "请输入正式版或预发布版本号，例如 1.0.0 或 1.0.0-beta.1。",
            "請輸入正式版或預發行版本號，例如 1.0.0 或 1.0.0-beta.1。");

        internal static string Identity => Pick(
            "Enter a display name, author and email.",
            "表示名、作者、メールアドレスを入力してください。",
            "표시 이름, 작성자, 이메일을 입력하세요.",
            "请填写显示名称、作者和邮箱。",
            "請填寫顯示名稱、作者及電子郵件。");

        internal static string Track => Pick(
            "Check that Git tracks the new package before committing the move.",
            "移動をコミットする前に Git の追跡対象を確認してください。",
            "커밋 전에 Git에서 새 패키지를 추적하는지 확인하세요.",
            "提交移动操作前，请确认 Git 已跟踪新包。",
            "提交移動操作前，請確認 Git 已追蹤新套件。");

        internal static string SelectLayout => Pick(
            "Select Editor or Runtime.",
            "Editor または Runtime を選択してください。",
            "Editor 또는 Runtime을 선택하세요.",
            "请选择 Editor 或 Runtime。",
            "請選擇 Editor 或 Runtime。");

        internal static string Embedded => Pick(
            "Only the embedded tool can remove itself. Uncheck removal to continue.",
            "埋め込み版のみ自動削除できます。削除のチェックを外してください。",
            "내장 도구만 자동 제거할 수 있습니다. 제거 선택을 해제하세요.",
            "仅嵌入式工具支持自移除。请取消勾选移除选项。",
            "只有內嵌工具支援自行移除。請取消勾選移除選項。");

        internal static string Delete => Pick(
            "Delete after compilation",
            "コンパイル後に削除",
            "컴파일 후 삭제",
            "编译后删除",
            "編譯後刪除");

        internal static string All => Pick(
            "(all contents)",
            "（すべての内容）",
            "(전체 내용)",
            "（全部内容）",
            "（全部內容）");

        internal static string DirectoryLabel => Pick(
            "Directory",
            "フォルダー",
            "폴더",
            "目录",
            "目錄");

        internal static string Imported => Pick(
            "Select an imported folder below Assets.",
            "Assets 内のインポート済みフォルダーを選択してください。",
            "Assets 아래에서 가져온 폴더를 선택하세요.",
            "请选择 Assets 下已导入的文件夹。",
            "請選擇 Assets 下已匯入的資料夾。");

        internal static string AssemblyConflict => Pick(
            "Existing assembly in {0}. Disable assembly generation and review references.",
            "{0} にアセンブリがあります。自動生成を無効にして参照を確認してください。",
            "{0}에 어셈블리가 있습니다. 자동 생성을 끄고 참조를 확인하세요.",
            "{0} 已有程序集，请关闭自动生成并检查引用。",
            "{0} 已有組件，請停用自動產生並檢查參照。");

        internal static string References => Pick(
            "Check assembly references in",
            "アセンブリ参照を確認",
            "어셈블리 참조 확인",
            "检查程序集引用",
            "檢查組件參照");

        internal static string Hardcoded => Pick(
            "Check hardcoded asset paths in",
            "固定のアセットパスを確認",
            "고정 에셋 경로 확인",
            "检查硬编码资源路径",
            "檢查寫死的資源路徑");

        internal static string EditorOnly => Pick(
            "Check editor-only code in",
            "エディター専用コードを確認",
            "에디터 전용 코드 확인",
            "检查编辑器专用代码",
            "檢查編輯器專用程式碼");

        internal static string ReviewReferences => Pick(
            "Review script and assembly references after moving assets. GUIDs are preserved.",
            "移動後にスクリプトとアセンブリの参照を確認してください。GUID は維持されます。",
            "이동 후 스크립트 및 어셈블리 참조를 확인하세요. GUID는 유지됩니다.",
            "移动后请检查脚本和程序集引用。GUID 会保留。",
            "移動後請檢查指令碼與組件參照。GUID 會保留。");

        internal static string Move => Pick(
            "Move",
            "移動",
            "이동",
            "移动",
            "移動");

        internal static string FileExpected => Pick(
            "Expected a file at",
            "ファイルが必要です",
            "파일이 필요합니다",
            "此处应为文件",
            "此處應為檔案");

        internal static string Replace => Pick(
            "Replace",
            "置換",
            "교체",
            "替换",
            "取代");

        internal static string Create => Pick(
            "Create",
            "作成",
            "생성",
            "创建",
            "建立");

        internal static string TargetExists => Pick(
            "Target already exists.",
            "対象は既に存在します。",
            "대상이 이미 존재합니다.",
            "目标已存在。",
            "目標已存在。");

        internal static string RepoFormat => Pick(
            "Enter the GitHub repository as owner/repository.",
            "GitHub の所有者/リポジトリを入力してください。",
            "GitHub 소유자/저장소를 입력하세요.",
            "请按所有者/仓库名填写 GitHub 仓库。",
            "請以擁有者/儲存庫名稱填寫 GitHub 儲存庫。");

        internal static string Hex => Pick(
            "Use a six-digit hex color.",
            "6 桁の 16 進カラーを指定してください。",
            "6자리 16진수 색상을 입력하세요.",
            "请输入六位十六进制颜色值。",
            "請輸入六位十六進位色碼。");

        internal static string Template => Pick(
            "Open a copy of Template-VPM-Package to initialize a repository.",
            "初期化には Template-VPM-Package のコピーを開いてください。",
            "초기화하려면 Template-VPM-Package 사본을 여세요.",
            "请打开 Template-VPM-Package 的副本来初始化仓库。",
            "請開啟 Template-VPM-Package 的副本來初始化儲存庫。");

        internal static string Workflow => Pick(
            "The release workflow must target",
            "公開ワークフローの対象に指定してください",
            "배포 워크플로 대상이어야 합니다",
            "发布工作流应指向",
            "發佈工作流程應指向");

        internal static string Ignore => Pick(
            "Missing template package rule in",
            "テンプレートのパッケージ規則がありません",
            "템플릿 패키지 규칙 누락",
            "缺少模板包规则",
            "缺少範本套件規則");
    }
}
