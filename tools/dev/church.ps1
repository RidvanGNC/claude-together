# The church and the cemetery: the map at several hours, the tower with its bell, the cemetery with a funeral, the memorial garden, and the inside of the church (a quiet hour,
# a service and the light of the windows at three hours).
# Usage: powershell -File tools\dev\church.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\church"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\churchhome"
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
Hour 13
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$v.EnterSheet('church'); $v.Simulate(2)
Shot 'overview'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "the church has a bubble ($($enters.Count))"
Near 0 1; $v.Simulate(1); Shot 'church'
Near 1 1; $v.Simulate(1); Shot 'cemetery'
Near 2 1; $v.Simulate(1); Shot 'garden'
Pan 11 26 2; $v.Simulate(1); Shot 'tower'
Pan 47 12 2; $v.Simulate(1); Shot 'fountain'
Pan 54 22 2; $v.Simulate(1); Shot 'graves'
Hour 8.97
Pan 11 26 2; $v.Simulate(1); Shot 'tower-bell'
Hour 10; $v.Simulate(1)
# the funeral: the cycle starts 300 s into each 2700; find the first one after ten
$secs = 10 * 3600
$at = [math]::Floor($secs / 2700) * 2700 + 2700 + 300
foreach ($step in @(@(15, 'funeral-arrive'), @(70, 'funeral-walk'), @(120, 'funeral-stand'), @(215, 'funeral-leave'))) {
  $v.Freeze((New-Object DateTime 2026,6,15).AddSeconds($at + $step[0]), 5000)
  Pan 50 20 2; $v.Simulate(1); Shot $step[1]
}
Hour 20.5
Near 0 1; $v.Simulate(1); Shot 'church-evening'
Hour 23.5
Near 0 1; $v.Simulate(1); Shot 'church-night'
foreach ($spec in @(@(10.5, 'quiet'), @(9.05, 'hymn'), @(9.1, 'sermon'), @(9.2, 'pray'), @(14, 'afternoon'), @(17, 'late'), @(21, 'night'))) {
  Hour $spec[0]
  $v.ShowRoom('church:0'); $v.Simulate(3)
  Shot ('inside-' + $spec[1])
}
Check ($v.Indoors) "the church can be shown inside"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
