# Cuts the Google Play pictures from game screenshots: 512 icon, 1024x500 banner, 1920x1080 screenshots.
param([string]$Repo)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
function Convert-Shot($From,$To,$X,$W,$H){
  $i=[Drawing.Image]::FromFile((Join-Path $Repo $From)); $cut=[int][math]::Min($i.Width,[math]::Round($i.Height*$W/$H))
  $b=New-Object Drawing.Bitmap $W,$H,([Drawing.Imaging.PixelFormat]::Format24bppRgb); $g=[Drawing.Graphics]::FromImage($b)
  $g.InterpolationMode='HighQualityBicubic'; $g.PixelOffsetMode='HighQuality'
  $left=[int][math]::Min($X,$i.Width-$cut)
  $g.DrawImage($i,(New-Object Drawing.Rectangle 0,0,$W,$H),(New-Object Drawing.Rectangle $left,0,$cut,$i.Height),'Pixel')
  $g.Dispose(); $i.Dispose(); $b.Save((Join-Path $Repo "ArtSource/Store/$To.png")); $b.Dispose() }
Convert-Shot 'Assets/Icons/icon.png' 'icon_512' 0 512 512
Convert-Shot 'Temp/Tour/home.png' 'banner' 0 1024 500
$n=1
foreach($s in @(@('Temp/Tour/Castle_1.png',502),@('Temp/Tour/Supermarket_1.png',502),@('Temp/Tour/ToyShop_1.png',502),@('Temp/Tour/Fair_1.png',502),@('Temp/Tour/Bakery_3.png',502),@('Temp/Shots/prize/S0.png',290),@('Temp/Tour/PirateShip_1.png',502),@('Temp/Tour/home.png',0))){ Convert-Shot $s[0] "shot_$n" $s[1] 1920 1080; $n++ }
