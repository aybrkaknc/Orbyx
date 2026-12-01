# M1 spike: removing native secondary taskbars

[Türkçe](m1-taskbar-spike.tr.md)

Status: not run yet. It changes a system setting, so it needs explicit approval and a machine with two or more monitors.

## Questions

1. Does setting `HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced\MMTaskbarEnabled = 0` apply live (after `WM_SETTINGCHANGE`), or does Explorer need a restart?
2. After the setting is applied, do native secondary taskbars stay away when apps open, notifications fire, or displays change?
3. Can a WinUI 3 window be registered as an app bar (`SHAppBarMessage`: `ABM_NEW`, `ABM_QUERYPOS`, `ABM_SETPOS`) on a secondary monitor and reserve the work area?
4. Can a per-user logon scheduled task be created without administrator rights? If not, fall back to the `HKCU\...\Run` key.
5. Is Windows App SDK 2.7 with .NET 10 stable for an unpackaged, self-contained app? (The scaffold builds and starts. Longer testing is still needed.)

## Method

Run the spike code from a temporary `Orbyx.Spikes` project. Record the original value before any change and restore it at the end. Write the results here, move proven code into `Orbyx.Platform`, then delete the spike project.

## Fallback

If question 1 or 2 fails: restart Explorer once at install, as the plan allows. If that also fails, hide the native taskbar window instead, accepting a weaker seamless guarantee.

## Results

_To be filled in after the spike._
