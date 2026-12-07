<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher – Symbol im Infobereich" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Sprachen:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Projektwebsite](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Automatische Overwolf- und Firestone-Verwaltung für Hearthstone unter Windows** — ohne Einrichtung direkt in der Taskleiste.

[![Erstellen und veröffentlichen](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Lizenz: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Plattform](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** startet automatisch **Overwolf** und **Firestone**, sobald **Hearthstone** beginnt, und beendet alle Overwolf-Hintergrundprozesse, sobald Hearthstone beendet wird.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ Funktionen

| Funktion | Beschreibung |
|---|---|
| 🚀 **Automatisch starten** | Erkennt `Hearthstone.exe` über einen WMI-Ereigniswatcher |
| ⚡ **Sofortiges Bereinigen** | Beendet Overwolf-Prozesse beim Schließen von Hearthstone |
| 🔔 **Taskleisten-Flyout** | Randloses, abgerundetes Einstellungsmenü |
| 🌗 **Hell-/Dunkelmodus** | Wechsel mit der Sonne-/Mond-Schaltfläche |
| 🌍 **12 Sprachen** | Erkennt die Windows-Systemsprache und ist manuell umschaltbar |
| 🔁 **Mit Windows starten** | Ein-Klick-Option für den Autostart |
| 🛡️ **Einzelinstanz** | Verhindert doppelte Prozesse mit einer benannten `Mutex` |
| 📦 **Keine Installation** | Einzelne `.exe` ohne Einrichtungsassistent |

## 📥 Herunterladen und installieren

**Empfohlene Methode: Microsoft Store**

1. Öffnen Sie die [Microsoft Store-Seite](https://apps.microsoft.com/detail/9N0D0CV67Q5L)
2. Klicken Sie auf **Abrufen**
3. Die Anwendung erscheint automatisch in der Taskleiste

> **Voraussetzungen:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Aus dem Quellcode erstellen

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Mitwirken

Beiträge sind willkommen. Bitte erstellen Sie einen Zweig von `dev` und reichen Sie einen PR für `dev` ein.

## 📄 Lizenz

[MIT](LICENSE) © 2026 cenkakay08
