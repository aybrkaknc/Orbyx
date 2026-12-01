// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

/// <summary>A point in virtual screen coordinates (physical pixels).</summary>
public readonly record struct ScreenPoint(int X, int Y);
