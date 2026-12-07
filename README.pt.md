<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher: ícone da área de notificação" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Idiomas:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Site do projeto](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Gerenciador automático do Overwolf e Firestone para Hearthstone no Windows** — sem configuração e sempre na bandeja do sistema.

[![Compilação e lançamento](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Licença: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![Plataforma](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

O **HS-Firestone Launcher** inicia automaticamente o **Overwolf** e o **Firestone** quando o **Hearthstone** começa e encerra todos os processos em segundo plano do Overwolf quando o Hearthstone é fechado.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ Recursos

| Recurso | Detalhe |
|---|---|
| 🚀 **Inicialização automática** | Detecta `Hearthstone.exe` com um observador de eventos WMI |
| ⚡ **Limpeza instantânea** | Encerra os processos do Overwolf ao fechar o Hearthstone |
| 🔔 **Menu da bandeja** | Painel arredondado e sem bordas |
| 🌗 **Modo claro e escuro** | Alterar com o botão Sol/Lua |
| 🌍 **12 idiomas** | Detecta o idioma do Windows e permite troca manual |
| 🔁 **Executar na inicialização** | Alternância com um clique |
| 🛡️ **Instância única** | Impede processos duplicados com um `Mutex` nomeado |
| 📦 **Sem instalador** | Um único `.exe`, sem assistente de instalação |

## 📥 Baixar e instalar

Método recomendado: [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L). Clique em **Obter**.

> **Requisitos:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ Compilar a partir do código-fonte

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Contribuição

Contribuições são bem-vindas. Crie uma ramificação a partir de `dev` e envie uma solicitação de integração (PR) para `dev`.

## 📄 Licença

[MIT](LICENSE) © 2026 cenkakay08
