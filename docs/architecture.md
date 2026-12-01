# Architecture

[Türkçe](architecture.tr.md)

## Projects

| Project | Target | Role |
| --- | --- | --- |
| `Orbyx.Core` | `net10.0` | Pure logic, no Win32. Monitor model, stable ids, window ownership rules, later profiles and settings. Unit tested. |
| `Orbyx.Platform` | `net10.0-windows` | Win32 calls through CsWin32. Implements Core interfaces. |
| `Orbyx.App` | `net10.0-windows` | WinUI 3 UI, tray, composition root (`Hosting/AppHost.cs`). Assembly name `Orbyx`. |
| `Orbyx.Tests` | `net10.0` | xUnit tests for Core. |

Dependency direction: `App` references `Platform` and `Core`. `Platform` references `Core`. `Core` references nothing.

## Module rules

- One folder per feature (`Monitors`, later `Taskbar`, `Windows`, `Profiles`, `Wallpaper`, `Hardware`).
- Interfaces live in Core, Win32 implementations in Platform, registration in `AppHost`.
- One type per file, one responsibility per class.

## Key decisions

- **WinUI 3, unpackaged, self-contained, x64.** MSIX virtualizes registry writes, which would break the setting that removes secondary taskbars. Distribution is GitHub Releases only.
- **Stable monitor id** comes from the monitor device interface path, not from the monitor index. Index changes when monitors are re-plugged.
- **Per-monitor DPI (PerMonitorV2)** through `app.manifest`. Each bar draws at its own monitor DPI.
- **Resources** use `.resw` files (`Strings/en-US`, `Strings/tr-TR`), the native WinUI mechanism. Keep both in sync.
- **Logging** is a local Serilog file under `%LocalAppData%\Orbyx\logs`. No telemetry. Window titles are never logged.
- **Planned M1 taskbar**: an app bar window (`SHAppBarMessage`) per secondary monitor, native secondary taskbars removed through the `MMTaskbarEnabled` setting, a watchdog process restoring the setting if Orbyx dies. See the [spike plan](spikes/m1-taskbar-spike.md).
