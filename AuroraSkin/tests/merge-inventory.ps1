# Adds controls found in live window dumps (dump-windows.ps1) to docs\content-tz\windows-inventory.md.
# Existing rows are kept; new controls go to a sub-table "Added from the live control dump" in each
# window section; windows missing from the inventory get a new section. ASCII-only script.
param([string]$Dumps = "$PSScriptRoot\dumps", [switch]$Write)
$invPath = "C:\Games\Aurora\docs\content-tz\windows-inventory.md"
$enc = New-Object Text.UTF8Encoding $false
$inv = [Collections.Generic.List[string]]([IO.File]::ReadAllLines($invPath, $enc))

# known controls and the last table line of each window section
$known = @{}; $sectionEnd = @{}; $cur = $null
for ($i = 0; $i -lt $inv.Count; $i++) {
  $l = $inv[$i]
  if ($l -match '^## ') { $cur = $null }
  if ($l -match '^## Window `([^`]+)`') { $cur = $Matches[1]; $known[$cur] = @{} }
  elseif ($cur -and $l -match '^\| `([^`]+)` \|') { $known[$cur][$Matches[1]] = $true; $sectionEnd[$cur] = $i }
}

$kinds = 'Button|CheckBox|Radio|ComboBox|List|Table|Tree|TextBox|Number|Tabs|Tab|Label|Group|Panel'
function Cell([string]$s) { $s.Replace('|', '/').Trim() }

$added = @{}; $titles = @{}
foreach ($f in Get-ChildItem "$Dumps\*.txt") {
  $win = $f.BaseName
  $lines = [IO.File]::ReadAllLines($f.FullName, $enc)
  if ($lines[0] -match '^Window \S+ "(.*)"$') { $titles[$win] = ($Matches[1] -split '   ')[0] }
  if (-not $known.ContainsKey($win)) { $known[$win] = @{} }
  $rows = New-Object Collections.Generic.List[string]
  $tabStack = @()   # pairs of indent, tab caption
  for ($i = 1; $i -lt $lines.Count; $i++) {
    $l = $lines[$i]
    if ($l -notmatch "^( *)($kinds) ([A-Za-z_][A-Za-z0-9_]*)(.*)$") { continue }
    $indent = $Matches[1].Length; $kind = $Matches[2]; $name = $Matches[3]; $rest = $Matches[4]
    $tabStack = @($tabStack | ? { $_[0] -lt $indent })
    if ($kind -eq 'Tab') { $cap = if ($rest -match '"(.*)"') { $Matches[1] } else { '' }; $tabStack += ,@($indent, $cap) }
    if ($name -match '^d_[0-9a-f]{32}$') { continue }   # obfuscated runtime controls, not stable
    if ($kind -eq 'Tabs') { continue }   # tab containers: link the tab pages instead
    if ($known[$win].ContainsKey($name)) { continue }
    $known[$win][$name] = $true
    $hidden = $rest -match '\[hidden\]'
    $text = ''
    switch ($kind) {
      'ComboBox' {
        $opts = @(); $j = $i + 1
        while ($j -lt $lines.Count -and $lines[$j] -match '^( *)(> )?(\S.*)$' -and $Matches[1].Length -gt $indent -and $lines[$j] -notmatch "^ *($kinds) [A-Za-z_]") { $opts += $Matches[3].Trim(); $j++ }
        $n = if ($rest -match '\((\d+) options\)') { $Matches[1] } else { '?' }
        $text = "drop-down, $n options" + $(if ($opts.Count) { ": " + (($opts | Select-Object -First 5) -join ', ') + $(if ([int]$n -gt 5) { ', ...' }) })
      }
      'List'    { $text = 'list' }
      'Table'   { $text = 'table' }
      'Tree'    { $text = 'tree' }
      'Number'  { $text = 'number field' }
      'TextBox' { $text = if ($rest -match '^ = ') { 'text field' } else { 'text area' } }
      'Tabs'    { $text = if ($rest -match 'of \[(.*)\]') { 'tabs: ' + $Matches[1] } else { 'tabs' } }
      default   { $text = if ($rest -match '"(.*)"') { $Matches[1] } else { '' } }
    }
    if ($tabStack.Count -and $kind -ne 'Tab') { $text += " (tab: " + $tabStack[-1][1] + ")" }
    if ($hidden) { $text += " [hidden at survey time]" }
    $rows.Add("| ``$name`` | $kind | $(Cell $text) |")
  }
  if ($rows.Count) { $added[$win] = $rows }
}

# insert, bottom-up so line numbers stay valid
$order = $added.Keys | Sort-Object { if ($sectionEnd.ContainsKey($_)) { -$sectionEnd[$_] } else { 1 } }
$newSections = New-Object Collections.Generic.List[string]
$total = 0
foreach ($win in $order) {
  $rows = $added[$win]; $total += $rows.Count
  $block = @('', '### Added from the live control dump (2026-12-06)', '', '| Control | Kind | Text on screen |', '|---|---|---|') + $rows
  if ($sectionEnd.ContainsKey($win)) { $inv.InsertRange($sectionEnd[$win] + 1, [string[]]$block) }
  else { $newSections.AddRange([string[]](@('', "## Window ``$win`` - $($titles[$win])") + $block)) }
  "{0,-18} +{1}" -f $win, $rows.Count
}
if ($newSections.Count) { $inv.AddRange($newSections) }
"total new controls: $total"
if ($Write) { [IO.File]::WriteAllLines($invPath, $inv, $enc); "written $invPath" }
