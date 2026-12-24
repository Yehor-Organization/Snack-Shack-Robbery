# Packs the built Windows game as an MSIX for the Microsoft Store, which signs it itself.
#   pack.ps1 -Game <folder with Snack-Shack-Robbery.exe> -Version 1.2.3 -Name ... -Publisher ... -PublisherName ... -Out game.msix
param(
    [Parameter(Mandatory)][string]$Game,
    [Parameter(Mandatory)][string]$Version,
    [Parameter(Mandatory)][string]$Name,
    [Parameter(Mandatory)][string]$Publisher,
    [Parameter(Mandatory)][string]$PublisherName,
    [string]$DisplayName = "Snack Shack Robbery",
    [Parameter(Mandatory)][string]$Out
)
$ErrorActionPreference = "Stop"
if (-not (Test-Path (Join-Path $Game "Snack-Shack-Robbery.exe"))) { throw "Snack-Shack-Robbery.exe isn't in $Game" }

# Not for players: Unity's own notes on the build.
Get-ChildItem $Game -Directory | Where-Object { $_.Name -match "DoNotShip|ButDontShip" } | Remove-Item -Recurse -Force

[xml]$xml = Get-Content (Join-Path $PSScriptRoot "AppxManifest.xml") -Raw
$xml.Package.Identity.Name = $Name
$xml.Package.Identity.Publisher = $Publisher
# The Store needs the fourth part to be 0.
$xml.Package.Identity.Version = "$Version.0"
$xml.Package.Properties.DisplayName = $DisplayName
$xml.Package.Properties.PublisherDisplayName = $PublisherName
$xml.Package.Applications.Application.VisualElements.SetAttribute("DisplayName", $DisplayName)
$xml.Save((Join-Path (Resolve-Path $Game) "AppxManifest.xml"))

Add-Type -AssemblyName System.Drawing
$assets = New-Item -ItemType Directory -Force (Join-Path $Game "StoreAssets")
$icon = [System.Drawing.Image]::FromFile((Resolve-Path (Join-Path $PSScriptRoot "..\..\Assets\Icons\icon_rounded.png")))
foreach ($size in @(@("StoreLogo", 50, 50), @("Square44x44Logo", 44, 44), @("Square150x150Logo", 150, 150), @("Wide310x150Logo", 310, 150))) {
    $picture = New-Object System.Drawing.Bitmap $size[1], $size[2]
    $canvas = [System.Drawing.Graphics]::FromImage($picture)
    $canvas.InterpolationMode = "HighQualityBicubic"
    $side = [Math]::Min($size[1], $size[2])
    $canvas.DrawImage($icon, [int](($size[1] - $side) / 2), 0, $side, $side)
    $picture.Save((Join-Path $assets.FullName "$($size[0]).png"))
    $canvas.Dispose(); $picture.Dispose()
}
$icon.Dispose()

$makeappx = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin\*\x64\makeappx.exe" | Sort-Object { [version]$_.Directory.Parent.Name } | Select-Object -Last 1
if (-not $makeappx) { throw "makeappx.exe isn't here: install the Windows SDK" }
& $makeappx.FullName pack /o /d $Game /p $Out
if ($LASTEXITCODE -ne 0) { throw "makeappx failed" }
