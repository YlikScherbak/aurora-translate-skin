# Dumps the full control tree (all tabs, hidden controls, list items) of the main window and of every
# window opened from its toolbar, through the skin API. Expects the game running with --api.
# Output: one text file per window in -Out. ASCII-only script.
param([string]$Out = "$PSScriptRoot\dumps",
      [string[]]$Buttons = @('Colony','Industry','Mining','Research','Wealth','Class','Project','Fleet','MissileDesign','Turret',
                             'GroundForces','Commanders','Medals','Race','System','Galactic','Comparison','Intelligence',
                             'Technology','Survey','Sector','Events','Game'))
$b = "http://127.0.0.1:47100"
New-Item -ItemType Directory -Force $Out | Out-Null
function Get([string]$u) { (Invoke-WebRequest "$b$u" -UseBasicParsing -TimeoutSec 30).Content }
function Post([string]$u) { try { (Invoke-WebRequest -Method Post "$b$u" -UseBasicParsing -TimeoutSec 30).Content } catch { "ERR " + $_.ErrorDetails.Message } }
function Forms { (Get "/forms" | ConvertFrom-Json) }
function CloseDialogs { foreach ($x in @(Get "/dialogs" | ConvertFrom-Json | % { $_ } | ? { $_.id })) { "  dialog: $($x.title): $($x.message)"; Post "/dialogs/$($x.id)/click?button=$($x.buttons[0])" | Out-Null } }
function Dump([string]$id, [string]$name) {
  $t = Get "/forms/$id`?all=1&hidden=1&items=1&max=6"
  [IO.File]::WriteAllText("$Out\$name.txt", $t, (New-Object Text.UTF8Encoding $false))
}

Dump "TacticalMap" "TacticalMap"
$seen = @{ TacticalMap = 1 }
foreach ($bt in $Buttons) {
  $before = @(Forms | % { $_.id })
  $r = Post "/forms/TacticalMap/controls/cmdToolbar$bt/click"
  Start-Sleep 3
  CloseDialogs
  $new = @(Forms | ? { $before -notcontains $_.id })
  if (-not $new.Count) { "$bt -> no new window ($r)"; continue }
  foreach ($f in $new) {
    if ($seen[$f.name]) { "$bt -> $($f.name) (already dumped)" }
    else { $seen[$f.name] = 1; "$bt -> $($f.name) `"$($f.title)`""; Dump $f.id $f.name }
    Post "/forms/$($f.id)/close" | Out-Null; Start-Sleep 1; CloseDialogs
  }
}
