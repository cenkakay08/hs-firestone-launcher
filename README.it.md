<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher: icona dell'area di notifica" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Lingue:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Sito del progetto](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Gestore automatico di Overwolf e Firestone per Hearthstone su Windows** — configurazione zero, sempre nell'area di notifica.

[![Compilazione e pubblicazione](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Licenza: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Piattaforma](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** avvia automaticamente **Overwolf** e **Firestone** quando **Hearthstone** si apre e termina tutti i processi Overwolf quando Hearthstone viene chiuso.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ Funzioni

| Funzione | Dettaglio |
|---|---|
| 🚀 **Avvio automatico** | Rileva `Hearthstone.exe` tramite un osservatore eventi WMI |
| ⚡ **Pulizia immediata** | Termina i processi Overwolf alla chiusura di Hearthstone |
| 🔔 **Menu nell'area di notifica** | Pannello arrotondato e senza bordi |
| 🌗 **Tema chiaro/scuro** | Cambio tramite il pulsante Sole/Luna |
| 🌍 **12 lingue** | Rileva la lingua di Windows e consente il cambio manuale |
| 🔁 **Avvio con Windows** | Attivazione con un clic |
| 🛡️ **Istanza unica** | Impedisce più istanze con un `Mutex` nominato |
| 📦 **Nessun programma di installazione** | Un solo `.exe`, senza procedura guidata |

## 📥 Scarica e installa

Metodo consigliato: [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L). Fare clic su **Ottieni**.

> **Requisiti:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Compilazione dai sorgenti

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Contribuire

I contributi sono benvenuti. Crea un ramo da `dev` e invia una richiesta di modifica (PR) verso `dev`.

## 📄 Licenza

[MIT](LICENSE) © 2026 cenkakay08
