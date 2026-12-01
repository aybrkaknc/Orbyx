// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Orbyx.Core.Monitors;

namespace Orbyx.App.ViewModels;

public sealed class MonitorItem(MonitorInfo monitor)
{
    private const double BaseDpi = 96.0;

    public string DeviceName { get; } = monitor.DeviceName;

    public bool IsPrimary { get; } = monitor.IsPrimary;

    public string Details { get; } =
        $"{monitor.Bounds.Width} x {monitor.Bounds.Height}  |  " +
        $"{Math.Round(monitor.Dpi / BaseDpi * 100)}%  |  " +
        $"({monitor.Bounds.Left}, {monitor.Bounds.Top})";
}
