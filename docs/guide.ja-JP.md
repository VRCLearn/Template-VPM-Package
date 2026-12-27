# 使い方

[English](guide.en-US.md) · **日本語** · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Unity 2022.3 以降でリポジトリのルートを開きます。別のプロジェクトでは VPM からインストールし、**Tools → VRCLearn → Package Maker** を開きます。初期表示はシステムの言語です。ウィンドウの言語メニューで選んだ言語は保存されます。

## Create package

パッケージ ID、表示名、安定版のバージョン、作者名、公開用メールアドレスを入力します。Editor と Runtime は両方選べます。アセンブリ定義の生成は任意です。

## Convert assets

`Assets/` 内のフォルダーを選択します。ファイルを `.meta` と一緒に移動し、Editor フォルダーを分離します。固定パスと参照を確認し、既存のアセンブリ定義がある場合は生成をオフにしてください。

## Initialize repository

初期化時に、会社名と製品名の既定値を作者名と表示名に更新します。Windows のパッケージ名と説明にはパッケージ ID と説明を使用します。変更後の値はプレビューで確認できます。設定済みの独自の値は保持されます。

テンプレートのコピーで GitHub の所有者名/リポジトリ名とテーマカラーを入力します。公開ワークフロー、Git の除外設定、配布リスト、変更履歴、5 言語の README とガイドを確認します。一覧のファイルだけが置き換わります。

**Theme scheme** で 9 種類の配色から選びます。既定は **Tonal Spot** です。5 言語の README にバージョンバッジと VPM、UnityPackage、Git のボタンが追加されます。配布サイトと同じ配色の SVG は `docs/assets/buttons/` に保存され、ツールを削除しても残ります。バッジとダウンロードリンクはリリース公開後に利用できます。

初期化前に、必要な画像を配置します。84 px のアイコンは `docs/assets/icon.png`、全幅のタイトルバナーは `docs/assets/demos/<locale>/overview.svg`、使用例は `docs/assets/demos/<locale>/demo.svg` に置きます。`<locale>` は `ja-JP` などの言語コードに置き換えてください。バナーがない場合はパッケージ名がタイトルになり、ほかの画像も存在する場合のみ表示されます。

適用前に変更を確認してください。バックアップや取り消しはありません。コンパイル後に削除ボタンを押すと、ローカルの変更を含めてツールのフォルダーが削除されます。残す場合はチェックを外すか、ウィンドウを閉じます。公開は別途行います。

[Package Maker](README.ja-JP.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/ja-JP/package.md)
