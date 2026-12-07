# Opens every toolbar window through the skin API, visits every tab, saves PNGs, closes the window,
# then prints the skin log lines about translations that do not fit. ASCII-only script.
param([string]$SkinArgs = "--api --lang=ru", [string]$Tag = "ru", [string[]]$Only = @())
$d = Split-Path $MyInvocation.MyCommand.Path
$shots = Join-Path $d "shots-$Tag"; New-Item -ItemType Directory -Force $shots | Out-Null
$b = "http://127.0.0.1:47100"
$log = "C:\Games\Aurora\AuroraSkin.log"
$logStart = if (Test-Path $log) { (Get-Item $log).Length } else { 0 }

function Get([string]$u) { (Invoke-WebRequest "$b$u" -UseBasicParsing -TimeoutSec 30).Content }
function Post([string]$u) { try { (Invoke-WebRequest -Method Post "$b$u" -UseBasicParsing -TimeoutSec 30).Content } catch { "ERR " + $_.ErrorDetails.Message } }
function Forms { (Get "/forms" | ConvertFrom-Json) }
function CloseDialogs { foreach ($x in @(Get "/dialogs" | ConvertFrom-Json | % { $_ } | ? { $_.id })) { "  dialog: $($x.title): $($x.message)"; Post "/dialogs/$($x.id)/click?button=$($x.buttons[0])" | Out-Null } }

Get-Process Aurora -ErrorAction SilentlyContinue | Stop-Process -Force; Start-Sleep 1
Start-Process "C:\Games\Aurora\AuroraSkin.exe" -ArgumentList $SkinArgs -WorkingDirectory "C:\Games\Aurora"
for ($i = 0; $i -lt 60; $i++) { Start-Sleep 1; try { Get "/health" | Out-Null; if ((Forms | ? { $_.name -eq 'TacticalMap' })) { break } } catch {} }
Start-Sleep 4

$buttons = 'Colony','Industry','Mining','Research','Wealth','Class','Project','Fleet','MissileDesign','Turret','GroundForces',
           'Commanders','Medals','Race','System','Galactic','Comparison','Intelligence','Technology','Survey','Sector','Events'
if ($Only.Count) { $buttons = $Only }
$seen = @{}
foreach ($bt in $buttons) {
  $before = @(Forms | % { $_.id })
  $r = Post "/forms/TacticalMap/controls/cmdToolbar$bt/click"
  Start-Sleep 3
  CloseDialogs
  $new = @(Forms | ? { $before -notcontains $_.id })
  if (-not $new.Count) { "$bt -> no new window ($r)"; continue }
  foreach ($f in $new) {
    if ($seen[$f.name]) { "$bt -> $($f.name) (already visited)"; Post "/forms/$($f.id)/close" | Out-Null; Start-Sleep 1; continue }
    $seen[$f.name] = 1
    "$bt -> $($f.name)"
    Invoke-WebRequest "$b/forms/$($f.id)/png" -UseBasicParsing -OutFile "$shots\$($f.name)-0.png"
    $tree = Get "/forms/$($f.id)"
    foreach ($line in ($tree -split "`n")) {
      if ($line -match '^\s{2}Tabs (\S+) tab=".*" of \[(.*)\]$') {
        $tc = $matches[1]; $count = ($matches[2] -split ', ').Count
        for ($t = 0; $t -lt $count; $t++) {
          Post "/forms/$($f.id)/controls/$tc/select?index=$t" | Out-Null; Start-Sleep -Milliseconds 1500
          CloseDialogs
          Invoke-WebRequest "$b/forms/$($f.id)/png" -UseBasicParsing -OutFile "$shots\$($f.name)-$tc-$t.png"
        }
      }
    }
    Post "/forms/$($f.id)/close" | Out-Null; Start-Sleep 1; CloseDialogs
  }
}
"--- skin log (new lines about fitting):"
if (Test-Path $log) {
  $fs = [IO.File]::Open($log, 'Open', 'Read', 'ReadWrite'); $fs.Seek($logStart, 'Begin') | Out-Null
  $txt = (New-Object IO.StreamReader($fs, [Text.Encoding]::UTF8)).ReadToEnd(); $fs.Close()
  $txt -split "`n" | ? { $_ -match 'does not fit|need shorter|exception|error' } | Sort-Object -Unique
}
