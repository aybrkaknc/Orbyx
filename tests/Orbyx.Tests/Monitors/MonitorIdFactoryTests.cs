// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Orbyx.Core.Monitors;

namespace Orbyx.Tests.Monitors;

public class MonitorIdFactoryTests
{
    private const string InterfacePath =
        @"\\?\DISPLAY#DEL40C2#5&1e2f3a4b&0&UID4357#{e6f07b5f-ee97-4a90-b076-33f57bf4eaa7}";

    [Fact]
    public void Create_StripsPrefixAndInterfaceGuid()
    {
        MonitorId id = MonitorIdFactory.Create(InterfacePath, @"\\.\DISPLAY1");

        Assert.Equal("DISPLAY#DEL40C2#5&1E2F3A4B&0&UID4357", id.Value);
    }

    [Fact]
    public void Create_IgnoresDeviceNameWhenPathExists()
    {
        MonitorId first = MonitorIdFactory.Create(InterfacePath, @"\\.\DISPLAY1");
        MonitorId second = MonitorIdFactory.Create(InterfacePath, @"\\.\DISPLAY3");

        Assert.Equal(first, second);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_FallsBackToDeviceName_WhenPathMissing(string? path)
    {
        MonitorId id = MonitorIdFactory.Create(path, @"\\.\display2");

        Assert.Equal(@"NAME:\\.\DISPLAY2", id.Value);
    }
}
