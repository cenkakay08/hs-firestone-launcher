<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher 系统托盘图标" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **语言：** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 项目网站](https://cenkakay08.github.io/hs-firestone-launcher/)

> **适用于 Windows 的 Hearthstone Overwolf & Firestone 自动管理工具** — 零配置，在系统托盘中运行。

[![构建与发布](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![许可证：MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![平台](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** 会在 **Hearthstone** 启动时自动启动 **Overwolf** 和 **Firestone**，并在 Hearthstone 退出时清理所有 Overwolf 后台进程。

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ 功能

| 功能 | 说明 |
|---|---|
| 🚀 **自动启动** | 通过 WMI 事件监视器检测 `Hearthstone.exe` |
| ⚡ **即时清理** | Hearthstone 退出时终止 Overwolf 进程 |
| 🔔 **系统托盘菜单** | 无边框圆角浮动菜单 |
| 🌗 **深浅色模式** | 使用太阳/月亮按钮切换 |
| 🌍 **12 种语言** | 自动检测 Windows 系统语言，支持手动切换 |
| 🔁 **开机启动** | 一键切换 Windows 启动选项 |
| 🛡️ **单实例运行** | 使用命名 `Mutex` 防止重复启动 |
| 📦 **无需安装程序** | 单个 `.exe`，无需设置向导 |

## 📥 下载

推荐方式：[Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L)，点击 **获取**。

> **系统要求:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ 从源码构建

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 参与贡献

欢迎参与贡献。请从 `dev` 创建分支，并向 `dev` 提交更改请求（PR）。

## 📄 许可证

[MIT](LICENSE) © 2026 cenkakay08
