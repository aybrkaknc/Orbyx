# Mimari

[English](architecture.md)

## Projeler

| Proje | Hedef | Rol |
| --- | --- | --- |
| `Orbyx.Core` | `net10.0` | Saf mantık, Win32 yok. Monitör modeli, kararlı kimlikler, pencere sahipliği kuralları, sonra profiller ve ayarlar. Birim testli. |
| `Orbyx.Platform` | `net10.0-windows` | CsWin32 ile Win32 çağrıları. Core arayüzlerini uygular. |
| `Orbyx.App` | `net10.0-windows` | WinUI 3 arayüz, tray, bileşim kökü (`Hosting/AppHost.cs`). Assembly adı `Orbyx`. |
| `Orbyx.Tests` | `net10.0` | Core için xUnit testleri. |

Bağımlılık yönü: `App`, `Platform` ve `Core`'u referans alır. `Platform`, `Core`'u referans alır. `Core` hiçbir şeyi referans almaz.

## Modül kuralları

- Özellik başına bir klasör (`Monitors`, sonra `Taskbar`, `Windows`, `Profiles`, `Wallpaper`, `Hardware`).
- Arayüzler Core'da, Win32 implementasyonları Platform'da, kayıtlar `AppHost` içinde.
- Dosya başına tek tip, sınıf başına tek sorumluluk.

## Ana kararlar

- **WinUI 3, unpackaged, self-contained, x64.** MSIX registry yazımlarını sanallaştırır, bu da ikincil görev çubuklarını kaldıran ayarı bozar. Dağıtım sadece GitHub Releases.
- **Kararlı monitör kimliği** monitör indeksinden değil, monitör cihaz arayüzü yolundan üretilir. İndeks monitör çıkarılıp takılınca değişir.
- **Monitör başına DPI (PerMonitorV2)** `app.manifest` ile. Her bar kendi monitör DPI'ında çizilir.
- **Kaynaklar** `.resw` dosyalarıyla (`Strings/en-US`, `Strings/tr-TR`), WinUI'nin yerel mekanizması. İkisini senkron tutun.
- **Günlükleme** `%LocalAppData%\Orbyx\logs` altında yerel Serilog dosyasıdır. Telemetri yok. Pencere başlıkları asla loglanmaz.
- **Planlanan M1 görev çubuğu**: her ikincil monitörde bir app bar penceresi (`SHAppBarMessage`), yerel ikincil görev çubukları `MMTaskbarEnabled` ayarıyla kaldırılır, Orbyx ölürse ayarı geri yazan bir watchdog süreci. [Spike planına](spikes/m1-taskbar-spike.tr.md) bakın.
