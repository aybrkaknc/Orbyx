# Session summary / Oturum özeti

Updated before every push. Read this first when continuing on another machine.
Her push öncesi güncellenir. Başka makinede devam ederken önce bunu okuyun.

Last updated / Son güncelleme: 2026-12-02

## State / Durum

- Scaffold done: `Orbyx.Core`, `Orbyx.Platform`, `Orbyx.App` (WinUI 3), `Orbyx.Tests`. Build has 0 warnings, 10 unit tests pass, app starts and lists monitors.
  İskelet hazır. Derleme 0 uyarı, 10 birim testi geçiyor, uygulama açılıp monitörleri listeliyor.
- Only one monitor was available while building. Multi-monitor behavior is untested.
  Geliştirme sırasında tek monitör vardı. Çok monitörlü davranış denenmedi.
- Not started: taskbar bars, tray, watchdog, installer.
  Başlanmadı: görev çubuğu barları, tray, watchdog, installer.

## Next step / Sıradaki adım

Run the M1 spike on a machine with two or more monitors: [spikes/m1-taskbar-spike.md](spikes/m1-taskbar-spike.md). It changes the `MMTaskbarEnabled` system setting, so ask the owner first and record the original value.
M1 spike'ını iki ya da daha fazla monitörlü makinede çalıştırın: [spikes/m1-taskbar-spike.tr.md](spikes/m1-taskbar-spike.tr.md). Sistem ayarını değiştirir, önce sahibine sorun ve özgün değeri kaydedin.

## Decisions / Kararlar

- Stack: WinUI 3 + C# .NET 10 LTS, Windows App SDK 2.7, CsWin32, CommunityToolkit.Mvvm, Serilog. Unpackaged, self-contained, x64. Windows 10 22H2 and 11. GPL-3.0, copyright `aybrkaknc`.
- Distribution: GitHub Releases only, Inno Setup installer plus portable zip, no code signing. Windows start through a per-user scheduled task (fallback: `HKCU\...\Run`).
- M1 goal: every secondary monitor gets its own taskbar and tray so it works like its own screen.
  - Native secondary taskbars removed with `MMTaskbarEnabled = 0` (verify live apply in the spike; one Explorer restart at first run if needed, with user consent).
  - Bar = app bar window (`SHAppBarMessage`), edge per monitor (top, bottom, left, right), fixed, Win11 look, icon-only buttons centered by default.
  - Buttons list only windows on that monitor (window center decides), group by AppUserModelID, active virtual desktop only, minimized windows included.
  - Pinned apps (Orbyx's own list), clock with calendar, thumbnail preview with peek, show desktop corner (that monitor only), bar context menu.
  - Tray area holds Orbyx icons only: Orbyx menu, quick actions, hidden icons button, notification center button. No Start button, no system icons.
  - Primary monitor keeps the native taskbar in M1 (it lists all windows, documented limitation). M1.5 adds an optional Orbyx bar there.
  - Safety: watchdog process, `Orbyx.exe --restore`, Start menu reset shortcut, restore on exit, first-run consent dialog.
  - Cases: full screen, hot-plug, lock/sleep/RDP, Explorer restart. Warn on ExplorerPatcher or StartAllBack.
- Later: M2 window management, M3 profiles, M4 wallpaper, M5 DDC/CI. See [ROADMAP.md](../ROADMAP.md).
- Quality: modular code (one type per file), Nullable and warnings as errors, xUnit for Core only, idle target under 1 percent CPU and 150 MB RAM, no telemetry, never log window titles.
- Commits: bilingual (English line, Turkish line), prefixes `Add:`/`Ekle:` etc., straight to `main`, no Claude attribution.

Short version in Turkish: Her ikincil monitöre kendi görev çubuğu ve tray alanı. Yerel ikincil görev çubukları `MMTaskbarEnabled=0` ile kaldırılır. Ana monitörde M1'de yerel görev çubuğu kalır. Watchdog, `--restore` ve ilk açılış onayı güvenlik ağıdır. Ayrıntılar yukarıdaki İngilizce listede.

## Continue on another machine / Başka makinede devam

```sh
git clone https://github.com/aybrkaknc/Orbyx.git
dotnet test Orbyx.slnx
dotnet run --project src/Orbyx.App
```

Set the repo-local git identity before committing / Commit öncesi yerel git kimliğini ayarlayın:

```sh
git config user.name "aybrkaknc"
git config user.email "86962919+aybrkaknc@users.noreply.github.com"
```
