// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Orbyx.Core.Monitors;
using Windows.Win32;
using Windows.Win32.Foundation;
using Windows.Win32.Graphics.Gdi;
using Windows.Win32.UI.HiDpi;

namespace Orbyx.Platform.Monitors;

public sealed class Win32MonitorService : IMonitorService
{
    private const uint PrimaryFlag = 1; // MONITORINFOF_PRIMARY
    private const uint DefaultDpi = 96;

    public unsafe IReadOnlyList<MonitorInfo> GetMonitors()
    {
        var handles = new List<HMONITOR>();

        BOOL Collect(HMONITOR monitor, HDC deviceContext, RECT* clip, LPARAM data)
        {
            handles.Add(monitor);
            return true;
        }

        PInvoke.EnumDisplayMonitors(HDC.Null, null, Collect, 0);

        var result = new List<MonitorInfo>(handles.Count);
        foreach (HMONITOR handle in handles)
        {
            MonitorInfo? info = Describe(handle);
            if (info is not null)
            {
                result.Add(info);
            }
        }

        return result;
    }

    private static unsafe MonitorInfo? Describe(HMONITOR handle)
    {
        MONITORINFOEXW native = default;
        native.monitorInfo.cbSize = (uint)sizeof(MONITORINFOEXW);
        if (!PInvoke.GetMonitorInfo(handle, (MONITORINFO*)&native))
        {
            return null;
        }

        string deviceName = native.szDevice.ToString();
        MonitorId id = MonitorIdFactory.Create(GetInterfacePath(deviceName), deviceName);

        return new MonitorInfo(
            id,
            deviceName,
            ToRect(native.monitorInfo.rcMonitor),
            ToRect(native.monitorInfo.rcWork),
            GetDpi(handle),
            (native.monitorInfo.dwFlags & PrimaryFlag) != 0);
    }

    private static unsafe string? GetInterfacePath(string deviceName)
    {
        DISPLAY_DEVICEW device = default;
        device.cb = (uint)sizeof(DISPLAY_DEVICEW);

        fixed (char* name = deviceName)
        {
            if (!PInvoke.EnumDisplayDevices(new PCWSTR(name), 0, &device, PInvoke.EDD_GET_DEVICE_INTERFACE_NAME))
            {
                return null;
            }
        }

        return device.DeviceID.ToString();
    }

    private static uint GetDpi(HMONITOR handle)
    {
        HRESULT result = PInvoke.GetDpiForMonitor(handle, MONITOR_DPI_TYPE.MDT_EFFECTIVE_DPI, out uint dpiX, out _);
        return result.Succeeded && dpiX != 0 ? dpiX : DefaultDpi;
    }

    private static ScreenRect ToRect(RECT rect) => new(rect.left, rect.top, rect.right, rect.bottom);
}
