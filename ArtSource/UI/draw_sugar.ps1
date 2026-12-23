# Draws the sugar lump icon: Assets/Resources/HUD/sugar.png
param([string]$Out)
Add-Type -AssemblyName System.Drawing
$b = New-Object System.Drawing.Bitmap 128, 128
$g = [System.Drawing.Graphics]::FromImage($b); $g.SmoothingMode = 'AntiAlias'
function Shape($color, $points) {
  $p = New-Object 'System.Drawing.PointF[]' ($points.Count / 2)
  for ($i = 0; $i -lt $p.Length; $i++) { $p[$i] = New-Object System.Drawing.PointF $points[2*$i], $points[2*$i+1] }
  $brush = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml($color)); $g.FillPolygon($brush, $p)
  $pen = New-Object System.Drawing.Pen ([System.Drawing.ColorTranslator]::FromHtml('#231C1E')), 7; $pen.LineJoin = 'Round'; $g.DrawPolygon($pen, $p)
}
Shape '#FFFDF6' @(64,12, 114,38, 64,64, 14,38)
Shape '#EFE0BF' @(14,38, 64,64, 64,118, 14,90)
Shape '#D9C49A' @(114,38, 64,64, 64,118, 114,90)
$s = New-Object System.Drawing.SolidBrush ([System.Drawing.ColorTranslator]::FromHtml('#E5A93A'))
foreach ($q in @(@(50,34),@(70,42),@(64,24),@(30,64),@(46,84),@(84,76),@(98,60),@(80,98))) { $g.FillEllipse($s, $q[0], $q[1], 6, 6) }
$g.Dispose(); $b.Save($Out); $b.Dispose()
