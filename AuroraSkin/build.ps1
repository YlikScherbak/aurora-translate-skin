# Builds AuroraSkin.exe with the built-in .NET Framework compiler.
#   -Dev   development build with the local testing API (Api.cs, flag --api) and the local add-ons.
#   -Local the local add-ons (AuroraSkin\local\*.cs, see AddOns.cs). Releases are built without both.
#   -Game  the Aurora folder (default: the parent of this folder); System.Data.SQLite.dll is referenced from it.
#   -Out   where to write the exe (default: <Game>\AuroraSkin.exe).
#   -Version  file/product version (default: the first "## x.y.z" of CHANGELOG.md, else 0.0.0).
param([switch]$Dev, [switch]$Local, [string]$Game = "", [string]$Out = "", [string]$Version = "")
$ErrorActionPreference = 'Stop'
$src  = $PSScriptRoot
if (-not $Game) { $Game = Split-Path $src -Parent }
if (-not $Out) { $Out = Join-Path $Game "AuroraSkin.exe" }
$csc  = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$define = if ($Dev) { "/define:API" } else { "/define:RELEASE" }
$localSrc = @()
if (($Dev -or $Local) -and (Test-Path "$src\local")) { $localSrc = @("$src\local\*.cs") }

# version and product name shown in Explorer (file properties)
if (-not $Version) {
    foreach ($log in "$Game\CHANGELOG.md", "$src\..\CHANGELOG.md") {
        if (Test-Path $log) { $m = Select-String -Path $log -Pattern '^## (\d+\.\d+\.\d+)' | Select-Object -First 1; if ($m) { $Version = $m.Matches[0].Groups[1].Value; break } }
    }
}
if ($Version -notmatch '^\d+\.\d+\.\d+$') { $Version = "0.0.0" }
$info = Join-Path $env:TEMP "AuroraSkin.BuildInfo.cs"
[IO.File]::WriteAllText($info, @"
using System.Reflection;
[assembly: AssemblyTitle("Aurora Translate Skin")]
[assembly: AssemblyProduct("Aurora Translate Skin")]
[assembly: AssemblyDescription("Unofficial cosmetic launcher for Aurora 4X: themes, translations, help")]
[assembly: AssemblyCopyright("MIT license, Aurora Translate Skin contributors")]
[assembly: AssemblyVersion("$Version.0")]
[assembly: AssemblyFileVersion("$Version.0")]
[assembly: AssemblyInformationalVersion("$Version")]
"@)
$icon = if (Test-Path "$src\icon.ico") { "/win32icon:$src\icon.ico" } else { "/nologo" }

& $csc /nologo /target:winexe /platform:anycpu /optimize+ $define $icon `
    /out:"$Out" `
    /codepage:65001 /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Web.Extensions.dll /r:System.Data.dll /r:System.Xml.dll `
    /r:"$Game\System.Data.SQLite.dll" `
    "$src\*.cs" $localSrc "$info"
if ($LASTEXITCODE -ne 0) { throw "csc failed ($LASTEXITCODE)" }

# Left over from the in-process hosting prototype; no longer needed.
Remove-Item "$Game\AuroraSkin.exe.config" -ErrorAction SilentlyContinue
Write-Host ("Built $Out v$Version" + $(if ($Dev) { " (development build, with --api)" } else { "" }) + $(if ($localSrc) { " + local add-ons" } else { "" }))
