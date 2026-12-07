# The school: the campus from the street, the school building with its enter bubble, and the inside at several hours (arrival, lessons, a break, lunch, after school, a weekend).
# Usage: powershell -File tools\dev\school.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\school"), [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\schoolhome"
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
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
function Compose() { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null) }
function Shot($name) { Compose; $pic = $vt.GetMethod('Picture').Invoke($v, $null); $pic.Save("$Out-$name.png"); $pic.Dispose() }
$wa = $asm.GetType('ClaudeTogether.WorldArt')
function PanRoom($x, $y) { $wa.GetField('roomPanX', $bf).SetValue($null, [double]$x); $wa.GetField('roomPanY', $bf).SetValue($null, [double]$y) }
# 2026-06-15 is a Monday; 2026-06-13 a Saturday
function Hour($h) { $v.Freeze((New-Object DateTime 2026,6,15).AddHours($h), 5000) }
function Sat($h) { $v.Freeze((New-Object DateTime 2026,6,13).AddHours($h), 5000) }
Hour 10
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
foreach ($step in @(@(8.2, 'arrival'), @(9.8, 'lesson2'), @(9.3, 'break'), @(12.0, 'lunch'), @(10.6, 'lesson3'), @(13.0, 'lesson5'))) {
  Hour $step[0]
  $v.ShowRoom('school:0'); $v.Simulate(60)
  PanRoom 0 0; Shot ('inside-' + $step[1])
  PanRoom -330 -40; Shot ('inside-' + $step[1] + '-west')
  PanRoom 330 -40; Shot ('inside-' + $step[1] + '-east')
  PanRoom -250 140; Shot ('inside-' + $step[1] + '-southwest')
  PanRoom 250 140; Shot ('inside-' + $step[1] + '-southeast')
  PanRoom 0 0
}
Hour 14.8
$v.ShowRoom('school:0'); $v.Simulate(60); Shot 'inside-after'
Sat 10.5
$v.ShowRoom('school:0'); $v.Simulate(60); Shot 'inside-weekend'
Hour 21
$v.ShowRoom('school:0'); $v.Simulate(60); Shot 'inside-night'
Check ($v.Indoors) "the school can be shown inside"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
