// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Orbyx.App.ViewModels;
using Orbyx.Core.Monitors;
using Orbyx.Platform.Monitors;
using Serilog;

namespace Orbyx.App.Hosting;

/// <summary>Composition root. Each feature module registers its services here.</summary>
internal static class AppHost
{
    public static IHost Create()
    {
        HostApplicationBuilder builder = Host.CreateApplicationBuilder();

        builder.Logging.ClearProviders();
        builder.Logging.AddSerilog(LoggingSetup.CreateLogger(), dispose: true);

        builder.Services.AddSingleton<IMonitorService, Win32MonitorService>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainWindow>();

        return builder.Build();
    }
}
