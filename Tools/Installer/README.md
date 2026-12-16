# 可愛い座りツールの導入設定

このフォルダーには、購入者向けセットアップで使う公開設定と30言語の表示文を収録しています。

- `setup.json` に、本商品とゆにさきポーズシステムのバージョン範囲、VPM配布元を設定します。
- `bootstrap.json` に、初回のライセンス確認や導入時に表示する文を登録します。キーは日本語です。アバターを右クリックしたときのメニュー名は `Tools/Localization/product.translations.json` と揃えます。
- `generate.py` を実行すると、`source.json`、`package.json`、各言語とメニュー名の一致が確認されます。外部への通信はありません。

## 検査と生成

リポジトリのルートでPython 3.10以降を使います。

```sh
python Tools/Installer/generate.py --check
python Tools/Installer/generate.py --output ../KawaiiSitting-setup
```

生成先には、このリポジトリの外にある空のフォルダーを指定してください。初回は自動で作成されます。`config.json` はVPMの導入設定です。`bootstrap.overlay.json` の別名と翻訳は、セットアップの共通言語表に追加します。日本語の原文と英語の対応を `aliases` に、英語と各言語の対応を `translations` に収録します。

購入者向けライセンス登録プログラムと配布用ZIPは非公開の制作環境で別途作成します。導入する方は、購入したBOOTH商品のダウンロードに含まれる「可愛い座りツール.unitypackage」を使用してください。
