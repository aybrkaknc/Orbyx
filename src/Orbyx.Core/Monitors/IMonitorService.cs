// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

public interface IMonitorService
{
    /// <summary>Returns the currently connected monitors.</summary>
    IReadOnlyList<MonitorInfo> GetMonitors();
}
