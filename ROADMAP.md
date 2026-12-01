# Roadmap

[Türkçe](ROADMAP.tr.md)

Orbyx is built in milestones. Each milestone ships as a release.

## M1: Per-monitor taskbar and tray (0.1.0)

- [x] Solution scaffold, monitor discovery, stable monitor ids, unit tests
- [ ] Spike: remove native secondary taskbars without flashing back (see [docs/spikes](docs/spikes/m1-taskbar-spike.md))
- [ ] App bar window on every secondary monitor (top, bottom, left, right)
- [ ] Window buttons: only windows on that monitor, grouping, drag between bars
- [ ] Pinned apps, clock and calendar, thumbnail preview with peek
- [ ] Orbyx tray icons, show desktop corner, bar context menu
- [ ] Crash safety: watchdog process, `--restore`, restore on exit
- [ ] Full screen, hot-plug, lock screen, sleep, remote desktop, Explorer restart
- [ ] Installer, Windows start with a scheduled task, update check

Known limitation: the native taskbar stays on the primary monitor in M1, so it lists windows from all monitors.

## M1.5

- [ ] Optional Orbyx taskbar on the primary monitor, native one hidden
- [ ] Audio indicator on window buttons
- [ ] Research: taskbar progress and badges from other apps (no public API)

## M2: Window management

- [ ] Hotkey to move a window to another monitor, DPI aware
- [ ] Snapping and custom zone layouts
- [ ] Title bar buttons
- [ ] Per-monitor Alt+Tab replacement

## M3: Profiles

- [ ] Save and restore window positions and monitor layout
- [ ] Apply a profile automatically when displays change

## M4: Wallpaper

- [ ] Image per monitor, folder slideshow, one image across all monitors

## M5: Hardware control

- [ ] External monitor brightness, contrast, input and power through DDC/CI

## Out of scope for now

Multi-monitor screensaver, logon background, remote control, reading native tray icons, touch and pen optimizations.
