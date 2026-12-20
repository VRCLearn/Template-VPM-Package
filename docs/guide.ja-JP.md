# サンプルパッケージの動作確認

[English](guide.en-US.md) · **日本語** · [한국어](guide.ko-KR.md) · [简体中文](guide.zh-CN.md) · [繁體中文](guide.zh-TW.md)

Unity 2022.3 以降でリポジトリのルートを開きます。コンパイルが終わったら **Tools → VRCLearn → Package Example** を選び、ダイアログに現在の Unity バージョンが表示されるか確認します。

メニューがない場合は、Console のコンパイルエラーと、Package Manager の **In Project** に **VRCLearn Package Example** があるかを確認します。

## 開発プロジェクトの VPM 依存関係

[プロジェクトのマニフェスト](../Packages/vpm-manifest.json)は初期状態では空です。VRChat SDK、Bootstrap、Resolver は同梱していません。VPM パッケージを追加した場合は、Unity を開く前に ALCOMD や VCC で依存関係を復元してください。

## 変更するファイル

- [メニューコマンド](../Packages/com.vrclearn.example/Editor/PackageExample.cs)でダイアログの内容を変更し、保存して再コンパイル後にコマンドを実行します。
- [マニフェスト](../Packages/com.vrclearn.example/package.json)でパッケージ名、表示名、バージョンを設定します。フォルダー名はパッケージ ID に合わせます。
- パッケージ名を変えたら、[`Packages/.gitignore`](../Packages/.gitignore) と [`.github/workflows/release-package.yml`](../.github/workflows/release-package.yml) の `package` にある `com.vrclearn.example` も置き換えます。前者は Git に含めるソース、後者は公開するパッケージを指定します。
- [source.json](../source.json) でカタログ URL と GitHub リポジトリを指定します。カタログは `githubRepos` の各リポジトリから公開済みのリリースを取得します。
- 公開予定のバージョンに合わせて[変更履歴](../CHANGELOG.md)を更新します。

リポジトリ用のガイドと画像は `docs/` に置きます。ZIP に含める資料は埋め込みパッケージ内の `Documentation~/` に置きます。手動インポート用の UnityPackage には末尾が `~` のフォルダーは含まれません。

[パッケージ公開ガイド](https://github.com/VRCLearn/VPM-Template-Docs/blob/main/ja-JP/package.md)
