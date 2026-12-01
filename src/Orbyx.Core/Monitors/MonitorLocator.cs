// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

public static class MonitorLocator
{
    /// <summary>
    /// Returns the monitor that contains the point, or the nearest one when the point is outside all monitors.
    /// Returns null when there are no monitors.
    /// </summary>
    public static MonitorInfo? Find(IReadOnlyList<MonitorInfo> monitors, ScreenPoint point)
    {
        MonitorInfo? nearest = null;
        long nearestDistance = long.MaxValue;

        foreach (MonitorInfo monitor in monitors)
        {
            long distance = monitor.Bounds.DistanceSquaredTo(point);
            if (distance == 0)
            {
                return monitor;
            }

            if (distance < nearestDistance)
            {
                nearest = monitor;
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    /// <summary>Returns the monitor that owns a window, decided by the window center.</summary>
    public static MonitorInfo? FindForWindow(IReadOnlyList<MonitorInfo> monitors, ScreenRect windowBounds) =>
        Find(
            monitors,
            new ScreenPoint(
                windowBounds.Left + (windowBounds.Width / 2),
                windowBounds.Top + (windowBounds.Height / 2)));
}
