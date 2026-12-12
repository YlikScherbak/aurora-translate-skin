# Language files for translators. ASCII-only script (PowerShell 5.1).
#
#   .\lang-tool.ps1 -New pt-br [-Name "Portugues (Brasil)"]   create lang\pt-br\ with empty files from the templates
#   .\lang-tool.ps1 -Update pt-br                              bring lang\pt-br\ up to date with the templates
#   .\lang-tool.ps1 -Update all                                the same for every language folder
#
# A language folder holds interface.po, database.po, events.po and help.po (templates in
# lang\templates\*.pot). Update keeps every translation, adds new strings (empty) and moves strings
# that are no longer in the template to the end of the file as "#~" comments.
param([string]$New = "", [string]$Update = "", [string]$Name = "", [string]$Lang = "")
$ErrorActionPreference = 'Stop'
if (-not $Lang) { $Lang = Join-Path (Split-Path $PSScriptRoot -Parent) "lang" }
$enc = New-Object Text.UTF8Encoding $false
$kinds = @('interface', 'database', 'events', 'help')
# local.po: texts of the local add-ons, only where their template exists (never shared)
if (Test-Path (Join-Path $Lang 'templates\local.pot')) { $kinds += 'local' }
$sep = [string][char]1   # separates context and id in keys

function Unq([string]$s) {
  $sb = New-Object Text.StringBuilder
  for ($i = 0; $i -lt $s.Length; $i++) {
    $c = $s[$i]
    if ($c -ne '\' -or $i + 1 -ge $s.Length) { [void]$sb.Append($c); continue }
    $i++; switch ($s[$i]) { 'n' { [void]$sb.Append("`n") } 't' { [void]$sb.Append("`t") } 'r' { [void]$sb.Append("`r") } '"' { [void]$sb.Append('"') } '\' { [void]$sb.Append('\') } default { [void]$sb.Append('\').Append($s[$i]) } }
  }
  $sb.ToString()
}
function Q([string]$s) { '"' + $s.Replace('\', '\\').Replace('"', '\"').Replace("`r", '\r').Replace("`n", '\n').Replace("`t", '\t') + '"' }

# Parses a .po/.pot into entries: Comments (#. and #:), Notes (translator comments "# ..."), Ctx, Id, Str, Fuzzy. Multi-line strings are joined.
function Read-Po([string]$path) {
  $entries = New-Object Collections.Generic.List[object]
  $cur = $null; $field = $null
  $flush = { if ($cur -and $cur.Id -ne $null) { $entries.Add($cur) } }
  foreach ($raw in [IO.File]::ReadAllLines($path, $enc)) {
    $l = $raw.Trim()
    if ($l -eq '') { & $flush; $cur = $null; $field = $null; continue }
    if ($l.StartsWith('#~')) { continue }
    if ($l.StartsWith('#')) {
      if ($cur -and $cur.Str -ne $null) { & $flush; $cur = $null }
      if (-not $cur) { $cur = @{ Comments = New-Object Collections.Generic.List[string]; Notes = New-Object Collections.Generic.List[string]; Ctx = $null; Id = $null; Str = $null; Fuzzy = $false } }
      if ($l.StartsWith('#,')) { if ($l -match 'fuzzy') { $cur.Fuzzy = $true } } elseif ($l -match '^#[.:]') { $cur.Comments.Add($l) } elseif ($l -match '^#(\s|$)') { $cur.Notes.Add($l) }
      continue
    }
    if ($l -match '^(msgctxt|msgid|msgstr)\s+"(.*)"$') {
      if (($Matches[1] -eq 'msgctxt' -or $Matches[1] -eq 'msgid') -and $cur -and $cur.Str -ne $null) { & $flush; $cur = $null }
      if (-not $cur) { $cur = @{ Comments = New-Object Collections.Generic.List[string]; Notes = New-Object Collections.Generic.List[string]; Ctx = $null; Id = $null; Str = $null; Fuzzy = $false } }
      $field = @{ msgctxt = 'Ctx'; msgid = 'Id'; msgstr = 'Str' }[$Matches[1]]
      $cur[$field] = Unq $Matches[2]; continue
    }
    if ($l -match '^"(.*)"$' -and $cur -and $field) { $cur[$field] = $cur[$field] + (Unq $Matches[1]) }
  }
  & $flush
  $entries
}

function Header([string]$code, [string]$kind) {
  # (each line in parentheses: ',' binds tighter than '+')
  $top = $script:head
  if (-not $top) { $top = @(('# ' + $(if ($Name) { $Name } else { $code }) + ' translation of Aurora 4X (' + $kind + '), Aurora Translate Skin.'),
    ('# Template: lang\templates\' + $kind + '.pot. Leave a msgstr empty to keep the English text.')) }
  @($top) + @(
    'msgid ""', 'msgstr ""', ('"Language: ' + $code + '\n"'), '"MIME-Version: 1.0\n"', '"Content-Type: text/plain; charset=UTF-8\n"', '"Content-Transfer-Encoding: 8bit\n"')
}

# msgids differ in case ("Speed" a title, "speed" a hint): tables keyed by msgid must be case-sensitive (@{} is not)
function New-Map { New-Object System.Collections.Hashtable ([StringComparer]::Ordinal) }

function Write-Lang([string]$code, [string]$kind, [hashtable]$keep, [string]$out) {
  $tpl = Join-Path $Lang "templates\$kind.pot"
  $buf = New-Object Collections.Generic.List[string]
  $buf.AddRange([string[]](Header $code $kind))
  $added = 0; $kept = 0; $used = (New-Map)
  foreach ($e in (Read-Po $tpl)) {
    if ($e.Id -eq '') { continue }
    $key = ($e.Ctx + $sep + $e.Id)
    $s = ''
    if ($keep -and $keep.ContainsKey($key)) { $s = $keep[$key]; $used[$key] = 1; if ($s) { $kept++ } } else { $added++ }
    $buf.Add('')
    if ($script:notes.ContainsKey($key)) { foreach ($c in $script:notes[$key]) { $buf.Add($c) } }   # translator comments are kept
    foreach ($c in $e.Comments) { $buf.Add($c) }
    if ($e.Ctx -ne $null) { $buf.Add('msgctxt ' + (Q $e.Ctx)) }
    $buf.Add('msgid ' + (Q $e.Id)); $buf.Add('msgstr ' + (Q $s))
  }
  $obsolete = 0
  if ($keep) {
    # strings of the template, whatever their context
    $ids = (New-Map); foreach ($e in (Read-Po $tpl)) { $ids[$e.Id] = 1 }
    foreach ($key in $keep.Keys) {
      if ($used.ContainsKey($key) -or -not $keep[$key]) { continue }
      $p = $key.Split([char]1, 2)
      # translator's own entries stay active: a window-specific translation (msgctxt) of a template
      # string, and extra event templates/pieces
      if (($p[0] -and $ids.ContainsKey($p[1])) -or $kind -eq 'events') {
        $buf.Add(''); $buf.Add('#. added by the translator (not in the template)')
        if ($p[0]) { $buf.Add('msgctxt ' + (Q $p[0])) }
        $buf.Add('msgid ' + (Q $p[1])); $buf.Add('msgstr ' + (Q $keep[$key])); $kept++
        continue
      }
      $obsolete++
      $buf.Add('')
      if ($p[0]) { $buf.Add('#~ msgctxt ' + (Q $p[0])) }
      $buf.Add('#~ msgid ' + (Q $p[1])); $buf.Add('#~ msgstr ' + (Q $keep[$key]))
    }
  }
  New-Item -ItemType Directory -Force (Split-Path $out) | Out-Null
  [IO.File]::WriteAllLines($out, $buf, $enc)
  "{0,-10} {1,-10} translated {2,5}, new {3,5}, obsolete {4,4}" -f $code, $kind, $kept, $added, $obsolete
}

$script:notes = (New-Map); $script:head = $null
if ($New) {
  $dir = Join-Path $Lang $New
  foreach ($k in $kinds) {
    $out = Join-Path $dir "$k.po"
    if (Test-Path $out) { "exists, not changed: $out"; continue }
    Write-Lang $New $k $null $out
  }
}
if ($Update) {
  $codes = if ($Update -eq 'all') { Get-ChildItem $Lang -Directory | ? { $_.Name -ne 'templates' } | % { $_.Name } } else { @($Update) }
  foreach ($code in $codes) {
    foreach ($k in $kinds) {
      $out = Join-Path $Lang "$code\$k.po"
      $keep = (New-Map); $script:notes = (New-Map); $script:head = $null
      # the translator's own header comments are kept (the launcher reads "DRAFT" there); a header
      # collapsed into one line by older versions of this tool is rebuilt
      if (Test-Path $out) {
        $top = @([IO.File]::ReadAllLines($out, $enc) | % { $_ } | Select-Object -First 50)
        $n = 0; while ($n -lt $top.Count -and $top[$n].StartsWith('#')) { $n++ }
        if ($n -gt 0 -and -not ($top[0..($n - 1)] -match 'msgid')) { $script:head = [string[]]$top[0..($n - 1)] }
      }
      if (Test-Path $out) { foreach ($e in (Read-Po $out)) { if ($e.Id -ne '' -and -not $e.Fuzzy) { $keep[($e.Ctx + $sep + $e.Id)] = $e.Str; if ($e.Notes.Count) { $script:notes[($e.Ctx + $sep + $e.Id)] = $e.Notes } } } }
      Write-Lang $code $k $keep $out
    }
  }
}
if (-not $New -and -not $Update) { "usage: lang-tool.ps1 -New <code> | -Update <code>|all" }
