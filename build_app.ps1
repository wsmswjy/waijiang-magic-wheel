Param(
    [string]$OutputDir = ""
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
if ([string]::IsNullOrEmpty($OutputDir)) {
    $OutputDir = Join-Path $root "dist\PenRadial"
}

$csc = Join-Path $env:SystemRoot "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if (-not (Test-Path $csc)) {
    $csc = Join-Path $env:SystemRoot "Microsoft.NET\Framework\v4.0.30319\csc.exe"
}
if (-not (Test-Path $csc)) { throw "csc.exe not found. Install .NET Framework 4.x first." }

New-Item -ItemType Directory $OutputDir -Force | Out-Null
New-Item -ItemType Directory (Join-Path $OutputDir "fonts") -Force | Out-Null
New-Item -ItemType Directory (Join-Path $OutputDir "skins") -Force | Out-Null
New-Item -ItemType Directory (Join-Path $OutputDir "i18n") -Force | Out-Null
New-Item -ItemType Directory (Join-Path $OutputDir "docs") -Force | Out-Null

Copy-Item (Join-Path $root "fonts\*") (Join-Path $OutputDir "fonts") -Recurse -Force
Copy-Item (Join-Path $root "skins\*") (Join-Path $OutputDir "skins") -Recurse -Force
if (Test-Path (Join-Path $root "i18n")) {
    Copy-Item (Join-Path $root "i18n\*.json") (Join-Path $OutputDir "i18n") -Force
}
Copy-Item (Join-Path $root "docs\使用说明.txt") (Join-Path $OutputDir "使用说明.txt") -Force
Copy-Item (Join-Path $root "docs\*.txt") (Join-Path $OutputDir "docs") -Force
Copy-Item (Join-Path $root "LICENSE") (Join-Path $OutputDir "LICENSE") -Force

$outExe = Join-Path $OutputDir "歪的魔幻轮盘.exe"
$sources = @((Join-Path $root "PenRadial.cs"))
$sources += @(Get-ChildItem (Join-Path $root "features") -Filter "*.cs" | ForEach-Object { $_.FullName })

$cscArgs = @(
    "/nologo",
    "/target:winexe",
    "/out:$outExe",
    "/r:System.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.Drawing.dll",
    "/r:System.Web.Extensions.dll",
    "/codepage:65001"
)
$cscArgs += $sources

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }
Get-Item $outExe | Select-Object FullName, Length, LastWriteTime | Format-List
