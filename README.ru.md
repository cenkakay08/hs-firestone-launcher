<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher: значок в системном трее" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Языки:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Сайт проекта](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Автоматический менеджер Overwolf и Firestone для Hearthstone в Windows** — не требует настройки и работает в системном трее.

[![Сборка и выпуск](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Лицензия: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Платформа](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** автоматически запускает **Overwolf** и **Firestone**, когда запускается **Hearthstone**, и завершает фоновые процессы Overwolf при выходе из игры.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ Возможности

| Возможность | Описание |
|---|---|
| 🚀 **Автозапуск** | Обнаруживает `Hearthstone.exe` через наблюдатель событий WMI |
| ⚡ **Мгновенная очистка** | Завершает процессы Overwolf при закрытии Hearthstone |
| 🔔 **Меню в трее** | Закруглённое меню без рамки |
| 🌗 **Светлая и тёмная тема** | Переключение кнопкой Солнце/Луна |
| 🌍 **12 языков** | Автоматическое определение Windows и ручное переключение |
| 🔁 **Запуск с Windows** | Переключатель одним кликом |
| 🛡️ **Один экземпляр** | Именованный `Mutex` предотвращает дублирование |
| 📦 **Без установщика** | Один `.exe`, без мастера настройки |

## 📥 Загрузка

Рекомендуемый способ: [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L). Нажмите **Получить**.

> **Требования:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Сборка из исходников

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Участие

Будем рады вашему участию. Создайте ветку от `dev` и откройте запрос на слияние (PR) в `dev`.

## 📄 Лицензия

[MIT](LICENSE) © 2026 cenkakay08
