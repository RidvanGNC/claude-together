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
foreach ($k in 0, 1, 2, 3) { $v.EnterRoom("entrance:$k"); }
$v.ShowRoom('entrance:0'); $v.Simulate(3); Shot 'entrance0'
foreach ($spec in @(@('home:0', 11), @('home:1', 19), @('home:3', 3), @('home:102', 8), @('home:202', 21), @('home:305', 12))) {
  Hour $spec[1]
  $v.ShowRoom($spec[0]); $v.Simulate(5)
  Shot ("flat-" + ($spec[0] -replace ':', '') + "-h" + $spec[1])
}
Check ($v.Indoors) "a flat can be shown"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
