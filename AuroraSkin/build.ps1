# Builds AuroraSkin.exe with the built-in .NET Framework compiler.
#   -Dev   development build with the local testing API (Api.cs, flag --api). Releases are built without it.
#   -Game  the Aurora folder (default: the parent of this folder); System.Data.SQLite.dll is referenced from it.
#   -Out   where to write the exe (default: <Game>\AuroraSkin.exe).
param([switch]$Dev, [string]$Game = "", [string]$Out = "")
$ErrorActionPreference = 'Stop'
$src  = $PSScriptRoot
if (-not $Game) { $Game = Split-Path $src -Parent }
if (-not $Out) { $Out = Join-Path $Game "AuroraSkin.exe" }
$csc  = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$define = if ($Dev) { "/define:API" } else { "/define:RELEASE" }

& $csc /nologo /target:winexe /platform:anycpu /optimize+ $define `
    /out:"$Out" `
    /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Data.dll /r:System.Xml.dll `
    /r:"$Game\System.Data.SQLite.dll" `
    "$src\*.cs"
if ($LASTEXITCODE -ne 0) { throw "csc failed ($LASTEXITCODE)" }

# Left over from the in-process hosting prototype; no longer needed.
Remove-Item "$Game\AuroraSkin.exe.config" -ErrorAction SilentlyContinue
Write-Host ("Built $Out" + $(if ($Dev) { " (development build, with --api)" } else { "" }))
