<a id="readme-top"></a>

[![Contributors][contributors-shield]][contributors-url]
[![Forks][forks-shield]][forks-url]
[![Stargazers][stars-shield]][stars-url]
[![Issues][issues-shield]][issues-url]
[![GPL-3.0 License][license-shield]][license-url]

<br />
<div align="center">
  <a href="https://github.com/aybrkaknc/Orbyx">
    <img src="assets/logo.png" alt="Orbyx logo" width="80" height="80">
  </a>

  <h3 align="center">Orbyx</h3>

  <p align="center">
    Multi-monitor management for Windows. Every monitor works like its own screen.
    <br />
    <a href="README.tr.md"><strong>Türkçe README »</strong></a>
    <br />
    <br />
    <a href="https://github.com/aybrkaknc/Orbyx/issues/new?template=bug_report.md">Report Bug</a>
    &middot;
    <a href="https://github.com/aybrkaknc/Orbyx/issues/new?template=feature_request.md">Request Feature</a>
  </p>
</div>

<details>
  <summary>Table of Contents</summary>
  <ol>
    <li>
      <a href="#about-the-project">About The Project</a>
      <ul>
        <li><a href="#built-with">Built With</a></li>
      </ul>
    </li>
    <li>
      <a href="#getting-started">Getting Started</a>
      <ul>
        <li><a href="#prerequisites">Prerequisites</a></li>
        <li><a href="#build-from-source">Build from source</a></li>
      </ul>
    </li>
    <li><a href="#usage">Usage</a></li>
    <li><a href="#roadmap">Roadmap</a></li>
    <li><a href="#known-limitations">Known limitations</a></li>
    <li><a href="#recovery">Recovery</a></li>
    <li><a href="#contributing">Contributing</a></li>
    <li><a href="#license">License</a></li>
    <li><a href="#contact">Contact</a></li>
    <li><a href="#acknowledgments">Acknowledgments</a></li>
  </ol>
</details>

## About The Project

Orbyx is an open source multi-monitor manager for Windows 10 and 11, inspired by tools like DisplayFusion.

The first milestone gives every secondary monitor its own taskbar and its own tray area, so a monitor behaves like an independent screen:

* A taskbar per monitor that lists only the windows on that monitor
* Pinned apps, clock, thumbnail previews, and Orbyx tray icons on each bar
* Seamless: the native taskbar on secondary monitors is removed, it does not flash back when an app opens

Later milestones add window management, monitor profiles, per-monitor wallpapers, and hardware control (DDC/CI). See the [roadmap](ROADMAP.md).

> Status: early development. Nothing is released yet. The current build only lists the connected monitors.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

### Built With

* [WinUI 3 / Windows App SDK](https://learn.microsoft.com/windows/apps/windows-app-sdk/)
* [.NET 10](https://dotnet.microsoft.com/)
* [CsWin32](https://github.com/microsoft/CsWin32)
* [CommunityToolkit.Mvvm](https://github.com/CommunityToolkit/dotnet)
* [Serilog](https://serilog.net/)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Getting Started

### Prerequisites

* Windows 10 22H2 or Windows 11 (x64)
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Build from source

1. Clone the repo
   ```sh
   git clone https://github.com/aybrkaknc/Orbyx.git
   ```
2. Build
   ```sh
   dotnet build Orbyx.slnx
   ```
3. Run the tests
   ```sh
   dotnet test Orbyx.slnx
   ```
4. Run the app
   ```sh
   dotnet run --project src/Orbyx.App
   ```

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Usage

Releases will be published on [GitHub Releases](https://github.com/aybrkaknc/Orbyx/releases) as a simple installer and a portable zip. Builds are not code signed, so Windows SmartScreen may show a warning.

Logs are written to `%LocalAppData%\Orbyx\logs`. Orbyx has no telemetry. The only network request planned is an update check against GitHub Releases, which can be turned off.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Roadmap

- [x] Project scaffold, monitor discovery, unit tests
- [ ] M1: Per-monitor taskbar and tray
- [ ] M1.5: Orbyx taskbar on the primary monitor, audio indicator
- [ ] M2: Window management
- [ ] M3: Window and monitor profiles
- [ ] M4: Per-monitor wallpaper
- [ ] M5: Hardware control (DDC/CI)

See [ROADMAP.md](ROADMAP.md) for details and the [open issues](https://github.com/aybrkaknc/Orbyx/issues) for proposed features.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Known limitations

* In M1 the native taskbar stays on the primary monitor. When secondary taskbars are removed, Windows shows windows from all monitors on the primary taskbar. M1.5 adds an optional Orbyx bar for the primary monitor.
* Orbyx runs with normal user rights. Some actions on windows of elevated (administrator) apps can be blocked by Windows.
* Tray areas on Orbyx bars show Orbyx icons only. Icons of other apps stay on the primary taskbar.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Recovery

Once the taskbar feature ships, Orbyx will change the Windows "show taskbar on all displays" setting. If the native taskbars do not come back after Orbyx stops:

1. Run `Orbyx.exe --restore`, or use the "Orbyx - Reset taskbar" shortcut in the Start menu.
2. Or restore the setting by hand in a terminal:
   ```sh
   reg add "HKCU\Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced" /v MMTaskbarEnabled /t REG_DWORD /d 1 /f
   taskkill /f /im explorer.exe & start explorer.exe
   ```

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Contributing

Contributions are what make the open source community such an amazing place to learn, inspire, and create. Any contributions you make are **greatly appreciated**. Please read [CONTRIBUTING.md](CONTRIBUTING.md) first.

1. Fork the project
2. Create your feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a pull request

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## License

Distributed under the GPL-3.0 License. See [LICENSE](LICENSE) for more information.

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Contact

aybrkaknc - [github.com/aybrkaknc](https://github.com/aybrkaknc)

Project Link: [https://github.com/aybrkaknc/Orbyx](https://github.com/aybrkaknc/Orbyx)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

## Acknowledgments

* [Best-README-Template](https://github.com/aybrkaknc/Best-README-Template)
* [DisplayFusion](https://www.displayfusion.com/) for the inspiration
* [Img Shields](https://shields.io)

<p align="right">(<a href="#readme-top">back to top</a>)</p>

[contributors-shield]: https://img.shields.io/github/contributors/aybrkaknc/Orbyx.svg?style=for-the-badge
[contributors-url]: https://github.com/aybrkaknc/Orbyx/graphs/contributors
[forks-shield]: https://img.shields.io/github/forks/aybrkaknc/Orbyx.svg?style=for-the-badge
[forks-url]: https://github.com/aybrkaknc/Orbyx/network/members
[stars-shield]: https://img.shields.io/github/stars/aybrkaknc/Orbyx.svg?style=for-the-badge
[stars-url]: https://github.com/aybrkaknc/Orbyx/stargazers
[issues-shield]: https://img.shields.io/github/issues/aybrkaknc/Orbyx.svg?style=for-the-badge
[issues-url]: https://github.com/aybrkaknc/Orbyx/issues
[license-shield]: https://img.shields.io/github/license/aybrkaknc/Orbyx.svg?style=for-the-badge
[license-url]: https://github.com/aybrkaknc/Orbyx/blob/main/LICENSE
