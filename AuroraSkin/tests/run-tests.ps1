# Builds AuroraSkin.exe and runs the localization tests against it (in a temp folder).
$ErrorActionPreference = 'Stop'
$tests = $PSScriptRoot
$game  = Split-Path (Split-Path $tests -Parent) -Parent
$csc   = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$work  = Join-Path $env:TEMP "AuroraSkinTests"

& (Join-Path $tests "lang-tool-test.ps1")
if ($LASTEXITCODE -ne 0) { throw "lang-tool tests failed" }
$local = Test-Path (Join-Path (Split-Path $tests -Parent) "local")   # local add-ons and their tests (never in the shared build)
& (Join-Path (Split-Path $tests -Parent) "build.ps1") -Local:$local
New-Item -ItemType Directory -Force $work | Out-Null
Copy-Item "$game\AuroraSkin.exe", "$tests\sample.po" $work -Force
# themes: the shipped theme files + the game's original AuroraConfig.xml
Remove-Item "$work\themes", "$work\_backup" -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$work\themes" | Out-Null
Copy-Item "$game\themes\*.ini" "$work\themes"
New-Item -ItemType Directory -Force "$work\themes\events" | Out-Null
Copy-Item "$game\themes\events\default.ini" "$work\themes\events"
Copy-Item "$game\_backup\AuroraConfig.xml.orig" "$work\AuroraConfig.xml" -Force
Copy-Item "$game\System.Data.SQLite.dll" $work -Force
if ($local) { New-Item -ItemType Directory -Force "$work\templates\ships" | Out-Null; Copy-Item "$game\templates\ships\roles.txt" "$work\templates\ships" -Force }
foreach ($arch in "x64", "x86") { New-Item -ItemType Directory -Force "$work\$arch" | Out-Null; Copy-Item "$game\$arch\*" "$work\$arch" -Force }
& $csc /nologo /codepage:65001 /out:"$work\LocTest.exe" /r:System.Xml.dll /r:System.Drawing.dll /r:"$work\AuroraSkin.exe" /r:"$work\System.Data.SQLite.dll" /r:System.Data.dll "$tests\LocTest.cs" $(if ($local) { "$tests\local\LocalTests.cs" })
if ($LASTEXITCODE -ne 0) { throw "test build failed" }
& "$work\LocTest.exe"
exit $LASTEXITCODE
