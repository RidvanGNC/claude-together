# Takes screenshots of the city (or the office) from the built exe without a window: powershell -File tools\dev\shot.ps1 -Exe <ClaudeTogether.exe> -Out <prefix> -Shots "name,i,j,hour,scale[,zoomStep[,ms]];..."
# The picture is centred on the tile (i, j) at the hour (0-24), enlarged `scale` times. Env: WS_ADVANCE = seconds of life before the first shot, CLAUDE_TOGETHER_MAP_SEED = the map.
param([string]$Exe, [string]$Out, [string]$Shots, [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\testhome"
$env:CLAUDE_TOGETHER_HOME = $home_
if (-not $env:CLAUDE_TOGETHER_MAP_SEED) { $env:CLAUDE_TOGETHER_MAP_SEED = '0' }
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$asm.GetType('ClaudeTogether.Loc').GetField('Lang').SetValue($null, $Lang)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt2 = $v.GetType()
$v.Freeze((New-Object DateTime 2026,6,15,11,0,0), 5000)
$v.Simulate(1)
$v.SetFloor(2); $v.Simulate(0.1); if ($env:WS_ADVANCE) { $v.Simulate([double]$env:WS_ADVANCE) } else { $v.Simulate(8) }
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$camX = $wa.GetField('CamX').GetRawConstantValue(); $camY = $wa.GetField('CamY').GetRawConstantValue()
foreach ($s in $Shots.Split(';')) {
  $a = $s.Split(',')
  $name = $a[0]; $i = [double]$a[1]; $j = [double]$a[2]; $hour = [double]$a[3]; $scale = [int]$a[4]; $zs = 1; if ($a.Count -gt 5) { $zs = [int]$a[5] }; $fms = 5000; if ($a.Count -gt 6) { $fms = [int]$a[6] }
  $wa.GetField('ZoomStep').SetValue($null, $zs)
  $v.Freeze((New-Object DateTime 2026,6,15,([int][math]::Floor($hour)),([int](($hour - [math]::Floor($hour))*60)),0), $fms)
  $px = [int]($camX + ($i - $j) * 24 - 248); $py = [int]($camY + ($i + $j) * 12 - 150)
  $wa.GetField('PanX').SetValue($null, $px); $wa.GetField('PanY').SetValue($null, $py)
  $v.Simulate(0.2)
  for ($q=0;$q -lt 90;$q++) { [void]$vt2.GetMethod("Compose", $bf).Invoke($v, $null) }
  $sw = [Diagnostics.Stopwatch]::StartNew(); [void]$vt2.GetMethod('Compose', $bf).Invoke($v, $null); $ms = $sw.ElapsedMilliseconds
  $pic = $v.GetType().GetMethod('Picture').Invoke($v, $null)
  $rect = New-Object Drawing.Rectangle 0, 0, 496, 300
  $big = New-Object Drawing.Bitmap ($rect.Width*$scale), ($rect.Height*$scale)
  $g = [Drawing.Graphics]::FromImage($big); $g.InterpolationMode='NearestNeighbor'; $g.PixelOffsetMode='Half'
  $g.DrawImage($pic, (New-Object Drawing.Rectangle 0,0,$big.Width,$big.Height), $rect, 'Pixel'); $g.Dispose(); $big.Save("$Out-$name.png")
  "$name compose ${ms}ms"
}
