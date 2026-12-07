# The great towers of map C: the whole district, each group near, by day, in the evening and at night.
# Usage: powershell -File tools\dev\towers.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\towers"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\towershome"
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
Hour 12
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('commerce'); $v.Simulate(2)
$watch = [Diagnostics.Stopwatch]::StartNew()
Pan 18 8 0; $v.Simulate(1); Shot 'west-far'
"first picture of the district: $($watch.ElapsedMilliseconds) ms"
Pan 72 10 0; $v.Simulate(1); Shot 'east-far'
Pan 11 4 1; $v.Simulate(1); Shot 'west'
Pan 36 1 1; $v.Simulate(1); Shot 'needle'
Pan 58 3 1; $v.Simulate(1); Shot 'twins'
Pan 78 2 1; $v.Simulate(1); Shot 'east'
Pan 18 17 2; $v.Simulate(1); Shot 'lobby'
$watch.Restart()
for ($k = 0; $k -lt 20; $k++) { Compose }
"20 pictures: $($watch.ElapsedMilliseconds) ms"
Hour 19.5
Pan 18 8 0; $v.Simulate(1); Shot 'west-evening'
Hour 22.2
Pan 18 8 0; $v.Simulate(1); Shot 'west-night'
Pan 72 10 0; $v.Simulate(1); Shot 'east-night'
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
