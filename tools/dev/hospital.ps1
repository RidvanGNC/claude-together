# The city hospital: the grounds, the front door, the emergency bay with the ambulance and its crew, the taxis, the helicopter, and the three floors inside at several hours.
# Usage: powershell -File tools\dev\hospital.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\hospital"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\hospitalhome"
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
Near 3 1; $v.Simulate(1); Shot 'hospital'
Pan 70 30 1; $v.Simulate(1); Shot 'hospital-bubble'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the hospital has a bubble ($($enters.Count))"
Pan 70 36 2; $v.Simulate(1); Shot 'front'
Pan 62 40 2; $v.Simulate(1); Shot 'garden'
Pan 82 42 2; $v.Simulate(1); Shot 'lot'
Pan 88 20 2; $v.Simulate(1); Shot 'er-bay'
Pan 90 8 2; $v.Simulate(1); Shot 'pad'
Pan 68 8 2; $v.Simulate(1); Shot 'wards'
# the cycle: 600 s, the ambulance of a round shows 30 s into it; a taxi 130 s; the helicopter at 120 s of 1800
$at = 10 * 3600
foreach ($step in @(@(36, 'amb-drive'), @(43, 'amb-stop'), @(50, 'crew-walk'), @(58, 'crew-in'), @(75, 'amb-dwell'), @(96, 'amb-leave'))) {
  $v.Freeze((New-Object DateTime 2026,6,15).AddSeconds($at + $step[0]), 5000)
  Pan 88 24 2; $v.Simulate(1); Shot $step[1]
}
foreach ($step in @(@(138, 'taxi-in'), @(145, 'taxi-pax'), @(152, 'taxi-walk'))) {
  $v.Freeze((New-Object DateTime 2026,6,15).AddSeconds($at + $step[0]), 5000)
  Pan 70 40 2; $v.Simulate(1); Shot $step[1]
}
foreach ($step in @(@(127, 'heli-land'), @(145, 'heli-slow'), @(190, 'heli-stand'), @(218, 'heli-start'), @(224, 'heli-away'))) {
  $v.Freeze((New-Object DateTime 2026,6,15).AddSeconds($at + $step[0]), 5000)
  Pan 90 10 2; $v.Simulate(1); Shot $step[1]
}
Hour 20.5
Near 3 1; $v.Simulate(1); Shot 'hospital-evening'
Hour 23.5
Pan 78 28 2; $v.Simulate(1); Shot 'hospital-night'
Pan 88 20 2; $v.Simulate(1); Shot 'er-night'
foreach ($floor in 0..2) {
  foreach ($spec in @(@(11, 'morning'), @(14, 'afternoon'))) {
    Hour $spec[0]
    $v.ShowRoom("hospital:$floor"); $v.Simulate(40)
    Shot ("inside$floor-" + $spec[1])
  }
}
Hour 23
$v.ShowRoom('hospital:0'); $v.Simulate(40); Shot 'inside0-night'
$v.ShowRoom('hospital:2'); $v.Simulate(40); Shot 'inside2-night'
Check ($v.Indoors) "the hospital can be shown inside"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
