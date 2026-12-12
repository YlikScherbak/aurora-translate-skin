# Tests of lang-tool.ps1 on a temporary lang folder. ASCII-only script (PowerShell 5.1).
$ErrorActionPreference = 'Stop'
$tool = Join-Path (Split-Path $PSScriptRoot -Parent) "lang-tool.ps1"
$lang = Join-Path $env:TEMP "AuroraSkinLangToolTest"
Remove-Item $lang -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force "$lang\templates", "$lang\xx" | Out-Null
$enc = New-Object Text.UTF8Encoding $false
$pot = @('msgid ""', 'msgstr ""', '', '#: a', 'msgid "Hello"', 'msgstr ""', '', '#: b', 'msgid "World"', 'msgstr ""')
foreach ($k in 'interface', 'database', 'events', 'help') { [IO.File]::WriteAllLines("$lang\templates\$k.pot", [string[]]$pot, $enc) }
$failed = 0
function Check([string]$name, [bool]$ok) { if ($ok) { "  ok   $name" } else { "  FAIL $name"; $script:failed++ } }

# 1. a new language file has a proper multi-line header
& $tool -New yy -Lang $lang | Out-Null
$l = [IO.File]::ReadAllLines("$lang\yy\help.po", $enc)
Check "new: header line 1 is one comment" ($l[0] -eq '# yy translation of Aurora 4X (help), Aurora Translate Skin.')
Check "new: header line 2 is the template note" ($l[1].StartsWith('# Template: lang\templates\help.pot'))
Check "new: header msgid on its own line" ($l[2] -eq 'msgid ""')

# 2. update keeps the translator's own header (e.g. the DRAFT mark the launcher reads)
$po = @('# Xx - DRAFT machine translation (AI) of Aurora 4X (help), Aurora Translate Skin.', '# Needs review by a native speaker.',
        'msgid ""', 'msgstr ""', '"Language: xx\n"', '', '# reviewer note', '#: a', 'msgid "Hello"', 'msgstr "Hallo"')
[IO.File]::WriteAllLines("$lang\xx\help.po", [string[]]$po, $enc)
& $tool -Update xx -Lang $lang | Out-Null
$l = [IO.File]::ReadAllLines("$lang\xx\help.po", $enc)
Check "update: DRAFT header kept" ($l[0] -eq $po[0] -and $l[1] -eq $po[1])
Check "update: header msgid on its own line" ($l[2] -eq 'msgid ""')
Check "update: translation kept" (($l -join "`n").Contains("msgid `"Hello`"`nmsgstr `"Hallo`""))
Check "update: translator comment kept" ($l -contains '# reviewer note')
Check "update: new string added" ($l -contains 'msgid "World"')

# 3. update repairs a header collapsed into one line by older versions
$bad = '# xx translation of Aurora 4X (events), Aurora Translate Skin. # Template: lang\templates\events.pot. Leave a msgstr empty to keep the English text. msgid "" msgstr "" "Language: xx\n"'
[IO.File]::WriteAllLines("$lang\xx\events.po", [string[]]@($bad, '', '#: a', 'msgid "Hello"', 'msgstr "Hallo"'), $enc)
& $tool -Update xx -Lang $lang | Out-Null
$l = [IO.File]::ReadAllLines("$lang\xx\events.po", $enc)
Check "repair: collapsed header rebuilt" ($l[0] -eq '# xx translation of Aurora 4X (events), Aurora Translate Skin.' -and $l[2] -eq 'msgid ""')
Check "repair: translation kept" (($l -join "`n").Contains("msgid `"Hello`"`nmsgstr `"Hallo`""))

# 4. msgids that differ only in case keep their own translations ("Speed" a title, "speed" a hint)
$pot2 = @('msgid ""', 'msgstr ""', '', '#: a', 'msgid "Speed"', 'msgstr ""', '', '#: b', 'msgid "speed"', 'msgstr ""')
[IO.File]::WriteAllLines("$lang\templates\help.pot", [string[]]$pot2, $enc)
[IO.File]::WriteAllLines("$lang\xx\help.po", [string[]]@('msgid ""', 'msgstr ""', '"Language: xx\n"', '', '#: a', 'msgid "Speed"', 'msgstr "Tempo"', '', '#: b', 'msgid "speed"', 'msgstr "tempo"'), $enc)
& $tool -Update xx -Lang $lang | Out-Null
$all = [IO.File]::ReadAllText("$lang\xx\help.po", $enc) -replace "`r`n", "`n"
Check "case: Speed keeps its own translation" ($all.Contains("msgid `"Speed`"`nmsgstr `"Tempo`""))
Check "case: speed keeps its own translation" ($all.Contains("msgid `"speed`"`nmsgstr `"tempo`""))
Remove-Item $lang -Recurse -Force
"lang-tool: $failed failed"
if ($failed) { exit 1 }
exit 0
