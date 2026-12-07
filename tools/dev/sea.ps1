# The sea front: the ferry coming in, lying at the pier, its passengers and leaving, the lighthouse, the anglers, and the pier hall inside.
# Usage: powershell -File tools\dev\sea.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Lang en|tr]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\sea"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\seahome"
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
function At($h, $s) { $v.Freeze((New-Object DateTime 2026,6,15).AddHours($h).AddSeconds($s), 5000) }
function Pan($i, $j, $zoom) {
  $wa.GetField('annexZoom', $bf).SetValue($null, [int]$zoom)
  $wa.GetField('annexPanX', $bf).SetValue($null, [double](($i - $j) * 24))
  $wa.GetField('annexPanY', $bf).SetValue($null, [double](($i + $j) * 12 - 96 * 12))
}
At 12 0
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('sea'); $v.Simulate(2)
At 12 45; Pan 24 46 0; Shot 'far'
At 12 45; Pan 14 42 1; Shot 'pier'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the ferry house has a bubble ($($enters.Count))"
At 12 14; Pan 12 56 1; Shot 'coming'
At 12 34.5; Pan 12 47 2; Shot 'ropes'
At 12 44; Pan 13 46 2; Shot 'landing'
At 12 64; Pan 14 45 2; Shot 'boarding'
At 12 100; Pan 12 52 1; Shot 'leaving'
At 12 45; Pan 34 40 2; Shot 'anglers'
At 12 45; Pan 36 62 2; Shot 'lighthouse'
At 12 45; Pan 5 34 2; Shot 'tea'
$watch = [Diagnostics.Stopwatch]::StartNew()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures of the map: $($watch.ElapsedMilliseconds) ms"
At 21.5 45; Pan 14 44 1; Shot 'pier-night'
At 21.5 45; Pan 28 56 0; Shot 'far-night'
# the port: a container ship (comes, lies, leaves), a tanker and a bulk carrier
At 12 30; Pan 50 70 0; Shot 'port-coming'
At 12 82; Pan 50 62 0; Shot 'port-tugs'
At 12 200; Pan 58 56 0; Shot 'port-working'
At 12 200; Pan 54 54 1; Shot 'port-near'
At 12 200; Pan 52 70 1; Shot 'port-aft'
At 12 440; Pan 50 66 0; Shot 'port-leaving'
# the container yard: the great cranes, the carriers, the yard cranes, the straddle carrier and the reach stacker
At 12 196; Pan 55 54 2; Shot 'yard-ship'
At 12 202; Pan 62 62 2; Shot 'yard-quay'
At 12 208; Pan 73 58 2; Shot 'yard-stacks'
At 12 300; Pan 60 60 1; Shot 'yard-loading'
At 12 200; Pan 84 58 1; Shot 'yard-straddle'
At 12 21; Pan 69 74 2; Shot 'yard-stacker'
At 22 200; Pan 62 58 1; Shot 'yard-night'
# the landward side: lorries, gate, weighbridge, customs, warehouses, control tower
At 12 10; Pan 76 36 0; Shot 'land-all'
At 12 10; Pan 82 31 1; Shot 'land-gate'
At 12 10; Pan 68 33 1; Shot 'land-dock'
At 12 19; Pan 63 34 2; Shot 'land-customs'
At 12 19; Pan 90 37 1; Shot 'land-office'
At 12 200; Pan 59 50 2; Shot 'land-lashers'
At 22.5 10; Pan 76 36 0; Shot 'land-night'
At 12 680; Pan 56 60 1; Shot 'port-tanker'
At 12 1640; Pan 54 58 1; Shot 'port-bulk'
At 21.5 200; Pan 58 56 0; Shot 'port-night'
Pan 58 56 0; $watch.Restart()
for ($k = 0; $k -lt 20; $k++) { At 12 (200 + $k * 0.07); Compose }
"20 pictures of the port: $($watch.ElapsedMilliseconds) ms"
foreach ($spec in @(@(8, 44, 'landing'), @(8, 64, 'boarding'), @(22, 10, 'night'))) {
  At $spec[0] $spec[1]
  $v.ShowRoom('pier:0'); $v.Simulate(40); Shot ("inside-" + $spec[2])
}
Check ($v.Indoors) "the pier hall can be shown inside"
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$room = $vt.GetField('room', $bf).GetValue($v)
$r = $room.GetType().GetField('Room', $bf).GetValue($room)
At 8 64; $v.Simulate(5)
$wa.GetMethod('ZoomRoom').Invoke($null, [object[]]@($r, [int]1, [Drawing.Point]::new(330, 300))); Shot 'near-left'
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$wa.GetMethod('ZoomRoom').Invoke($null, [object[]]@($r, [int]1, [Drawing.Point]::new(900, 330))); Shot 'near-right'
$wa.GetMethod('ResetRoomView').Invoke($null, $null)
$watch.Restart()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures of the hall: $($watch.ElapsedMilliseconds) ms"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
