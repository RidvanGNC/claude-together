# Checks the pixel art of the office from the built exe: every combination of floor and wallpaper (and the floor above) is drawn without an exception, with the right size, nothing outside the building, and with texture
# (the number of different colours stays above a lower bound, so a pass that draws nothing is noticed). Usage: powershell -File tools\dev\artcheck.ps1 [-Exe <ClaudeTogether.exe>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"))
$home_ = Join-Path $env:TEMP "ct-dev\arthome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$art = $asm.GetType('ClaudeTogether.FloorArt'); $plan = $asm.GetType('ClaudeTogether.FloorPlan'); $os = $asm.GetType('ClaudeTogether.OfficeState'); $st = $asm.GetType('ClaudeTogether.OfficeStyles')
$floors = $st.GetField('Floors').GetValue($null); $walls = $st.GetField('Wallpapers').GetValue($null)
$W = $art.GetField('W').GetRawConstantValue(); $H = $art.GetField('H').GetRawConstantValue()
$bad = 0; $n = 0
function Check($ok, $name) { if (-not $ok) { "FAIL $name"; $script:bad++ } }
function Examine($bmp, $name, $minColours) {
  $script:n++
  Check ($bmp.Width -eq $W -and $bmp.Height -eq $H) "$name size $($bmp.Width)x$($bmp.Height)"
  $bld = $art.GetMethod('Building').Invoke($null, $null)
  $colours = New-Object 'System.Collections.Generic.HashSet[int]'; $outside = 0; $where = ''
  for ($y = 0; $y -lt $bmp.Height; $y += 1) { for ($x = 0; $x -lt $bmp.Width; $x += 1) {
    $px = $bmp.GetPixel($x, $y)
    $inside = $x -ge $bld.X -and $x -lt $bld.Right -and $y -ge $bld.Y -and $y -lt $bld.Bottom
    if ($inside) { [void]$colours.Add($px.ToArgb()) } elseif ($px.A -ne 0) { $outside++; if ($outside -le 3) { $where += " ($x,$y)" } }
  } }
  Check ($outside -eq 0) "$name has $outside pixels outside the building:$where"
  Check ($colours.Count -ge $minColours) "$name has only $($colours.Count) colours (at least $minColours expected)"
}
foreach ($fl in $floors) { foreach ($wp in $walls) {
  $office = $os.GetMethod('Default').Invoke($null, $null)
  $office.RoomFloor[0] = $fl; $office.RoomWall[0] = $wp; $office.RoomFloor[1] = $fl; $office.RoomWall[1] = $wp
  $layout = $plan.GetMethod('Build', [Type[]]@($os)).Invoke($null, @($office))
  $bmp = $art.GetMethod('RenderStatic').Invoke($null, @($layout, $office))
  Examine $bmp "office $fl/$wp" 90
  $bmp.Dispose()
} }
$office = $os.GetMethod('Default').Invoke($null, $null)
$upper = $plan.GetMethod('BuildUpper').Invoke($null, $null)
$bmp = $art.GetMethod('RenderStatic').Invoke($null, @($upper, $office)); Examine $bmp "floor above" 120; $bmp.Dispose()
"$n pictures checked"
if ($bad -eq 0) { "ALL PASS" } else { "FAILURES: $bad" }
