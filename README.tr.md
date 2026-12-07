<p align="center"><img src="assets/tray-icon.png" alt="HS-Firestone Launcher sistem tepsisi simgesi" width="96" /></p>
<h1 align="center" id="hs-firestone-launcher">HS-Firestone Launcher</h1>

> **Diller:** [English](README.md) · [Türkçe](README.tr.md) · [Deutsch](README.de.md) · [Français](README.fr.md) · [Español](README.es.md) · [Italiano](README.it.md) · [Português](README.pt.md) · [Русский](README.ru.md) · [Polski](README.pl.md) · [日本語](README.ja.md) · [한국어](README.ko.md) · [中文](README.zh.md)
> [🌐 Proje web sitesi](https://cenkakay08.github.io/hs-firestone-launcher/)

> **Windows üzerinde Hearthstone için otomatik Overwolf ve Firestone yöneticisi** — sıfır yapılandırma, sistem tepsisinde çalışır.

[![Derleme ve Yayın](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml/badge.svg)](https://github.com/cenkakay08/hs-firestone-launcher/actions/workflows/release.yml)
[![Lisans: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![İşletim Sistemi](https://img.shields.io/badge/platform-Windows%2010%2F11-informational)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)
[![Latest Release](https://img.shields.io/github/v/release/cenkakay08/hs-firestone-launcher)](https://github.com/cenkakay08/hs-firestone-launcher/releases/latest)

**HS-Firestone Launcher**, Hearthstone başladığında **Overwolf** ve **Firestone** uygulamalarını otomatik olarak başlatan, Hearthstone kapandığında ise tüm Overwolf arka plan işlemlerini temiz şekilde sonlandıran hafif bir Windows sistem tepsisi aracıdır.

<p align="center">
  <img src="assets/screenshot.png" alt="HS-Firestone Launcher Sistem Tepsisi Menüsü" />
</p>

## ✨ Özellikler

| Özellik | Ayrıntı |
|---|---|
| 🚀 **Otomatik Başlatma** | WMI olay izleyicisi ile `Hearthstone.exe` süreçlerini algılar ve Overwolf'u başlatır |
| ⚡ **Anında Temizleme** | Hearthstone kapandığında Overwolf süreçlerini sonlandırır |
| 🔔 **Sistem Tepsisi Menüsü** | Kenarlıksız, yuvarlatılmış menü |
| 🌗 **Karanlık ve Aydınlık Tema** | Güneş/Ay düğmesiyle tema değiştirir |
| 🌍 **12 Dil** | Windows sistem dilini algılar ve manuel değiştirmeye izin verir |
| 🔁 **Windows ile Başlatma** | Tek dokunuşla başlangıç ayarı |
| 🛡️ **Tek Örnek** | Adlandırılmış `Mutex` ile ikinci çalıştırmayı engeller |
| 📦 **Kurulum Gerektirmez** | Tek `.exe`, kurulum sihirbazı veya kayıt defteri şişkinliği yok |

## 📥 İndirme ve Kurulum

**Önerilen yöntem: Microsoft Store**

1. [Microsoft Store sayfasını](https://apps.microsoft.com/detail/9N0D0CV67Q5L) açın
2. Uygulamayı yüklemek için **Al** düğmesine tıklayın
3. Uygulama otomatik olarak sistem tepsisine yerleşir

> **Gereksinimler:** Windows 10 / 11 · [Hearthstone](https://hearthstone.blizzard.com/) · [Overwolf](https://www.overwolf.com/) + [Firestone](https://www.firestoneapp.gg/)

## 🖥️ Kullanım

| İşlem | Nasıl yapılır |
|---|---|
| Ayarlar menüsünü aç | Tepsi simgesine sol veya sağ tıklayın |
| Otomatik senkronizasyon | Menüdeki **Otomatik Senkronizasyon** anahtarını çevirin |
| Windows başlangıcı | Menüdeki **Windows Başlangıcında Çalıştır** anahtarını çevirin |
| Tema değiştir | Sağ üstteki ☀️/🌙 düğmesini kullanın |
| Dil değiştir | Sol alttaki 🌐 küre düğmesini kullanın |
| Çıkış | Menüden **Kapat** düğmesini seçin |

## ⚙️ Nasıl Çalışır

```text
Hearthstone.exe başlar
        │
        ▼
WMI olay izleyicisi tetiklenir
        │
        ▼
Overwolf.exe başlatılır
        │
        ▼
Hearthstone kapatılır
        │
        ▼
Overwolf işlemleri sonlandırılır
```

## 🏗️ Kaynak Koddan Derleme

```bash
git clone https://github.com/cenkakay08/hs-firestone-launcher.git
cd hs-firestone-launcher

# .NET 8 SDK gereklidir
dotnet publish HsFirestoneLauncher\HsFirestoneLauncher.csproj --configuration Release --runtime win-x64 --output out
```

## 🤝 Katkıda Bulunma

Katkılarınızı bekliyoruz. Lütfen `dev` dalından yeni bir dal oluşturup değişikliklerinizi `dev` hedefli birleştirme isteği (PR) olarak gönderin.

## 📄 Lisans

[MIT](LICENSE) © 2026 cenkakay08
