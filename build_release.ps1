$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$artifacts = Join-Path $root "artifacts"
New-Item -ItemType Directory $artifacts -Force | Out-Null

# 1. Build the app and copy fonts, skins and the readme into dist\PenRadial.
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root "build_app.ps1")
if ($LASTEXITCODE -ne 0) { throw "build_app.ps1 failed" }

# 2. Build the single-file installer from the dist tree.
$installerOut = Join-Path $artifacts "WaijiangMagicWheel-Setup.exe"
& powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $root "installer\build_installer.ps1") -Output $installerOut
if ($LASTEXITCODE -ne 0) { throw "build_installer.ps1 failed" }

# 3. Build the portable package.
$zip = Join-Path $artifacts "WaijiangMagicWheel-Portable.zip"
if (Test-Path $zip) { Remove-Item $zip -Force }
Compress-Archive -Path (Join-Path $root "dist\PenRadial\*") -DestinationPath $zip -CompressionLevel Optimal

# 4. Write checksums for published assets.
$sums = Join-Path $artifacts "SHA256SUMS.txt"
$lines = @()
foreach ($file in @($installerOut, $zip)) {
    $lines += ((Get-FileHash $file -Algorithm SHA256).Hash.ToLower() + "  " + (Split-Path -Leaf $file))
}
[IO.File]::WriteAllLines($sums, $lines, (New-Object Text.UTF8Encoding($false)))

Get-ChildItem $artifacts -File | Select-Object Name, Length, LastWriteTime | Format-Table -AutoSize | Out-String
