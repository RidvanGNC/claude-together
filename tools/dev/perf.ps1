# Measures how long the pictures of the city take: the first ones after going out (cold: sprites and chunks are made as needed) and later ones, at the centre and at the edge.
# Usage: powershell -File tools\dev\perf.ps1 [-Exe <ClaudeTogether.exe>] [-I 20] [-J 20] [-Frames 40] [-Zoom 1]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [double]$I = 20, [double]$J = 20, [int]$Frames = 40, [int]$Zoom = 1, [int]$Hour = 12)
$home_ = Join-Path $env:TEMP "ct-dev\perfhome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_MAP_SEED = '0'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$v.Freeze((New-Object DateTime 2026,6,15,$Hour,0,0), 5000)
$v.Simulate(1); $v.SetFloor(2)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$camX = $wa.GetField('CamX').GetRawConstantValue(); $camY = $wa.GetField('CamY').GetRawConstantValue()
$wa.GetField('ZoomStep').SetValue($null, $Zoom)
$wa.GetField('PanX').SetValue($null, [int]($camX + ($I - $J) * 24 - 248)); $wa.GetField('PanY').SetValue($null, [int]($camY + ($I + $J) * 12 - 150))
$compose = $vt.GetMethod('Compose', $bf)
$times = @()
$total = [Diagnostics.Stopwatch]::StartNew()
for ($k = 0; $k -lt $Frames; $k++) { $sw = [Diagnostics.Stopwatch]::StartNew(); [void]$compose.Invoke($v, $null); $times += $sw.ElapsedMilliseconds }
"first 10 frames (ms): " + (($times | Select-Object -First 10) -join " ")
$rest = $times | Select-Object -Skip 10
"later frames: avg {0:N1} ms, max {1} ms" -f ($rest | Measure-Object -Average).Average, ($rest | Measure-Object -Maximum).Maximum
"all $Frames frames: {0} ms" -f $total.ElapsedMilliseconds
