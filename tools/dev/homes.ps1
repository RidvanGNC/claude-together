# The map of homes: the blocks of flats from outside, the entrance of a block and the flats inside, at several hours; checks the way in and the way out.
# Usage: powershell -File tools\dev\homes.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\homes"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\homeshome"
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
Hour 11
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('living'); $v.Simulate(1.5)
Shot 'map'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the blocks of flats have a bubble to go in by ($($enters.Count))"
foreach ($e in $enters) { Check ($e.Value -like 'entrance:*') "a bubble leads to an entrance ($($e.Value))" }
$pt = [Drawing.Point]::new([int]($enters[0].Key.X + 4), [int]($enters[0].Key.Y + 4))
$got = $wa.GetMethod('AnnexEnterAt').Invoke($null, [object[]]@($pt))
Check ($got -eq $enters[0].Value) "a click on the bubble finds the room"
$v.EnterRoom($got); $v.Simulate(1.5)
Check ($v.Indoors) "the entrance of the block is entered from the map"
Shot 'entrance'
foreach ($k in 0, 1, 2, 3) { $v.ShowRoom("entrance:$k"); $v.Simulate(3); Shot "entrance$k" }
# the floors of a block: the buttons, the stair, and the way out of a flat onto its own landing
$variant = $vt.GetField('roomVariant', $bf)
$roomField = $vt.GetField('room', $bf)
function Click($pt) { Compose; [void]$vt.GetMethod('RoomClick', $bf).Invoke($v, [object[]]@($pt)); $v.Simulate(1.5); Compose }
function PortalPoint($kind) {
  Compose
  $r = $roomField.GetValue($v).Room
  $find = $wa.GetMethod('RoomPortalAt', $bf)
  for ($y = 0; $y -lt 400; $y += 4) { for ($x = 0; $x -lt 640; $x += 4) {
    $pt = [Drawing.Point]::new($x, $y)
    $p = $find.Invoke($null, [object[]]@($r, $pt))
    if ($p -ne $null -and $p.GetType().GetField('Thing', $bf).GetValue($p) -ne $null -and $p.GetType().GetField('Thing', $bf).GetValue($p).Kind -eq $kind) { return $pt }
  } }
  return $null
}
$v.ShowRoom('entrance:0'); $v.Simulate(1); Compose
$button = $vt.GetMethod('FloorButton', $bf).Invoke($v, [object[]]@([int]2))
Click ([Drawing.Point]::new($button.X + 4, $button.Y + 4))
Check ($variant.GetValue($v) -eq 200) "a floor button leads to that floor ($($variant.GetValue($v)))"
Shot 'floor2'
$pt = PortalPoint 340
Check ($pt -ne $null) "the flight up can be clicked"
if ($pt -ne $null) { Click $pt; Check ($variant.GetValue($v) -eq 300) "the flight up leads a floor up ($($variant.GetValue($v)))" }
$pt = PortalPoint 341
Check ($pt -ne $null) "the flight down can be clicked"
if ($pt -ne $null) { Click $pt; Check ($variant.GetValue($v) -eq 200) "the flight down leads a floor down ($($variant.GetValue($v)))" }
$pt = PortalPoint 25
Check ($pt -ne $null) "the lift can be clicked"
if ($pt -ne $null) { Click $pt; Check ($variant.GetValue($v) -eq 0) "the lift leads to the ground floor ($($variant.GetValue($v)))" }
$homeType = $asm.GetType('ClaudeTogether.HomeInterior')
$key = 205
$landing = $homeType.GetMethod('LandingOf', $bf).Invoke($null, [object[]]@([int]$key))
$v.ShowRoom("home:$key"); $v.Simulate(1); Compose
$way = $vt.GetMethod('WayIn', $bf).Invoke($null, [object[]]@($roomField.GetValue($v).Room))
[void]$vt.GetMethod('GoThrough', $bf).Invoke($v, [object[]]@($way)); $v.Simulate(1.5); Compose
Check ($variant.GetValue($v) -eq $landing) "leaving flat $key leads to its own landing ($($variant.GetValue($v)) of $landing)"
Shot 'flatlanding'
$v.Width = 760; $v.Height = 470
$v.ShowRoom('entrance:2'); $v.Simulate(1); Shot 'small'
$v.Width = 1280; $v.Height = 800
foreach ($spec in @(@('home:0', 11), @('home:1', 19), @('home:3', 3), @('home:102', 8), @('home:202', 21), @('home:305', 12))) {
  Hour $spec[1]
  $v.ShowRoom($spec[0]); $v.Simulate(5)
  Shot ("flat-" + ($spec[0] -replace ':', '') + "-h" + $spec[1])
}
Check ($v.Indoors) "a flat can be shown"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
