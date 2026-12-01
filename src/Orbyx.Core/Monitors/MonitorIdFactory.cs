// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

public static class MonitorIdFactory
{
    private const string DevicePathPrefix = @"\\?\";
    private const string InterfaceGuidMarker = "#{";

    /// <summary>
    /// Builds a stable id from the monitor device interface path.
    /// Falls back to the GDI device name (for example \\.\DISPLAY1) when the path is unavailable.
    /// </summary>
    public static MonitorId Create(string? deviceInterfacePath, string deviceName)
    {
        string stable = Normalize(deviceInterfacePath);
        return stable.Length > 0
            ? new MonitorId(stable)
            : new MonitorId("NAME:" + deviceName.Trim().ToUpperInvariant());
    }

    private static string Normalize(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        string value = path.Trim();
        if (value.StartsWith(DevicePathPrefix, StringComparison.Ordinal))
        {
            value = value[DevicePathPrefix.Length..];
        }

        int guidStart = value.LastIndexOf(InterfaceGuidMarker, StringComparison.Ordinal);
        if (guidStart >= 0)
        {
            value = value[..guidStart];
        }

        return value.ToUpperInvariant();
    }
}
