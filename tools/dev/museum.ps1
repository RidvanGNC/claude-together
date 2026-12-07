# The museum district: the map, the museum, the sculpture garden, the park, the school bus and the class, and the inside of the museum at several hours.
# Usage: powershell -File tools\dev\museum.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\museum"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\museumhome"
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
$v.EnterSheet('civic'); $v.Simulate(2)
$wa.GetMethod('ResetAnnexView').Invoke($null, $null); $v.Simulate(1); Shot 'overview'
Pan 22 26 1; $v.Simulate(1); Shot 'museum'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the museum has a bubble ($($enters.Count))"
Near 1 1; $v.Simulate(1); Shot 'sculpture'
Near 2 1; $v.Simulate(1); Shot 'park'
Pan 22 30 2; $v.Simulate(1); Shot 'square'
Pan 32 31 2; $v.Simulate(1); Shot 'cafe'
Pan 22 62 2; $v.Simulate(1); Shot 'pond'
# the school bus: the cycle is 1800 s, the visit starts 200 s into it
$at = 10 * 3600
foreach ($step in @(@(215, 'bus-arrive'), @(260, 'bus-pupils'), @(330, 'class-walk'), @(600, 'class-in'), @(780, 'bus-leave'))) {
  $v.Freeze((New-Object DateTime 2026,6,15).AddSeconds($at + $step[0]), 5000)
  Pan 25 46 2; $v.Simulate(1); Shot $step[1]
}
Hour 20.5
Near 0 1; $v.Simulate(1); Shot 'museum-evening'
Hour 23.5
Near 0 1; $v.Simulate(1); Shot 'museum-night'
foreach ($spec in @(@(11, 'morning'), @(13, 'noon'), @(15, 'afternoon'), @(17.5, 'late'), @(21, 'night'))) {
  Hour $spec[0]
  $v.ShowRoom('museum:0'); $v.Simulate(40)
  Shot ('inside-' + $spec[1])
}
Check ($v.Indoors) "the museum can be shown inside"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
