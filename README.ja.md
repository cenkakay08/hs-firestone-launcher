<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcherのシステムトレイアイコン" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **言語:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 プロジェクトサイト](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Windows版 Hearthstone 向け Overwolf & Firestone 自動管理ツール** — 設定不要でシステムトレイから動作します。

[![ビルドとリリース](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![ライセンス: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![対応環境](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** は、**Hearthstone** の起動時に **Overwolf** と **Firestone** を自動的に起動し、Hearthstone の終了時にすべての Overwolf バックグラウンドプロセスを終了します。

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ 機能

| 機能 | 内容 |
|---|---|
| 🚀 **自動起動** | WMI イベントウォッチャーで `Hearthstone.exe` を検出 |
| ⚡ **即時クリーンアップ** | Hearthstone 終了時に Overwolf プロセスを終了 |
| 🔔 **システムトレイメニュー** | ボーダーなしの角丸メニュー |
| 🌗 **ライト／ダークモード** | 太陽/月ボタンで切り替え |
| 🌍 **12言語** | Windowsの言語を自動検出し、手動切り替えも可能 |
| 🔁 **スタートアップ起動** | ワンクリックで設定 |
| 🛡️ **シングルインスタンス** | 名前付き `Mutex` で重複起動を防止 |
| 📦 **インストーラー不要** | 単一の `.exe`、セットアップ不要 |

## 📥 ダウンロード

推奨方法：[Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L)から **入手** をクリックします。

> **必要環境:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ ソースからビルド

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 コントリビューション

貢献を歓迎します。`dev` から作業用ブランチを作成し、`dev` 宛ての変更提案（PR）を作成してください。

## 📄 ライセンス

[MIT](LICENSE) © 2026 cenkakay08
