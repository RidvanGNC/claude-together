# The coach terminal on map D: the platforms with coaches coming and going, the depot, and the hall inside at several hours.
# Usage: powershell -File tools\dev\coach.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Lang en|tr]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\coach"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\coachhome"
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
function Pan($i, $j, $zoom) {
  $wa.GetField('annexZoom', $bf).SetValue($null, [int]$zoom)
  $wa.GetField('annexPanX', $bf).SetValue($null, [double](($i - $j) * 24))
  $wa.GetField('annexPanY', $bf).SetValue($null, [double](($i + $j) * 12 - 64 * 12))
}
Hour 12
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('transport'); $v.Simulate(2)
Pan 24 40 0; $v.Simulate(1); Shot 'far'
Pan 16 46 1; $v.Simulate(1); Shot 'terminal'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the terminal has a bubble ($($enters.Count))"
Pan 12 46 2; $v.Simulate(1); Shot 'bays'
$v.Freeze((New-Object DateTime 2026,6,15).AddHours(12).AddSeconds(22), 5000); Pan 7 51 2; Shot 'arriving'
$v.Freeze((New-Object DateTime 2026,6,15).AddHours(12).AddSeconds(3), 5000); Pan 7 51 2; Shot 'backing'
Hour 12.01; Pan 48 42 1; Shot 'depot'
$watch = [Diagnostics.Stopwatch]::StartNew()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures of the map: $($watch.ElapsedMilliseconds) ms"
Hour 21.5
Pan 16 46 1; $v.Simulate(1); Shot 'terminal-night'
foreach ($spec in @(@(8.3, 'morning'), @(22, 'night'))) {
  Hour $spec[0]
  $v.ShowRoom('coachhall:0'); $v.Simulate(40); Shot ("inside-" + $spec[1])
}
Check ($v.Indoors) "the terminal can be shown inside"
Hour 8.3
$v.ShowRoom('coachhall:0'); $v.Simulate(60)
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$room = $vt.GetField('room', $bf).GetValue($v)
$r = $room.GetType().GetField('Room', $bf).GetValue($room)
$wa.GetMethod('ZoomRoom').Invoke($null, [object[]]@($r, [int]1, [Drawing.Point]::new(330, 300))); Shot 'near-left'
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$wa.GetMethod('ZoomRoom').Invoke($null, [object[]]@($r, [int]1, [Drawing.Point]::new(900, 330))); Shot 'near-right'
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
function PanRoom($x, $y, $name) { $wa.GetMethod('ResetRoomView').Invoke($null, $null); $wa.GetField('roomPanX', $bf).SetValue($null, [double]$x); $wa.GetField('roomPanY', $bf).SetValue($null, [double]$y); Shot $name }
PanRoom -330 -90 'left-wall'
PanRoom 60 -170 'counters'
PanRoom 60 150 'front-side'
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$watch.Restart()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures of the hall: $($watch.ElapsedMilliseconds) ms"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
