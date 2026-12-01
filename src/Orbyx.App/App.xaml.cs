// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.UI.Xaml;
using Orbyx.App.Hosting;

namespace Orbyx.App;

public partial class App : Application
{
    private readonly IHost _host;
    private Window? _window;

    public App()
    {
        InitializeComponent();
        _host = AppHost.Create();
    }

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = _host.Services.GetRequiredService<MainWindow>();
        _window.Activate();
    }
}
