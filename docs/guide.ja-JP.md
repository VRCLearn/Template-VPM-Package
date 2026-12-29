# 使い方

[English](guide.en-US.md) · **日本語** · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Unity 2022.3 以降でリポジトリのルートを開きます。別のプロジェクトでは VPM からインストールし、**Tools → VRCLearn → Package Maker** を開きます。初期表示はシステムの言語です。ウィンドウの言語メニューで選んだ言語は保存されます。

## Create package

パッケージ ID、表示名、バージョン、作者名、公開用メールアドレスを入力します。Editor と Runtime は両方選べます。アセンブリ定義の生成は任意です。

`package.json`、変更履歴の日付付き見出し、Git タグには同じバージョンを指定します。安定版は `1.0.0`、プレリリースは `1.0.0-beta.1` の形式で、先頭の `v` とビルドメタデータは省きます。プレリリースは GitHub の Latest を変更しません。VPM インデックスを安定版のみにするには `source.json` で `"stableOnly": true` を設定します。

## Convert assets

`Assets/` 内のフォルダーを選択します。ファイルを `.meta` と一緒に移動し、Editor フォルダーを分離します。固定パスと参照を確認し、既存のアセンブリ定義がある場合は生成をオフにしてください。

## Initialize repository

初期化時に、会社名と製品名の既定値を作者名と表示名に更新します。Windows のパッケージ名と説明にはパッケージ ID と説明を使用します。変更後の値はプレビューで確認できます。設定済みの独自の値は保持されます。

テンプレートのコピーで GitHub の所有者名/リポジトリ名とテーマカラーを入力します。公開ワークフロー、Git の除外設定、配布リスト、変更履歴、5 言語の README とガイドを確認します。一覧のファイルだけが置き換わります。

**Theme scheme** で 9 種類の配色から選びます。既定は **Tonal Spot** です。5 言語の README にバージョンバッジと VPM、UnityPackage、Git のボタンが追加されます。配布サイトと同じ配色の SVG は `docs/assets/buttons/` に保存され、ツールを削除しても残ります。バッジとダウンロードリンクはリリース公開後に利用できます。

リポジトリの初期化時に **README レイアウト** を選べます。既定の **タイトルとバナー** ではバナーの上にパッケージ名が表示されます。バナーを隠すには **タイトルのみ**、画像に名前が入っている場合は **バナーのみ** を選びます。

初期化前に必要な画像を配置します。共通の 84 px アイコンは `docs/assets/icon.svg` または `docs/assets/icon.png`、全幅のバナーは `docs/assets/banners/<locale>.svg` または `docs/assets/banners/<locale>.png` に置きます。両方の形式がある場合は SVG が優先されます。使用例は `docs/assets/demos/<locale>/demo.svg` に置きます。`<locale>` は `ja-JP` などの言語コードに置き換えてください。バナーのない言語ではパッケージ名が表示され、アイコンと使用例は存在する場合のみ表示されます。

適用前に変更を確認してください。バックアップや取り消しはありません。コンパイル後に削除ボタンを押すと、ローカルの変更を含めてツールのフォルダーが削除されます。残す場合はチェックを外すか、ウィンドウを閉じます。公開は別途行います。

[Package Maker](README.ja-JP.md) · [VPM Template Docs](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/ja-JP/package.md)
