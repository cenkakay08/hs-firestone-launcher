# HS-Firestone Launcher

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

**Microsoft Store'dan önerilen yöntem:**

1. [Microsoft Store sayfasına gidin](https://apps.microsoft.com/store/detail/HS-Firestone-Launcher/9N0DOCV67Q5L)
2. "Al" / "Get" butonuna tıklayarak yükleyin
3. Uygulama otomatik olarak sistem tepsinize oturur

> **Gereksinimler:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

MSIX paketi olarak dağıtıldığı için **ayıcılama imzalama (code signing) gerekmez** — Microsoft Store zaten uygulamayı imzalar ve SmartScreen uyarısı çıkmaz.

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

MSIX paketi Microsoft Store üzerinden dağıtıldığı için **otomatik olarak Microsoft tarafından imzalanır**. SmartScreen uyarısı çıkarmaz, aycılık imzalama (code signing) gerektirmez.

Tüm derleme adımları [GitHub Actions](.github/workflows/release.yml) üzerinden otomatikleştirilmiştir ve kaynak kodu tamamen açıktır.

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

