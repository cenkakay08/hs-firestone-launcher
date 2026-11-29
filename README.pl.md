# HS-Firestone Launcher

> **Języki:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)

> **Automatyczny menedżer Overwolf i Firestone dla Hearthstone w systemie Windows** — działa w zasobniku systemowym bez konfiguracji.

[![Build & Release](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platform](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** automatycznie uruchamia **Overwolf** i **Firestone**, gdy rozpoczyna się **Hearthstone**, a po zamknięciu gry zatrzymuje wszystkie procesy Overwolf.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>
<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher tray icon" width="96" /></p>

## ✨ Funkcje

| Funkcja | Szczegół |
|---|---|
| 🚀 **Automatyczne uruchamianie** | Wykrywa `Hearthstone.exe` przez obserwatora zdarzeń WMI |
| ⚡ **Natychmiastowe zatrzymanie** | Zamyka procesy Overwolf po wyjściu z Hearthstone |
| 🔔 **Menu w zasobniku** | Zaokrąglone menu bez obramowania |
| 🌗 **Tryb jasny i ciemny** | Przełączanie przyciskiem Słońce/Księżyc |
| 🌍 **12 języków** | Wykrywa język Windows i umożliwia ręczną zmianę |
| 🔁 **Uruchamiaj ze Windows** | Przełącznik jednym kliknięciem |
| 🛡️ **Jedna instancja** | `Mutex` zapobiega uruchomieniu duplikatów |
| 📦 **Bez instalatora** | Jeden `.exe`, bez kreatora konfiguracji |

## 📥 Pobieranie

Zalecana metoda: [Microsoft Store](https://apps.microsoft.com/store/detail/HS-Firestone-Launcher/9N0DOCV67Q5L). Kliknij **Pobierz**.

> **Wymagania:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Kompilacja ze źródeł

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Współtworzenie

Pull requesty są mile widziane. Utwórz gałąź z `dev` i otwórz PR do `dev`.

## 📄 Licencja

[MIT](LICENSE) © 2026 cenkakay08
