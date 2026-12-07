# Builds AuroraSkin.exe and runs the localization tests against it (in a temp folder).
$ErrorActionPreference = 'Stop'
$tests = $PSScriptRoot
$game  = Split-Path (Split-Path $tests -Parent) -Parent
$csc   = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$work  = Join-Path $env:TEMP "AuroraSkinTests"

& (Join-Path (Split-Path $tests -Parent) "build.ps1")
New-Item -ItemType Directory -Force $work | Out-Null
Copy-Item "$game\AuroraSkin.exe", "$tests\sample.po" $work -Force
& $csc /nologo /codepage:65001 /out:"$work\LocTest.exe" /r:"$work\AuroraSkin.exe" "$tests\LocTest.cs"
if ($LASTEXITCODE -ne 0) { throw "test build failed" }
& "$work\LocTest.exe"
exit $LASTEXITCODE
