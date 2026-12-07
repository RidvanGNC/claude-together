# The map of the gated sites: the three sites at several hours, the gate with its barrier, a garage and a villa inside; checks the way in and the way out.
# Usage: powershell -File tools\dev\sites.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\sites"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\siteshome"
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
function Hour($h) { $v.Freeze((New-Object DateTime 2026,6,15).AddHours($h), 5000) }
function Near($place, $zoom) {
  $wa.GetMethod('ShowAnnexPlace').Invoke($null, [object[]]@([int]$place))
  for ($k = 1; $k -lt $zoom; $k++) { $wa.GetMethod('ZoomAnnex').Invoke($null, [object[]]@([int]1, [Drawing.Point]::new(640, 400))) }
}
function Pan($i, $j, $zoom) {
  $wa.GetField('annexZoom', $bf).SetValue($null, [int]$zoom)
  $wa.GetField('annexPanX', $bf).SetValue($null, [double](($i - $j) * 24))
  $wa.GetField('annexPanY', $bf).SetValue($null, [double](($i + $j) * 12 - 96 * 12))
}
Hour 13
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('sites'); $v.Simulate(2)
Shot 'overview'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 2) "the houses, blocks and garages have bubbles ($($enters.Count))"
Near 0 1; $v.Simulate(1); Shot 'villapark'
Near 1 1; $v.Simulate(1); Shot 'residence'
Near 2 1; $v.Simulate(1); Shot 'townhouse'
foreach ($spec in @(@(44, 23, 'gate-a'), @(51, 70, 'gate-b'), @(51, 25, 'gate-c'))) {
  foreach ($t in 0, 1, 2, 3) { Pan $spec[0] $spec[1] 2; $v.Simulate(1.0 + $t * 7); }
  Pan $spec[0] $spec[1] 2; $v.Simulate(0.5); Shot $spec[2]
}
Pan 12 33 2; $v.Simulate(1); Shot 'pool'
Pan 40 13 2; $v.Simulate(1); Shot 'court'
Hour 20
Near 0 1; $v.Simulate(1); Shot 'villapark-evening'
Hour 23.5
Near 0 1; $v.Simulate(1); Shot 'villapark-night'
Hour 13
foreach ($spec in @(@('home:400', 11), @('home:500', 19), @('home:600', 3), @('garage:1', 18), @('garage:4', 10), @('garage:2', 8))) {
  Hour $spec[1]
  $v.ShowRoom($spec[0]); $v.Simulate(8)
  Shot ($spec[0] -replace ':', '') 
}
Check ($v.Indoors) "a house and a garage can be shown"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
