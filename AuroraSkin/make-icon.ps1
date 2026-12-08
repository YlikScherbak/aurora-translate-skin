# Draws the icon of AuroraSkin.exe (a ringed planet on the launcher's teal, optional "Aa" badge)
# and writes AuroraSkin\icon.ico with images of 16-256 px. ASCII-only script (PowerShell 5.1).
#   .\make-icon.ps1 [-NoBadge] [-Out icon.ico] [-Preview preview.png]
param([switch]$NoBadge, [string]$Out = "", [string]$Preview = "")
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
if (-not $Out) { $Out = Join-Path $PSScriptRoot "icon.ico" }

function C([string]$hex) { return [Drawing.ColorTranslator]::FromHtml($hex) }

function Draw-Icon([int]$n, [bool]$badge) {
    $bmp = New-Object Drawing.Bitmap $n, $n
    $g = [Drawing.Graphics]::FromImage($bmp)
    $g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'; $g.TextRenderingHint = 'AntiAliasGridFit'
    $s = $n / 256.0

    # rounded square, teal gradient
    $r = 44 * $s; $pad = [Math]::Max(0.5, 6 * $s); $w = $n - 2 * $pad
    $path = New-Object Drawing.Drawing2D.GraphicsPath
    $path.AddArc($pad, $pad, 2 * $r, 2 * $r, 180, 90); $path.AddArc($pad + $w - 2 * $r, $pad, 2 * $r, 2 * $r, 270, 90)
    $path.AddArc($pad + $w - 2 * $r, $pad + $w - 2 * $r, 2 * $r, 2 * $r, 0, 90); $path.AddArc($pad, $pad + $w - 2 * $r, 2 * $r, 2 * $r, 90, 90)
    $path.CloseFigure()
    $bg = New-Object Drawing.Drawing2D.LinearGradientBrush (New-Object Drawing.RectangleF 0, 0, $n, $n), (C '#1B4352'), (C '#0A1F28'), 90
    $g.FillPath($bg, $path)
    $g.SetClip($path)

    # stars (fixed positions, only where they stay visible)
    if ($n -ge 32) {
        foreach ($st in @(@(40, 52, 3), @(70, 200, 2.5), @(205, 44, 3.5), @(222, 120, 2), @(30, 140, 2), @(180, 222, 2.5), @(120, 30, 2))) {
            $d = $st[2] * $s * 2; $g.FillEllipse([Drawing.Brushes]::White, $st[0] * $s - $d / 2, $st[1] * $s - $d / 2, $d, $d)
        }
    }

    # planet with a tilted ring: back half of the ring, planet, front half
    $cx = 128 * $s; $cy = 132 * $s; $pr = 70 * $s
    $ringPen = New-Object Drawing.Pen (C '#ED8136'), ([Math]::Max(1.2, 13 * $s)); $ringPen.StartCap = 'Round'; $ringPen.EndCap = 'Round'
    $ringRect = New-Object Drawing.RectangleF ($cx - 118 * $s), ($cy - 34 * $s), (236 * $s), (68 * $s)
    $st = $g.Save(); $g.TranslateTransform($cx, $cy); $g.RotateTransform(-18); $g.TranslateTransform(-$cx, -$cy)
    $g.DrawArc($ringPen, $ringRect, 180, 180)
    $g.Restore($st)
    $planetRect = New-Object Drawing.RectangleF ($cx - $pr), ($cy - $pr), (2 * $pr), (2 * $pr)
    $pb = New-Object Drawing.Drawing2D.LinearGradientBrush $planetRect, (C '#7CC0F0'), (C '#1D4E7C'), 50
    $g.FillEllipse($pb, $planetRect)
    # night side
    $shade = New-Object Drawing.Drawing2D.GraphicsPath; $shade.AddEllipse($planetRect)
    $sb = New-Object Drawing.Drawing2D.PathGradientBrush $shade
    $sb.CenterPoint = New-Object Drawing.PointF ($cx - 30 * $s), ($cy - 30 * $s)
    $sb.CenterColor = [Drawing.Color]::FromArgb(0, 0, 0, 0); $sb.SurroundColors = @([Drawing.Color]::FromArgb(110, 5, 15, 30))
    $g.FillEllipse($sb, $planetRect)
    $st = $g.Save(); $g.TranslateTransform($cx, $cy); $g.RotateTransform(-18); $g.TranslateTransform(-$cx, -$cy)
    $g.DrawArc($ringPen, $ringRect, -4, 188)
    $g.Restore($st)
    $g.ResetClip()

    # "Aa" badge (language / text), only where it can be read
    if ($badge -and $n -ge 32) {
        $bw = 112 * $s; $bh = 84 * $s; $bx = $n - $pad - $bw - 4 * $s; $by = $n - $pad - $bh - 4 * $s
        $bp = New-Object Drawing.Drawing2D.GraphicsPath; $br = 18 * $s
        $bp.AddArc($bx, $by, 2 * $br, 2 * $br, 180, 90); $bp.AddArc($bx + $bw - 2 * $br, $by, 2 * $br, 2 * $br, 270, 90)
        $bp.AddArc($bx + $bw - 2 * $br, $by + $bh - 2 * $br, 2 * $br, 2 * $br, 0, 90); $bp.AddArc($bx, $by + $bh - 2 * $br, 2 * $br, 2 * $br, 90, 90); $bp.CloseFigure()
        $g.FillPath((New-Object Drawing.SolidBrush (C '#F4F7F8')), $bp)
        $g.DrawPath((New-Object Drawing.Pen (C '#0A1F28'), ([Math]::Max(1, 5 * $s))), $bp)
        $font = New-Object Drawing.Font 'Segoe UI', ([float](60 * $s)), ([Drawing.FontStyle]::Bold), ([Drawing.GraphicsUnit]::Pixel)
        $sf = New-Object Drawing.StringFormat; $sf.Alignment = 'Center'; $sf.LineAlignment = 'Center'
        $g.DrawString('Aa', $font, (New-Object Drawing.SolidBrush (C '#0E2A35')), (New-Object Drawing.RectangleF $bx, ($by + 2 * $s), $bw, $bh), $sf)
    }
    $g.Dispose()
    return $bmp
}

