# Copies the shareable files from the game folder into the repository folder and builds the
# release zip (release build, no testing API). Game files (Aurora.exe, the database, DLLs) and
# working files are never copied. ASCII-only script (PowerShell 5.1).
#
#   .\release.ps1 -Repo C:\path\to\repo [-Version 1.0.0]
param([Parameter(Mandatory = $true)][string]$Repo, [string]$Version = "1.0.0")
$ErrorActionPreference = 'Stop'
$game = Split-Path $PSScriptRoot -Parent
function Copy-Set([string]$from, [string]$to, [string[]]$names) {
  New-Item -ItemType Directory -Force $to | Out-Null
  foreach ($n in $names) { Get-ChildItem (Join-Path $from $n) -File -ErrorAction SilentlyContinue | % { Copy-Item $_.FullName $to -Force } }
}

# --- source and tools ---
Copy-Set "$game\AuroraSkin" "$Repo\AuroraSkin" @('*.cs', 'build.ps1', 'db-translate.ps1', 'release.ps1')
Copy-Set "$game\AuroraSkin\tests" "$Repo\AuroraSkin\tests" @('*.cs', '*.ps1', 'sample.po', 'templates.txt')
# --- translations ---
Copy-Set "$game\lang" "$Repo\lang" @('*.pot', '*.po', 'README.md')
# --- newcomer content (not the working files in content\_work) ---
Copy-Set "$game\content" "$Repo\content" @('glossary.json', 'newcomer-path.md', 'sources.md')
Copy-Set "$game\content\help" "$Repo\content\help" @('*.md')
Copy-Set "$game\content\achievements" "$Repo\content\achievements" @('achievements.json')
"repository updated: $Repo"

# --- release zip: what a player unpacks into the Aurora folder ---
$stage = Join-Path $env:TEMP "AuroraTranslateSkin-$Version"
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force "$stage\AuroraSkin" | Out-Null
& "$game\AuroraSkin\build.ps1" -Game $game -Out "$stage\AuroraSkin.exe" | Out-Null
Copy-Item "$game\AuroraSkin\db-translate.ps1" "$stage\AuroraSkin\"
Copy-Set "$Repo\lang" "$stage\lang" @('*.po', 'README.md')
Copy-Item "$Repo\content" "$stage\content" -Recurse
foreach ($f in 'README.md', 'README.ru.md', 'LICENSE', 'CHANGELOG.md') { if (Test-Path "$Repo\$f") { Copy-Item "$Repo\$f" $stage } }
New-Item -ItemType Directory -Force "$Repo\dist" | Out-Null
$zip = "$Repo\dist\AuroraTranslateSkin-$Version.zip"
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip)
"release zip: $zip ($([int]((Get-Item $zip).Length / 1kb)) KB)"
