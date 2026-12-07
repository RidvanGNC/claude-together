# Walks into the map of new places from the built exe like a person would (the header button, dragging, the wheel, a sign, Escape) and saves screenshots.
# Works in a throw-away home folder.
# Usage: powershell -File tools\dev\annex.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Hour 11]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\annex"), [double]$Hour = 11, [string]$Lang = 'en')
$home_ = Join-Path $env:TEMP "ct-dev\annexhome"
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

Shot 'city'
$r = Button 'places'
Check ($r -ne $null) "the street has the button of the new places"
Click ($r.X + [int]($r.Width / 2)) ($r.Y + [int]($r.Height / 2))
$menu = $vt.GetField('menu', $bf).GetValue($v)          # with more than one map the button lists them: the first line is the head, the second the map of the landmarks
$menu[1].Run.Invoke()
$v.Simulate(1.5)
Check $v.AtNewPlaces "the button leads there"
Check ((Button 'places') -eq $null -and (Button 'back') -ne $null -and (Button 'maps') -ne $null) "there the header offers the list of maps and the way back"
Shot 'there'
$pic = $vt.GetMethod('Picture').Invoke($v, $null); $w = $pic.Width; $h = $pic.Height; $pic.Dispose()
$cx = [int]($w / 2); $cy = [int]($h / 2)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$signs = $wa.GetField('annexSigns', $bf).GetValue($null)
Check ($signs.Count -eq 4) "one comes in seeing all four places with their signs ($($signs.Count) in a picture of $w x $h)"
Mouse 'OnMouseWheel' $cx $cy 120; Compose
Check ([int]$wa.GetField('annexZoom', $bf).GetValue($null) -eq 1) "the wheel brings it nearer"
Shot 'near'
Mouse 'OnMouseMove' $cx $cy; Mouse 'OnMouseDown' $cx $cy
for ($k = 1; $k -le 8; $k++) { Mouse 'OnMouseMove' ($cx + $k * 18) ($cy + $k * 9); Compose }
Mouse 'OnMouseUp' ($cx + 144) ($cy + 72)
Shot 'dragged'
Mouse 'OnMouseWheel' $cx $cy -120; Compose
$signs = $wa.GetField('annexSigns', $bf).GetValue($null)
if ($signs.Count -gt 0) {
  $sr = $signs[0].Key; $name = $signs[0].Value
  Mouse 'OnMouseMove' ($sr.X + [int]($sr.Width / 2)) ($sr.Y + [int]($sr.Height / 2))
  Click ($sr.X + [int]($sr.Width / 2)) ($sr.Y + [int]($sr.Height / 2))
  Shot 'sign'
  Check ([int]$wa.GetField('annexZoom', $bf).GetValue($null) -eq 1) "a click on a sign brings the place near ($name)"
}
$key = New-Object Windows.Forms.KeyEventArgs ([Windows.Forms.Keys]::Escape)
$one = [object[]]::new(1); $one[0] = $key.PSObject.BaseObject
[void]$vt.GetMethod('OnKeyDown', $bf).Invoke($v, $one)
$v.Simulate(1.5)
Check ($v.Outside) "Escape leads back to the city"
Shot 'back'
$v.Dispose()
if ($bad -eq 0) { "ALL OK; pictures: $Out-*.png" } else { "$bad FAILED"; exit 1 }
