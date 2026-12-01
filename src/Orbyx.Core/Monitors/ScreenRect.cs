// Orbyx - multi-monitor manager for Windows
// Copyright (C) 2026 aybrkaknc
// SPDX-License-Identifier: GPL-3.0-or-later

namespace Orbyx.Core.Monitors;

/// <summary>A rectangle in virtual screen coordinates. Right and Bottom are exclusive.</summary>
public readonly record struct ScreenRect(int Left, int Top, int Right, int Bottom)
{
    public int Width => Right - Left;

    public int Height => Bottom - Top;

    public bool Contains(ScreenPoint point) =>
        point.X >= Left && point.X < Right && point.Y >= Top && point.Y < Bottom;

    /// <summary>Squared distance from the point to the nearest edge. Zero when the point is inside.</summary>
    public long DistanceSquaredTo(ScreenPoint point)
    {
        long dx = Math.Max(Math.Max(Left - point.X, 0), point.X - (Right - 1));
        long dy = Math.Max(Math.Max(Top - point.Y, 0), point.Y - (Bottom - 1));
        return (dx * dx) + (dy * dy);
    }
}
