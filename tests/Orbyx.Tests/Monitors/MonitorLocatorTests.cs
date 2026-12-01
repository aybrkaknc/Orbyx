// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Orbyx.Core.Monitors;

namespace Orbyx.Tests.Monitors;

public class MonitorLocatorTests
{
    private static readonly MonitorInfo Left = Monitor("L", new ScreenRect(0, 0, 1920, 1080), isPrimary: true);
    private static readonly MonitorInfo Right = Monitor("R", new ScreenRect(1920, 0, 3840, 1080), isPrimary: false);
    private static readonly MonitorInfo[] Both = [Left, Right];

    [Fact]
    public void Find_ReturnsMonitorContainingPoint()
    {
        Assert.Same(Right, MonitorLocator.Find(Both, new ScreenPoint(2500, 500)));
    }

    [Fact]
    public void Find_RightEdgeIsExclusive()
    {
        Assert.Same(Right, MonitorLocator.Find(Both, new ScreenPoint(1920, 10)));
        Assert.Same(Left, MonitorLocator.Find(Both, new ScreenPoint(1919, 10)));
    }

    [Fact]
    public void Find_ReturnsNearestMonitor_WhenPointOutside()
    {
        Assert.Same(Right, MonitorLocator.Find(Both, new ScreenPoint(4500, 500)));
        Assert.Same(Left, MonitorLocator.Find(Both, new ScreenPoint(-300, 2000)));
    }

    [Fact]
    public void Find_ReturnsNull_WhenNoMonitors()
    {
        Assert.Null(MonitorLocator.Find([], new ScreenPoint(0, 0)));
    }

    [Fact]
    public void FindForWindow_UsesWindowCenter()
    {
        // Window spans both monitors, center x = 2000 lies on the right monitor.
        var bounds = new ScreenRect(1000, 100, 3000, 900);

        Assert.Same(Right, MonitorLocator.FindForWindow(Both, bounds));
    }

    private static MonitorInfo Monitor(string id, ScreenRect bounds, bool isPrimary) =>
        new(new MonitorId(id), @"\\.\DISPLAY" + id, bounds, bounds, 96, isPrimary);
}
