// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

/// <summary>Stable monitor identity. Survives re-plugging and index changes.</summary>
public readonly record struct MonitorId(string Value)
{
    public override string ToString() => Value;
}
