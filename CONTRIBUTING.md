# Contributing to Orbyx

[Türkçe](CONTRIBUTING.tr.md)

Thanks for helping. Please open an issue or a Discussion before starting a large change.

## Build and test

Requirements: Windows 10 22H2 or 11, [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0).

```sh
dotnet build Orbyx.slnx
dotnet test Orbyx.slnx
```

Warnings are errors. Fix them instead of suppressing them.

## Code rules

- Keep the code modular. Each feature lives in its own folder and talks to others through interfaces. No giant files, one type per file.
- `Orbyx.Core` has no Win32 dependency and holds the logic. `Orbyx.Platform` holds Win32 calls (CsWin32). `Orbyx.App` holds UI and composition.
- Add focused unit tests for new logic in `Orbyx.Core`.
- Code, identifiers, and code comments are in English. Comment only where the logic is unclear.
- Every source file starts with the short GPL-3.0 header used in the existing files.
- Do not log window titles or other personal data. Orbyx has no telemetry.

## Commits

Use a short imperative summary with a prefix: `Add:`, `Fix:`, `Change:`, `Remove:`, `Docs:`. One logical change per commit.

## Translations

UI strings live in `src/Orbyx.App/Strings/<language-tag>/Resources.resw`.

1. Copy `Strings/en-US/Resources.resw` to a new folder named with the language tag, for example `Strings/de-DE/`.
2. Translate the `<value>` of each entry. Keep the entry names.
3. Keep every language in sync when you add or change a string.

## Pull requests

Describe what changed and why. Mention how you tested it. Test on a multi-monitor setup when your change touches monitors or windows.
