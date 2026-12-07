# The zoo: the gate, the habitats, feeding time, the keepers in the morning, the little train, the houses, by day and by night.
# Usage: powershell -File tools\dev\zoo.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Lang en|tr]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\zoo"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\zoohome"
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
function Compose() { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null) }
function Shot($name) { Compose; $pic = $vt.GetMethod('Picture').Invoke($v, $null); $pic.Save("$Out-$name.png"); $pic.Dispose() }
function At($h, $s) { $v.Freeze((New-Object DateTime 2026,6,15).AddHours($h).AddSeconds($s), 5000) }
function Pan($i, $j, $zoom) {
  $wa.GetField('annexZoom', $bf).SetValue($null, [int]$zoom)
  $wa.GetField('annexPanX', $bf).SetValue($null, [double](($i - $j) * 24))
  $wa.GetField('annexPanY', $bf).SetValue($null, [double](($i + $j) * 12 - 104 * 12))
}
At 12 0
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$watch = [Diagnostics.Stopwatch]::StartNew()
$v.EnterSheet('zoo'); $v.Simulate(2); Compose
"first picture: $($watch.ElapsedMilliseconds) ms"
At 12 30; Pan 52 52 0; Shot 'far'
At 12 30; Pan 49 90 1; Shot 'gate'
At 12 30; Pan 27 24 1; Shot 'savanna'
At 12 30; Pan 22 28 2; Shot 'savanna-near'
At 12 405; Pan 61 24 1; Shot 'lions-feeding'
At 12 405; Pan 61 32 2; Shot 'lions-near'
At 12 100; Pan 80 22 1; Shot 'hippos'
At 12 100; Pan 17 50 1; Shot 'monkeys'
At 12 100; Pan 37 50 1; Shot 'flamingos'
At 12 100; Pan 61 50 1; Shot 'tigers'
At 12 100; Pan 80 50 1; Shot 'bears'
At 12 100; Pan 18 78 1; Shot 'penguins'
At 12 100; Pan 18 82 2; Shot 'penguins-near'
At 12 100; Pan 37 80 1; Shot 'camels-deer'
At 12 100; Pan 59 72 1; Shot 'houses-west'
At 12 100; Pan 77 78 1; Shot 'houses-east'
At 12 100; Pan 85 72 2; Shot 'tortoises'
At 12 20; Pan 8 80 2; Shot 'train-west'
At 12 70; Pan 46 8 1; Shot 'train-north'
At 8 0; Pan 34 14 2; Shot 'morning'
# the class on its trip, followed to wherever its teacher is
$show = $asm.GetType('ClaudeTogether.ZooShow')
foreach ($after in 60, 140) {
  $when = 9.5 * 3600 + $after; $who = $show.GetMethod('Pupil', $bf).Invoke($null, @([int]0, [double]$when))
  At 0 $when; Pan ([double]$who.GetType().GetField('I', $bf).GetValue($who)) ([double]$who.GetType().GetField('J', $bf).GetValue($who)) 3; Shot "school-$after"
}
Pan 27 24 0; $watch.Restart()
for ($k = 0; $k -lt 20; $k++) { At 12 (30 + $k * 0.07); Compose }
"20 pictures of the zoo, zoomed out: $($watch.ElapsedMilliseconds) ms"
Pan 27 24 1; $watch.Restart()
for ($k = 0; $k -lt 20; $k++) { At 12 (30 + $k * 0.07); Compose }
"20 pictures of the zoo, usual: $($watch.ElapsedMilliseconds) ms"
At 21.5 0; Pan 52 52 0; Shot 'far-night'
At 21.5 0; Pan 62 74 1; Shot 'houses-night'
# the houses from inside (a window large enough for the whole room)
$v.Width = 2000; $v.Height = 1160
$names = 'reptiles', 'aquarium', 'aviary', 'clinic', 'shop'
for ($k = 0; $k -lt 5; $k++) {
  At 12 20; $watch.Restart(); $v.ShowRoom("zoohouse:$k"); $v.Simulate(25); Compose
  "inside $($names[$k]): $($watch.ElapsedMilliseconds) ms"
  Shot "inside-$($names[$k])"
  $v.Simulate(20); Shot "inside-$($names[$k])-later"
  # dragged down so that the far walls are in view
  $wa.GetField('roomPanY', $bf).SetValue($null, [double](-150)); Shot "inside-$($names[$k])-walls"
  $wa.GetField('roomPanY', $bf).SetValue($null, [double]0)
}
At 21.5 0; $v.ShowRoom('zoohouse:1'); $v.Simulate(20); Shot 'inside-aquarium-night'
"pictures $Out-*.png"
