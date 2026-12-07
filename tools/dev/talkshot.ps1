# Feelings in bubbles outside the office: the street, a map of new places and a room. Finds a moment when somebody talks and saves a picture.
# Usage: powershell -File tools\dev\talkshot.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\talk"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\talkhome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_MAP_SEED = '0'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$asm.GetType('ClaudeTogether.Loc').GetField('Lang', $bf).SetValue($null, $Lang)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$v.Width = 1280; $v.Height = 800
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
function Compose() { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null) }
function Shot($name) { Compose; $pic = $vt.GetMethod('Picture').Invoke($v, $null); $pic.Save("$Out-$name.png"); $pic.Dispose() }
function Bubbles() {
  $n = 0
  foreach ($b in $wa.GetField('chatOut', $bf).GetValue($null)) { if ($b.Age -gt 0.5 -and $b.Left -gt 0.8) { $n++ } }
  $n
}
function Pan($i, $j, $zoom) {
  $wa.GetField('annexZoom', $bf).SetValue($null, [int]$zoom)
  $wa.GetField('annexPanX', $bf).SetValue($null, [double](($i - $j) * 24))
  $wa.GetField('annexPanY', $bf).SetValue($null, [double](($i + $j) * 12 - 96 * 12))
}
# looks for a second at which a bubble stands in the picture, then saves it
function FindAndShot($name, $day, $from, $to, $step) {
  for ($s = $from; $s -lt $to; $s += $step) {
    $v.Freeze((New-Object DateTime 2026,6,15).AddSeconds($day * 3600 + $s), 5000)
    Compose
    if ((Bubbles) -ge 1) { Shot $name; return $true }
  }
  return $false
}
$v.Freeze((New-Object DateTime 2026,6,15).AddHours(13), 5000)
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
# the street
$v.Simulate(30)
Check (FindAndShot 'street' 13 0 1500 2) "somebody in the street shows a feeling"
# the map of the new places, round the clock tower and the square
$v.EnterSheet('main'); $v.Simulate(2)
$wa.GetMethod('ShowAnnexPlace').Invoke($null, [object[]]@([int]0))
Check (FindAndShot 'square' 13 0 900 1.5) "somebody on the square of the new places shows a feeling"
# the gated sites
$v.EnterSheet('sites'); $v.Simulate(2)
$wa.GetMethod('ShowAnnexPlace').Invoke($null, [object[]]@([int]0))
Check (FindAndShot 'sites' 17 0 900 1.5) "somebody in the gated sites shows a feeling"
# a room
$v.ShowRoom('Bank'); $v.Simulate(2)
$found = $false
for ($k = 0; $k -lt 400 -and -not $found; $k++) {
  $v.Simulate(3)
  $life = $vt.GetField('room', $bf).GetValue($v)
  foreach ($p in $life.People) { if ($p.Showing.ToString() -ne 'None') { $found = $true } }
}
if ($found) { Shot 'bank' }
Check $found "somebody in the bank shows a feeling"
# the mosque stays quiet
$v.ShowRoom('Mosque'); $v.Simulate(60)
$life = $vt.GetField('room', $bf).GetValue($v)
$any = $false
foreach ($p in $life.People) { if ($p.Showing.ToString() -ne 'None') { $any = $true } }
Check (-not $any) "nobody in the mosque shows a bubble"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
