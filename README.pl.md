<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher: ikona w zasobniku systemowym" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Języki:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Strona projektu](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Automatyczny menedżer Overwolf i Firestone dla Hearthstone w systemie Windows** — działa w zasobniku systemowym bez konfiguracji.

[![Budowanie i publikacja](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Licencja: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Platforma](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** automatycznie uruchamia **Overwolf** i **Firestone**, gdy rozpoczyna się **Hearthstone**, a po zamknięciu gry zatrzymuje wszystkie procesy Overwolf.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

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

Zalecana metoda: [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L). Kliknij **Pobierz**.

> **Wymagania:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Kompilacja ze źródeł

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Współtworzenie

Zapraszamy do współpracy. Utwórz gałąź z `dev` i otwórz prośbę o włączenie zmian (PR) do `dev`.

## 📄 Licencja

[MIT](LICENSE) © 2026 cenkakay08
