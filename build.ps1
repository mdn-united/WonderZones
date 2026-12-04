# Kompiliert WonderZones.exe mit dem in Windows enthaltenen .NET Framework (keine Installation nötig).
$ErrorActionPreference = 'Stop'
$csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework64\v4.0.30319\csc.exe'
if (-not (Test-Path $csc)) { $csc = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\csc.exe' }
$root = $PSScriptRoot
$exe = "$root\WonderZones.exe"
$ico = "$root\src\app.ico"
$refs = '/r:System.dll', '/r:System.Core.dll', '/r:System.Drawing.dll', '/r:System.Windows.Forms.dll'

Get-Process WonderZones -ErrorAction SilentlyContinue | Stop-Process -Force

function Build($extra) {
    & $csc /nologo /target:winexe /optimize+ "/out:$exe" "/win32manifest:$root\src\app.manifest" $extra $refs "$root\src\*.cs"
    if ($LASTEXITCODE -ne 0) { throw "Kompilierung fehlgeschlagen" }
}

# 1. Durchgang ohne Icon, damit die EXE das .ico selbst erzeugen kann
Build @()
Start-Process $exe -ArgumentList "--make-icon", "`"$ico`"" -Wait
if (-not (Test-Path $ico)) { throw "Icon konnte nicht erzeugt werden" }
# 2. Durchgang mit App-Icon
Build @("/win32icon:$ico")
Write-Host "OK: $exe"
