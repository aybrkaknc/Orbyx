// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

using System.Globalization;
using Serilog;

namespace Orbyx.App.Hosting;

internal static class LoggingSetup
{
    private const int RetainedFiles = 7;

    /// <summary>Local file log only. No telemetry. Never log window titles.</summary>
    public static ILogger CreateLogger()
    {
        string folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Orbyx",
            "logs");

        return new LoggerConfiguration()
            .MinimumLevel.Information()
            .WriteTo.File(
                Path.Combine(folder, "orbyx-.log"),
                formatProvider: CultureInfo.InvariantCulture,
                rollingInterval: RollingInterval.Day,
                retainedFileCountLimit: RetainedFiles)
            .CreateLogger();
    }
}
