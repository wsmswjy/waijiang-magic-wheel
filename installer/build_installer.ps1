Param(
    [string]$Output = ""
)

$ErrorActionPreference = "Stop"
$here = Split-Path -Parent $MyInvocation.MyCommand.Path
$root = Split-Path -Parent $here
$dist = Join-Path $root "dist\PenRadial"
$manifestFile = Join-Path $here "manifest.txt"
$banner = Join-Path $root "skins\header-light.png"
$payloadDir = Join-Path $here "payload"
$csc = "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if ([string]::IsNullOrEmpty($Output)) {
    $Output = Join-Path $here "歪的魔幻轮盘-安装版.exe"
}

$paths = @(Get-Content $manifestFile -Encoding UTF8 | ForEach-Object { $_.Trim() } | Where-Object { $_ -ne "" })
if ($paths.Count -eq 0) { throw "manifest.txt is empty" }

if (Test-Path $payloadDir) { Remove-Item $payloadDir -Recurse -Force }
New-Item -ItemType Directory $payloadDir -Force | Out-Null

for ($i = 0; $i -lt $paths.Count; $i++) {
    $relative = $paths[$i].Replace('/', '\')
    $src = Join-Path $dist $relative
    if (-not (Test-Path $src)) { throw "Missing payload file: $relative" }
    $dest = Join-Path $payloadDir ("p" + $i + ".gz")
    $inStream = [System.IO.File]::OpenRead($src)
    try {
        $outStream = [System.IO.File]::Create($dest)
        try {
            $gz = New-Object System.IO.Compression.GZipStream($outStream, [System.IO.Compression.CompressionMode]::Compress)
            try { $inStream.CopyTo($gz) } finally { $gz.Dispose() }
        } finally { $outStream.Dispose() }
    } finally { $inStream.Dispose() }
}

$cscArgs = @(
    "/nologo",
    "/target:winexe",
    "/out:$Output",
    "/r:System.dll",
    "/r:System.Windows.Forms.dll",
    "/r:System.Drawing.dll",
    "/codepage:65001",
    "/win32manifest:$here\app.manifest",
    "/resource:$manifestFile,manifest",
    "/resource:$banner,banner",
    (Join-Path $here "PenRadialSetup.cs")
)
for ($i = 0; $i -lt $paths.Count; $i++) {
    $payload = Join-Path $payloadDir ("p" + $i + ".gz")
    $cscArgs += "/resource:$payload,p$i"
}

& $csc @cscArgs
if ($LASTEXITCODE -ne 0) { throw "csc failed with exit code $LASTEXITCODE" }
Get-Item $Output | Select-Object FullName, Length, LastWriteTime | Format-List
