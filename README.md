<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher tray icon" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Languages:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Project website](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Automatic Overwolf & Firestone manager for Hearthstone on Windows** — zero config, lives in your system tray.

[![Build & Release](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)
[![Latest Release](https://img.shields.io/github/v/release/cenkakay08/hs-firestone-launcher)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** is a lightweight Windows system tray utility that automatically launches **Overwolf** and **Firestone** the moment **Hearthstone** starts, and cleanly kills all Overwolf background processes the moment Hearthstone exits — no manual intervention, no leftover RAM or CPU usage.

<p align="center">
  <img src="assets/screenshot.png" alt="HS-Firestone Launcher System Tray Flyout" />
</p>

---

## ✨ Features

| Feature | Detail |
|---|---|
| 🚀 **Auto-Launch** | Detects `Hearthstone.exe` via WMI event watcher and starts Overwolf instantly |
| ⚡ **Instant Cleanup** | Kills `Overwolf`, `OverwolfBrowser`, `OverwolfHelper` the moment Hearthstone exits |
| 🔔 **System Tray Flyout** | Borderless, rounded flyout — click tray icon to open/close |
| 🌗 **Dark & Light Mode** | Toggle anytime with the Sun/Moon button |
| 🌍 **12 Languages** | Auto-detects Windows system language; manually switchable |
| 🔁 **Run at Startup** | One-click Windows startup toggle (no admin rights required) |
| 🛡️ **Single Instance** | Named `Mutex` prevents duplicate processes |
| 📦 **No Installer** | Single `.exe`, no setup wizard, no registry bloat |

### Supported Languages
`English` · `Türkçe` · `Deutsch` · `Français` · `Español` · `Italiano` · `Português` · `Русский` · `Polski` · `日本語` · `한국어` · `中文`

---

## 📥 Download & Install

**Recommended method: Microsoft Store**

1. Visit the [Microsoft Store page](https://apps.microsoft.com/detail/9N0D0CV67Q5L)
2. Click **Get** to install the app
3. The app will automatically appear in your system tray

> **Requirements:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

Distributed as an MSIX package, so **code signing is not required** — Microsoft Store signs the application and it does not trigger a SmartScreen warning.

---

## 🖥️ Usage

| Action | How |
|---|---|
| Open settings flyout | Left or right-click the tray icon |
| Toggle auto-sync | Flip the **Auto-Sync** switch in the flyout |
| Toggle Windows startup | Flip the **Run at Startup** switch |
| Switch dark / light mode | Click the ☀️/🌙 button (top-right of flyout) |
| Change language | Click the 🌐 globe button (bottom-left of flyout) |
| Quit | Click **Quit** in the flyout |

---

## ⚙️ How It Works

```
Hearthstone.exe starts
        │
        ▼
  WMI EventWatcher fires (no polling, event-driven)
        │
        ▼
  Overwolf.exe launched (15s cooldown prevents double-launch)
        │
        ▼
  Process.Exited hook attached to Hearthstone
        │
        ▼
  Hearthstone closes → Overwolf + OverwolfBrowser + OverwolfHelper killed
```

- Uses `ManagementEventWatcher` with a WQL query — **no CPU polling**
- Overwolf path is discovered from the 32-bit Program Files directory or the Overwolf registry install path (picks newest version)
- Startup registry key: `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` — **no admin rights needed**

---

## 🔒 Security & SmartScreen

The MSIX package distributed through Microsoft Store is **automatically signed by Microsoft**. It does not trigger a SmartScreen warning and does not require separate code signing.

All build steps are automated through [GitHub Actions](.github/workflows/release.yml), and the source code is fully open source.

---

## 🏗️ Build from Source

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher

# Requires .NET 8 SDK
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

The output `out\HsFirestoneLauncher.exe` is your ready-to-run binary.

---

## 🧪 Download a Dev Build

The **PR Checks** workflow uploads a Windows build artifact retained for 14 days for pull requests targeting `dev` and direct pushes to `dev`. For a pull request, open its **Checks** tab and follow the **PR Checks** run; download `HsFirestoneLauncher-dev-<commit>` from that run's **Artifacts** section.

---

## 🤝 Contributing

Pull requests are welcome! Please branch off `dev` and open a PR targeting `dev`.

---

## 📄 License

[MIT](LICENSE) © 2026 cenkakay08

