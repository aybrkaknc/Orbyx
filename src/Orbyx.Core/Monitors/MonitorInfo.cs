// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

/// <param name="Id">Stable identity.</param>
/// <param name="DeviceName">GDI device name, for example \\.\DISPLAY1.</param>
/// <param name="Bounds">Full monitor area in virtual screen coordinates.</param>
/// <param name="WorkArea">Area not covered by app bars such as the taskbar.</param>
/// <param name="Dpi">Effective DPI. 96 means 100 percent scaling.</param>
/// <param name="IsPrimary">True for the primary monitor.</param>
public sealed record MonitorInfo(
    MonitorId Id,
    string DeviceName,
    ScreenRect Bounds,
    ScreenRect WorkArea,
    uint Dpi,
    bool IsPrimary);