$sizes = 16, 20, 24, 32, 40, 48, 64, 128, 256
# sizes up to 64 px as classic 32-bit DIBs (read by every Windows API and by .NET's Icon class),
# larger ones as PNG (the usual way for 128 and 256)
function Dib([Drawing.Bitmap]$b) {
    $n = $b.Width; $ms = New-Object IO.MemoryStream; $w = New-Object IO.BinaryWriter $ms
    $w.Write([UInt32]40); $w.Write([Int32]$n); $w.Write([Int32](2 * $n)); $w.Write([UInt16]1); $w.Write([UInt16]32)
    $w.Write([UInt32]0); $w.Write([UInt32]0); $w.Write([Int32]0); $w.Write([Int32]0); $w.Write([UInt32]0); $w.Write([UInt32]0)
    for ($y = $n - 1; $y -ge 0; $y--) { for ($x = 0; $x -lt $n; $x++) { $c = $b.GetPixel($x, $y); $w.Write([byte]$c.B); $w.Write([byte]$c.G); $w.Write([byte]$c.R); $w.Write([byte]$c.A) } }
    $maskRow = [int]([Math]::Ceiling($n / 32.0) * 4)
    $w.Write((New-Object byte[] ($maskRow * $n)))
    $w.Flush(); return , $ms.ToArray()
}
$images = foreach ($n in $sizes) {
    $b = Draw-Icon $n (-not $NoBadge)
    if ($n -le 64) { $bytes = Dib $b } else { $ms = New-Object IO.MemoryStream; $b.Save($ms, [Drawing.Imaging.ImageFormat]::Png); $bytes = $ms.ToArray() }
    $b.Dispose(); , $bytes
}

# ICO: header, directory, PNG images
$fs = [IO.File]::Create($Out); $bw = New-Object IO.BinaryWriter $fs
$bw.Write([UInt16]0); $bw.Write([UInt16]1); $bw.Write([UInt16]$sizes.Count)
$offset = 6 + 16 * $sizes.Count
for ($i = 0; $i -lt $sizes.Count; $i++) {
    $n = $sizes[$i]; $len = $images[$i].Length
    $bw.Write([byte]($n % 256)); $bw.Write([byte]($n % 256)); $bw.Write([byte]0); $bw.Write([byte]0)
    $bw.Write([UInt16]1); $bw.Write([UInt16]32); $bw.Write([UInt32]$len); $bw.Write([UInt32]$offset)
    $offset += $len
}
foreach ($img in $images) { $bw.Write($img) }
$bw.Close()
"icon: $Out ($([int]((Get-Item $Out).Length / 1kb)) KB)"

if ($Preview) {
    # the sizes side by side on a dark and a light strip (how Explorer shows them)
    $show = 256, 64, 48, 32, 24, 16
    [int]$wTot = ($show | Measure-Object -Sum).Sum + 20 * ($show.Count + 1)
    $pv = New-Object Drawing.Bitmap -ArgumentList $wTot, 552; $pg = [Drawing.Graphics]::FromImage($pv)
    $pg.FillRectangle((New-Object Drawing.SolidBrush (C '#1C1C1C')), 0, 0, $wTot, 276)
    $pg.FillRectangle((New-Object Drawing.SolidBrush (C '#F3F3F3')), 0, 276, $wTot, 276)
    $x = 20
    foreach ($n in $show) {
        $b = Draw-Icon $n (-not $NoBadge)
        $pg.DrawImageUnscaled($b, $x, 10 + 256 - $n); $pg.DrawImageUnscaled($b, $x, 286 + 256 - $n); $b.Dispose()
        $x += $n + 20
    }
    $pg.Dispose(); $pv.Save($Preview); "preview: $Preview"
}
