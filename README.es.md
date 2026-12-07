<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher: icono de la bandeja del sistema" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Idiomas:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Sitio web del proyecto](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Gestor automático de Overwolf y Firestone para Hearthstone en Windows** — sin configuración, ejecutándose en la bandeja del sistema.

[![Compilación y publicación](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Licencia: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Plataforma](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher** inicia automáticamente **Overwolf** y **Firestone** cuando comienza **Hearthstone**, y finaliza todos los procesos de Overwolf al cerrarse Hearthstone.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ Funciones

| Función | Detalle |
|---|---|
| 🚀 **Inicio automático** | Detecta `Hearthstone.exe` mediante un observador de eventos WMI |
| ⚡ **Cierre instantáneo** | Finaliza los procesos de Overwolf al cerrar Hearthstone |
| 🔔 **Menú de bandeja** | Menú redondeado y sin bordes |
| 🌗 **Modo claro y oscuro** | Cambiar con el botón Sol/Luna |
| 🌍 **12 idiomas** | Detecta Windows y permite cambiar manualmente |
| 🔁 **Ejecutar al iniciar Windows** | Activación con un solo clic |
| 🛡️ **Instancia única** | Impide duplicados mediante un `Mutex` nombrado |
| 📦 **Sin instalador** | Un único `.exe`, sin asistente ni configuración adicional |

## 📥 Descarga

Método recomendado: [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L). Haga clic en **Obtener**.

> **Requisitos:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Compilar desde el código fuente

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Contribuir

Se aceptan contribuciones. Cree una rama desde `dev` y envíe una solicitud de incorporación (PR) dirigida a `dev`.

## 📄 Licencia

[MIT](LICENSE) © 2026 cenkakay08
