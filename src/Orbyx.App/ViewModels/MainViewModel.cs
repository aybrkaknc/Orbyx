// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.Logging;
using Orbyx.Core.Monitors;

namespace Orbyx.App.ViewModels;

public sealed partial class MainViewModel : ObservableObject
{
    public MainViewModel(IMonitorService monitorService, ILogger<MainViewModel> logger)
    {
        IReadOnlyList<MonitorInfo> monitors = monitorService.GetMonitors();
        Monitors = [.. monitors.Select(monitor => new MonitorItem(monitor))];
        LogMonitorsDetected(logger, monitors.Count);
    }

    public IReadOnlyList<MonitorItem> Monitors { get; }

    [LoggerMessage(Level = LogLevel.Information, Message = "Detected {Count} monitor(s)")]
    private static partial void LogMonitorsDetected(ILogger logger, int count);
}
