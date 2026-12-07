# The railway station on map D: the square outside, the hall and the platforms inside at several hours.
# Usage: powershell -File tools\dev\station.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\station"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\stationhome"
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
  $wa.GetField('annexPanY', $bf).SetValue($null, [double](($i + $j) * 12 - 64 * 12))
}
Hour 12
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('transport'); $v.Simulate(2)
Pan 24 24 0; $v.Simulate(1); Shot 'far'
Pan 16 20 1; $v.Simulate(1); Shot 'front'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the station has a bubble ($($enters.Count))"
Pan 15 24 2; $v.Simulate(1); Shot 'doors'
Pan 26 21 2; $v.Simulate(1); Shot 'tower'
$v.Simulate(9); Pan 13 27 2; Shot 'rank'
Pan 48 15 1; Shot 'park'
$watch = [Diagnostics.Stopwatch]::StartNew()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures of the map: $($watch.ElapsedMilliseconds) ms"
Hour 21.5
Pan 16 20 1; $v.Simulate(1); Shot 'front-night'
foreach ($spec in @(@(8.3, 'morning'), @(22, 'night'))) {
  Hour $spec[0]
  foreach ($k in 0, 1) { $v.ShowRoom("station:$k"); $v.Simulate(40); Shot ("inside$k-" + $spec[1]) }
}
Check ($v.Indoors) "the station can be shown inside"
Hour 8.3
$v.ShowRoom('station:1')
$floors = $vt.GetField('station', $bf).GetValue($v)
$time = $floors.GetType().GetField('Time', $bf).GetValue($floors)
# wait for a train to stand with its doors open
$wait = (80 - ($time % 80) + 18) % 80
$v.Simulate([int]$wait); Shot 'platform-train'
$v.Simulate(40); Shot 'platform-other'
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$room = $vt.GetField('room', $bf).GetValue($v)
$r = $room.GetType().GetField('Room', $bf).GetValue($room)
$wa.GetMethod('ZoomRoom').Invoke($null, [object[]]@($r, [int]1, [Drawing.Point]::new(400, 330))); Shot 'platform-near'
$v.ShowRoom('station:0'); $v.Simulate(30)
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$room = $vt.GetField('room', $bf).GetValue($v)
$r = $room.GetType().GetField('Room', $bf).GetValue($room)
$wa.GetMethod('ZoomRoom').Invoke($null, [object[]]@($r, [int]1, [Drawing.Point]::new(640, 300))); Shot 'hall-near'
$watch.Restart()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures of the hall: $($watch.ElapsedMilliseconds) ms"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
