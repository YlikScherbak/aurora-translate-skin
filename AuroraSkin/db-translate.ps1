# Writes the translation of game database texts (lang\db.<lang>.po) into AuroraDB.db, or puts the
# English back with -Restore. Each entry: msgctxt "Table.Column", msgid = English, msgstr = text
# to store (the first variant if it has several). Values are replaced by value, so rows the game
# copied into a running game (FCT_*) are covered too, and running it twice changes nothing.
#
#   .\db-translate.ps1 -Lang ru            translate
#   .\db-translate.ps1 -Lang ru -Restore   back to English
#   .\db-translate.ps1 -Lang ru -WhatIf    only count what would change
#
# The game must be closed. Before the first change of a run the database is copied to
# _backup\AuroraDB.<date>.db. ASCII-only script (PowerShell 5.1).
param([string]$Lang = "ru", [switch]$Restore, [switch]$WhatIf, [string]$Db = "")
$ErrorActionPreference = 'Stop'
$game = Split-Path $PSScriptRoot -Parent
if (-not $Db) { $Db = Join-Path $game "AuroraDB.db" }
$po = Join-Path $game "lang\db.$Lang.po"
if (-not (Test-Path $po)) { throw "no $po" }
if (-not $WhatIf -and (Get-Process Aurora -ErrorAction SilentlyContinue)) { throw "Aurora is running: close the game first" }

# --- read the .po (msgctxt / msgid / msgstr, single-line strings) ---
function Unq([string]$s) { $s.Replace('\"', '"').Replace('\n', "`n").Replace('\\', '\') }
$entries = @(); $ctx = $null; $id = $null
foreach ($l in [IO.File]::ReadAllLines($po, (New-Object Text.UTF8Encoding $false))) {
  if ($l -match '^msgctxt "(.*)"$') { $ctx = Unq $Matches[1] }
  elseif ($l -match '^msgid "(.*)"$') { $id = Unq $Matches[1] }
  elseif ($l -match '^msgstr "(.*)"$') {
    $s = Unq $Matches[1]
    if ($ctx -and $id -and $s -ne '') {
      $first = ($s -split '(?<!\|)\|(?!\|)')[0].Replace('||', '|')
      $p = $ctx.Split('.')
      $entries += New-Object psobject -Property @{ Table = $p[0]; Column = $p[1]; En = $id; Tr = $first }
    }
    $ctx = $null; $id = $null
  }
}
"entries in ${po}: $($entries.Count)"

[void][Reflection.Assembly]::UnsafeLoadFrom((Join-Path $game "System.Data.SQLite.dll"))
if (-not $WhatIf) {
  $bdir = Join-Path $game "_backup"; New-Item -ItemType Directory -Force $bdir | Out-Null
  $copy = Join-Path $bdir ("AuroraDB." + (Get-Date -Format 'yyyyMMdd-HHmmss') + ".db")
  Copy-Item $Db $copy; "backup: $copy"
}
$cn = New-Object System.Data.SQLite.SQLiteConnection("Data Source=$Db;" + $(if ($WhatIf) { "Read Only=True;" } else { "" }))
$cn.Open()
# The untouched English database (if present) lets a changed translation replace the older one.
$origDb = Join-Path $game "_backup\AuroraDB.db.orig"
$orig = (Test-Path $origDb) -and ($Db -ne $origDb)
if ($orig) { $a = $cn.CreateCommand(); $a.CommandText = "ATTACH DATABASE @p AS orig"; [void]$a.Parameters.AddWithValue("@p", $origDb); [void]$a.ExecuteNonQuery() }
$tx = if ($WhatIf) { $null } else { $cn.BeginTransaction() }
$byCtx = @{}; $total = 0
try {
  foreach ($e in $entries) {
    if ($e.En -ceq $e.Tr) { continue }   # kept as is (names, fictional gases): nothing to write
    $from =if ($Restore) { $e.Tr } else { $e.En }
    $to = if ($Restore) { $e.En } else { $e.Tr }
    $cmd = $cn.CreateCommand()
    if ($WhatIf) { $cmd.CommandText = "SELECT COUNT(*) FROM [$($e.Table)] WHERE [$($e.Column)] = @from" }
    else { $cmd.Transaction = $tx; $cmd.CommandText = "UPDATE [$($e.Table)] SET [$($e.Column)] = @to WHERE [$($e.Column)] = @from"; [void]$cmd.Parameters.AddWithValue("@to", $to) }
    [void]$cmd.Parameters.AddWithValue("@from", $from)
    $n = if ($WhatIf) { [int]$cmd.ExecuteScalar() } else { $cmd.ExecuteNonQuery() }
    if ($orig -and -not $WhatIf) {
      # rows of the original database whose text holds an older translation (changed in the .po
      # since the last run): found by rowid in the untouched backup
      $c2 = $cn.CreateCommand(); $c2.Transaction = $tx
      $c2.CommandText = "UPDATE [$($e.Table)] SET [$($e.Column)] = @to WHERE [$($e.Column)] <> @to AND rowid IN (SELECT rowid FROM orig.[$($e.Table)] WHERE [$($e.Column)] = @en)"
      [void]$c2.Parameters.AddWithValue("@to", $to); [void]$c2.Parameters.AddWithValue("@en", $e.En)
      $n += $c2.ExecuteNonQuery()
    }
    $k = "$($e.Table).$($e.Column)"; $byCtx[$k] = [int]$byCtx[$k] + $n; $total += $n
  }
  if ($tx) { $tx.Commit() }
} catch { if ($tx) { $tx.Rollback() }; throw }
finally { $cn.Close() }
foreach ($k in $byCtx.Keys | Sort-Object) { "{0,-40} {1} rows" -f $k, $byCtx[$k] }
"{0}: {1} rows{2}" -f $(if ($Restore) { "restored" } else { "translated" }), $total, $(if ($WhatIf) { " (dry run)" } else { "" })
