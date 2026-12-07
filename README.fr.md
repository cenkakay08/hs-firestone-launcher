<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher : icône de la zone de notification" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Langues :** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Site du projet](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Gestionnaire automatique d'Overwolf et Firestone pour Hearthstone sous Windows** — aucune configuration, fonctionne depuis la zone de notification.

[![Compilation et publication](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Licence : MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Plateforme](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** lance automatiquement **Overwolf** et **Firestone** au démarrage de **Hearthstone**, puis termine proprement tous les processus en arrière-plan d'Overwolf à la fermeture de Hearthstone.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ Fonctionnalités

| Fonctionnalité | Détail |
|---|---|
| 🚀 **Lancement automatique** | Détecte `Hearthstone.exe` via WMI |
| ⚡ **Nettoyage instantané** | Termine les processus Overwolf à la fermeture de Hearthstone |
| 🔔 **Menu de la zone de notification** | Menu arrondi et sans bordure |
| 🌗 **Thèmes clair et sombre** | Basculer avec le bouton Soleil/Lune |
| 🌍 **12 langues** | Détection automatique de Windows et changement manuel |
| 🔁 **Lancer au démarrage** | Activation en un clic |
| 🛡️ **Instance unique** | Empêche les doublons avec un `Mutex` nommé |
| 📦 **Sans installateur** | Un seul `.exe`, aucune configuration supplémentaire |

## 📥 Téléchargement

Utilisez de préférence le [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L), puis cliquez sur **Obtenir**.

> **Prérequis :** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Compiler depuis les sources

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Contribution

Les contributions sont les bienvenues. Créez une branche à partir de `dev`, puis ouvrez une demande de fusion (PR) vers `dev`.

## 📄 Licence

[MIT](LICENSE) © 2026 cenkakay08
