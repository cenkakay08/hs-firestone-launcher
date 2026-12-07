<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher 시스템 트레이 아이콘" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **언어:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 프로젝트 웹사이트](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Windows용 Hearthstone Overwolf 및 Firestone 자동 관리자** — 설정 없이 시스템 트레이에서 실행됩니다.

[![빌드 및 배포](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![라이선스: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![플랫폼](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher**는 **Hearthstone** 시작 시 **Overwolf**와 **Firestone**을 자동 실행하고, Hearthstone 종료 시 모든 Overwolf 백그라운드 프로세스를 정리합니다.

<p align="center"><img src="assets/screenshot.png" alt="HS-Firestone Launcher" /></p>

## ✨ 기능

| 기능 | 설명 |
|---|---|
| 🚀 **자동 실행** | WMI 이벤트 감시자로 `Hearthstone.exe`를 감지 |
| ⚡ **즉시 정리** | Hearthstone 종료 시 Overwolf 프로세스 종료 |
| 🔔 **시스템 트레이 메뉴** | 테두리 없는 둥근 메뉴 |
| 🌗 **밝은/어두운 모드** | 태양/달 버튼으로 전환 |
| 🌍 **12개 언어** | Windows 언어 자동 감지 및 수동 변경 |
| 🔁 **Windows 시작 시 실행** | 원클릭 설정 |
| 🛡️ **단일 인스턴스** | 명명된 `Mutex`로 중복 실행 방지 |
| 📦 **설치 프로그램 불필요** | 하나의 `.exe`, 별도 설정 마법사 없음 |

## 📥 다운로드

추천 방법: [Microsoft Store](https://apps.microsoft.com/detail/9N0D0CV67Q5L)에서 **받기**를 클릭하세요.

> **필수 요구 사항:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🏗️ 소스에서 빌드

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 기여

기여를 환영합니다. `dev`에서 작업 분기를 만든 뒤 `dev`를 대상으로 변경 제안(PR)을 보내주세요.

## 📄 라이선스

[MIT](LICENSE) © 2026 cenkakay08
