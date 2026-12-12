# Copies the shareable files from the game folder into the repository folder and builds the
# release zip (release build, no testing API). Game files (Aurora.exe, the database, DLLs) and
# working files are never copied. ASCII-only script (PowerShell 5.1).
#
#   .\release.ps1 -Repo C:\path\to\repo [-Version 1.0.2]
param([Parameter(Mandatory = $true)][string]$Repo, [string]$Version = "1.0.0")
$ErrorActionPreference = 'Stop'
$game = Split-Path $PSScriptRoot -Parent
function Copy-Set([string]$from, [string]$to, [string[]]$names) {
  New-Item -ItemType Directory -Force $to | Out-Null
  foreach ($n in $names) { Get-ChildItem (Join-Path $from $n) -File -ErrorAction SilentlyContinue | % { Copy-Item $_.FullName $to -Force } }
}
# Empty language folders shipped in the zip, ready for translators (folder name = --lang code).
$starters = [ordered]@{
  'pt-br' = 'Portugues (Brasil)'; 'es' = 'Espanol'; 'de' = 'Deutsch'; 'fr' = 'Francais'; 'it' = 'Italiano'; 'pl' = 'Polski';
  'uk' = 'Ukrainska'; 'cs' = 'Cestina'; 'tr' = 'Turkce'; 'zh-cn' = 'Chinese (Simplified)'; 'ja' = 'Japanese'; 'ko' = 'Korean'
}

# --- source and tools ---
Copy-Set "$game\AuroraSkin" "$Repo\AuroraSkin" @('*.cs', 'build.ps1', 'db-translate.ps1', 'lang-tool.ps1', 'release.ps1', 'make-icon.ps1', 'icon.ico')
Copy-Set "$game\AuroraSkin\tests" "$Repo\AuroraSkin\tests" @('*.cs', '*.ps1', 'sample.po', 'templates.txt')
# --- translations: templates + languages that have translations (lang\<code>\*.po) ---
if (Test-Path "$Repo\lang") { Remove-Item "$Repo\lang" -Recurse -Force }
Copy-Set "$game\lang\templates" "$Repo\lang\templates" @('interface.pot', 'database.pot', 'events.pot', 'help.pot')
foreach ($d in Get-ChildItem "$game\lang" -Directory | ? { $_.Name -ne 'templates' }) {
  if (Select-String -Path "$($d.FullName)\*.po" -Pattern '^msgstr ".+"' -Quiet) { Copy-Set $d.FullName "$Repo\lang\$($d.Name)" @('interface.po', 'database.po', 'events.po', 'help.po') }
}
Copy-Item "$game\lang\README.md" "$Repo\lang\"
# --- newcomer content (not the working files in content\_work) ---
Copy-Set "$game\content" "$Repo\content" @('glossary.json', 'newcomer-path.md', 'sources.md')
Copy-Set "$game\content\help" "$Repo\content\help" @('*.md')
Copy-Set "$game\content\achievements" "$Repo\content\achievements" @('achievements.json')
# --- colour themes ---
if (Test-Path "$Repo\themes") { Remove-Item "$Repo\themes" -Recurse -Force }
# only the themes we ship (imported or third-party themes in the local folder stay out)
$shippedThemes = 'graphite', 'classic', 'aurora-forum', 'deep-blue', 'classic-navy', 'black-white', 'aqua', 'augur', 'rubrika'
Copy-Set "$game\themes" "$Repo\themes" (@('README.md') + ($shippedThemes | % { "$_.ini" }))
foreach ($id in $shippedThemes) { if (-not (Test-Path "$Repo\themes\$id.ini")) { throw "theme missing: $id" } }
Copy-Set "$game\themes\events" "$Repo\themes\events" @('default.ini')
# add-ons of local builds (AuroraSkin\local, tests\local, templates\) are never shared
if (Test-Path "$Repo\templates") { Remove-Item "$Repo\templates" -Recurse -Force }
# a source file no longer in the shared folder leaves the repository too
Get-ChildItem "$Repo\AuroraSkin\*.cs" | ? { -not (Test-Path "$game\AuroraSkin\$($_.Name)") } | Remove-Item
"repository updated: $Repo"

# --- release zip: what a player unpacks into the Aurora folder ---
$stage = Join-Path $env:TEMP "AuroraTranslateSkin-$Version"
if (Test-Path $stage) { Remove-Item $stage -Recurse -Force }
New-Item -ItemType Directory -Force "$stage\AuroraSkin" | Out-Null
& "$game\AuroraSkin\build.ps1" -Game $game -Out "$stage\AuroraSkin.exe" -Version $Version | Out-Null
Copy-Item "$game\AuroraSkin\db-translate.ps1", "$game\AuroraSkin\lang-tool.ps1" "$stage\AuroraSkin\"
Copy-Item "$Repo\lang" "$stage\lang" -Recurse
foreach ($code in $starters.Keys) {
  if (-not (Test-Path "$stage\lang\$code")) { & "$game\AuroraSkin\lang-tool.ps1" -New $code -Name $starters[$code] -Lang "$stage\lang" | Out-Null }
}
Copy-Item "$Repo\content" "$stage\content" -Recurse
Copy-Item "$Repo\themes" "$stage\themes" -Recurse
foreach ($f in 'README.md', 'README.ru.md', 'LICENSE', 'CHANGELOG.md') { if (Test-Path "$Repo\$f") { Copy-Item "$Repo\$f" $stage } }
New-Item -ItemType Directory -Force "$Repo\dist" | Out-Null
$zip = "$Repo\dist\AuroraTranslateSkin-$Version.zip"
if (Test-Path $zip) { Remove-Item $zip }
Add-Type -AssemblyName System.IO.Compression.FileSystem
[IO.Compression.ZipFile]::CreateFromDirectory($stage, $zip)
"release zip: $zip ($([int]((Get-Item $zip).Length / 1kb)) KB, starter folders: $($starters.Count))"
