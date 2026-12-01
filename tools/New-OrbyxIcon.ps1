# Orbyx - multi-monitor manager for Windows
# Copyright (C) 2026 aybrkaknc
# SPDX-License-Identifier: GPL-3.0-or-later
#
# Draws the Orbyx logo with GDI+ (same geometry as assets/logo.svg) and writes
# assets/logo.png and src/Orbyx.App/Assets/Orbyx.ico.
# Usage: powershell -ExecutionPolicy Bypass -File tools/New-OrbyxIcon.ps1

Add-Type -AssemblyName System.Drawing

$root = Split-Path -Parent $PSScriptRoot
$pngPath = Join-Path $root 'assets\logo.png'
$icoPath = Join-Path $root 'src\Orbyx.App\Assets\Orbyx.ico'

function New-LogoBitmap([int] $size) {
    $bmp = New-Object System.Drawing.Bitmap($size, $size, [System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'
    $g.PixelOffsetMode = 'HighQuality'
    $g.Clear([System.Drawing.Color]::Transparent)
    $g.ScaleTransform($size / 256.0, $size / 256.0)

    # Rounded square background
    $r = 56.0
    $path = New-Object System.Drawing.Drawing2D.GraphicsPath
    $path.AddArc(0, 0, 2 * $r, 2 * $r, 180, 90)
    $path.AddArc(256 - 2 * $r, 0, 2 * $r, 2 * $r, 270, 90)
    $path.AddArc(256 - 2 * $r, 256 - 2 * $r, 2 * $r, 2 * $r, 0, 90)
    $path.AddArc(0, 256 - 2 * $r, 2 * $r, 2 * $r, 90, 90)
    $path.CloseFigure()
    $bgBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        (New-Object System.Drawing.PointF(0, 0)), (New-Object System.Drawing.PointF(256, 256)),
        [System.Drawing.ColorTranslator]::FromHtml('#0B1026'), [System.Drawing.ColorTranslator]::FromHtml('#3B1D6E'))
    $g.FillPath($bgBrush, $path)

    # Stars
    $stars = @(@(48, 52, 2.5, 230), @(210, 44, 2, 180), @(224, 150, 2.5, 205), @(36, 188, 2, 180), @(120, 30, 1.5, 150), @(184, 220, 1.5, 150))
    foreach ($s in $stars) {
        $brush = New-Object System.Drawing.SolidBrush([System.Drawing.Color]::FromArgb($s[3], 255, 255, 255))
        $g.FillEllipse($brush, $s[0] - $s[2], $s[1] - $s[2], 2 * $s[2], 2 * $s[2])
        $brush.Dispose()
    }

    # Planet and ring, rotated around the center
    $g.TranslateTransform(128, 128)
    $g.RotateTransform(-20)
    $ringRect = New-Object System.Drawing.RectangleF(-104, -36, 208, 72)
    $ringBrushBack = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        (New-Object System.Drawing.PointF(-104, 0)), (New-Object System.Drawing.PointF(104, 0)),
        [System.Drawing.Color]::FromArgb(140, 125, 211, 252), [System.Drawing.Color]::FromArgb(140, 240, 171, 252))
    $ringBrushFront = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        (New-Object System.Drawing.PointF(-104, 0)), (New-Object System.Drawing.PointF(104, 0)),
        [System.Drawing.ColorTranslator]::FromHtml('#7DD3FC'), [System.Drawing.ColorTranslator]::FromHtml('#F0ABFC'))
    $penBack = New-Object System.Drawing.Pen($ringBrushBack, 10)
    $penFront = New-Object System.Drawing.Pen($ringBrushFront, 10)
    $penBack.StartCap = 'Round'; $penBack.EndCap = 'Round'
    $penFront.StartCap = 'Round'; $penFront.EndCap = 'Round'

    $g.DrawArc($penBack, $ringRect, 180, 180)

    $planetBrush = New-Object System.Drawing.Drawing2D.LinearGradientBrush(
        (New-Object System.Drawing.PointF(-46, -46)), (New-Object System.Drawing.PointF(46, 46)),
        [System.Drawing.ColorTranslator]::FromHtml('#9FB0FF'), [System.Drawing.ColorTranslator]::FromHtml('#5B3FD6'))
    $g.FillEllipse($planetBrush, -46, -46, 92, 92)

    $g.DrawArc($penFront, $ringRect, 0, 180)
    $g.FillEllipse([System.Drawing.Brushes]::White, 95, -9, 18, 18)

    $g.Dispose()
    return $bmp
}

function Get-PngBytes([System.Drawing.Bitmap] $bmp) {
    $ms = New-Object System.IO.MemoryStream
    $bmp.Save($ms, [System.Drawing.Imaging.ImageFormat]::Png)
    return , $ms.ToArray()
}

# PNG preview
New-Item -ItemType Directory -Force -Path (Split-Path $pngPath) | Out-Null
$preview = New-LogoBitmap 256
$preview.Save($pngPath, [System.Drawing.Imaging.ImageFormat]::Png)
$preview.Dispose()

# ICO with PNG-compressed frames
$sizes = 16, 24, 32, 48, 64, 128, 256
$frames = foreach ($s in $sizes) {
    $bmp = New-LogoBitmap $s
    $bytes = Get-PngBytes $bmp
    $bmp.Dispose()
    [pscustomobject]@{ Size = $s; Bytes = $bytes }
}

New-Item -ItemType Directory -Force -Path (Split-Path $icoPath) | Out-Null
$fs = [System.IO.File]::Create($icoPath)
$bw = New-Object System.IO.BinaryWriter($fs)
$bw.Write([uint16]0); $bw.Write([uint16]1); $bw.Write([uint16]$frames.Count)
$offset = 6 + 16 * $frames.Count
foreach ($f in $frames) {
    $dim = if ($f.Size -ge 256) { 0 } else { $f.Size }
    $bw.Write([byte]$dim); $bw.Write([byte]$dim); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([uint16]1); $bw.Write([uint16]32)
    $bw.Write([uint32]$f.Bytes.Length); $bw.Write([uint32]$offset)
    $offset += $f.Bytes.Length
}
foreach ($f in $frames) { $bw.Write($f.Bytes) }
$bw.Dispose(); $fs.Dispose()

Write-Output "Wrote $pngPath"
Write-Output "Wrote $icoPath"
