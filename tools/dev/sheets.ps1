# Drives the maps of the new places from the built exe like a person would: the list of the maps, going from one to the other, into a building and back out
# (one comes back to the same map), and saves screenshots. Works in a throw-away home folder.
# Usage: powershell -File tools\dev\sheets.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Hour 11]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\sheets"), [double]$Hour = 11, [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\sheetshome"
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
$v.Freeze((New-Object DateTime 2026,6,15).AddHours($Hour), 5000)
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(2)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
function Compose() { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null) }
function Shot($name) { Compose; $pic = $vt.GetMethod('Picture').Invoke($v, $null); $pic.Save("$Out-$name.png"); $pic.Dispose() }
function Window($x, $y) {
  $s = $vt.GetMethod('Scale', $bf, $null, [Type[]]@(), $null).Invoke($v, $null); $o = $vt.GetMethod('Origin', $bf).Invoke($v, $null)
  return New-Object Drawing.Point ([int]($o.X + $x * $s + $s / 2)), ([int]($o.Y + $y * $s + $s / 2))
}
function Mouse($kind, $x, $y, $delta = 0) {
  $p = Window $x $y
  $e = [Windows.Forms.MouseEventArgs]::new([Windows.Forms.MouseButtons]::Left, 1, $p.X, $p.Y, $delta)
  [void]$vt.GetMethod($kind, $bf).Invoke($v, [object[]]@(,$e))
}
function Click($x, $y) { Mouse 'OnMouseMove' $x $y; Mouse 'OnMouseDown' $x $y; Mouse 'OnMouseUp' $x $y; Compose }
function Button($id) { $list = $vt.GetMethod('HudButtons', $bf).Invoke($v, $null); foreach ($b in $list) { if ($b.Id -eq $id) { return $b.Rect } }; return $null }
function Sheet() { return $wa.GetProperty('AnnexNow').GetValue($null).Id }

Shot 'city'
$r = Button 'places'
Check ($r -ne $null) "the street has the button of the new places"
Click ($r.X + [int]($r.Width / 2)) ($r.Y + [int]($r.Height / 2))
Check (-not $v.AtNewPlaces) "with more than one map the button opens their list first"
Shot 'list'
$menu = $vt.GetField('menu', $bf).GetValue($v)
Check ($menu -ne $null -and $menu.Count -ge 3) "the list has a head and a line for each map ($($menu.Count) lines)"
$menu[2].Run.Invoke()
$v.Simulate(1.5)
Check ($v.AtNewPlaces -and (Sheet) -eq 'living') "choosing the second line leads to the map of the homes"
Shot 'homes'
Check ((Button 'maps') -ne $null -and (Button 'places') -eq $null -and (Button 'back') -ne $null) "there the header offers the list of maps and the way back"
$v.EnterSheet('main'); $v.Simulate(1.5)
Check ($v.AtNewPlaces -and (Sheet) -eq 'main') "from one map one goes to the other without leaving"
Shot 'landmarks'
$signs = $wa.GetField('annexSigns', $bf).GetValue($null)
Check ($signs.Count -eq 4) "the first map still shows its four signs ($($signs.Count))"
# into a building from a map, and back to the same map
$v.EnterSheet('living'); $v.Simulate(1.5)
$v.EnterRoom('bank'); $v.Simulate(1.5)
Check ($v.Indoors) "a building is entered from a map"
Shot 'inside'
$v.LeaveRoom(); $v.Simulate(1.5)
Check ($v.AtNewPlaces -and (Sheet) -eq 'living') "coming out one is on the same map again"
$v.LeaveNewPlaces(); $v.Simulate(1.5)
Check ($v.Outside -and -not $v.AtNewPlaces) "the way back leads to the street"
$v.EnterRoom('bank'); $v.Simulate(1.5); $v.LeaveRoom(); $v.Simulate(1.5)
Check ($v.Outside) "a building entered from the street still leads back to the street"
# how long one picture of each map takes (the first one makes the ground, the rest are the steady state)
foreach ($id in 'main', 'living') {
  $v.ShowSheet($id)
  $sw = [Diagnostics.Stopwatch]::StartNew(); Compose; $first = $sw.ElapsedMilliseconds
  $sw.Restart(); for ($k = 0; $k -lt 30; $k++) { $v.Simulate(0.07); Compose }
  "{0}: first picture {1} ms, then {2:N1} ms each" -f $id, $first, ($sw.Elapsed.TotalMilliseconds / 30)
}
if ($bad -gt 0) { "$bad FAILED"; exit 1 } else { "ALL OK" }
