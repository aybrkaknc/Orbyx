// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using Microsoft.UI.Xaml;
using Microsoft.Windows.ApplicationModel.Resources;
using Orbyx.App.ViewModels;

namespace Orbyx.App;

public sealed partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        Title = new ResourceLoader().GetString("WindowTitle");
    }

    public MainViewModel ViewModel { get; }
}
