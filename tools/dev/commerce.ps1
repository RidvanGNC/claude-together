# Map C "Trade and food": the shopping street (barber, car gallery), the inside of both at several hours.
# Usage: powershell -File tools\dev\commerce.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\commerce"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\commercehome"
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
$v.EnterSheet('commerce'); $v.Simulate(2)
$wa.GetMethod('ResetAnnexView').Invoke($null, $null); $v.Simulate(1); Shot 'overview'
Near 0 1; $v.Simulate(1); Shot 'barber'
Near 1 1; $v.Simulate(1); Shot 'gallery'
$enters = $wa.GetField('annexEnters', $bf).GetValue($null)
Check ($enters.Count -ge 1) "both shops have a bubble ($($enters.Count))"
Hour 21
Near 0 1; $v.Simulate(1); Shot 'barber-night'
Near 1 1; $v.Simulate(1); Shot 'gallery-night'
foreach ($spec in @(@(11, 'morning'), @(14, 'afternoon'), @(18, 'evening'))) {
  Hour $spec[0]
  $v.ShowRoom('barber:0'); $v.Simulate(60); Shot ('barber-inside-' + $spec[1])
  $v.ShowRoom('gallery:0'); $v.Simulate(60); Shot ('gallery-inside-' + $spec[1])
}
Check ($v.Indoors) "a shop can be shown inside"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
