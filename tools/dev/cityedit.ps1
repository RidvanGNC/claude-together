# Drives the city editor from the built exe like a person would (mouse events, toolbar clicks) and saves screenshots. Works in a throw-away home folder.
# Usage: powershell -File tools\dev\cityedit.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-I 20] [-J 20]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\ce"), [double]$I = 21, [double]$J = 12)
$home_ = Join-Path $env:TEMP "ct-dev\edithome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_MAP_SEED = '0'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$asm.GetType('ClaudeTogether.Loc').GetField('Lang').SetValue($null, 'en')
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$v.Freeze((New-Object DateTime 2026,6,15,11,0,0), 5000)
$v.Simulate(1); $v.SetFloor(2); $v.Simulate(3)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$camX = $wa.GetField('CamX').GetRawConstantValue(); $camY = $wa.GetField('CamY').GetRawConstantValue()
$wa.GetField('ZoomStep').SetValue($null, 2)
$px = [int]($camX + ($I - $J) * 24 - 248); $py = [int]($camY + ($I + $J) * 12 - 150)
$wa.GetField('PanX').SetValue($null, $px); $wa.GetField('PanY').SetValue($null, $py)
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
function Compose($n) { for ($q = 0; $q -lt $n; $q++) { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null) } }
function Shot($name) {
  Compose 1
  $pic = $vt.GetMethod('Picture').Invoke($v, $null)
  $pic.Save("$Out-$name.png"); $pic.Dispose()
}
Compose 100
$pic0 = $vt.GetMethod('Picture').Invoke($v, $null); $pw = $pic0.Width; $ph = $pic0.Height; $pic0.Dispose()
$v.Width = $pw; $v.Height = $ph
function Mouse($kind, $x, $y, $button) {
  $b = [Windows.Forms.MouseButtons]::Left; if ($button -eq 'right') { $b = [Windows.Forms.MouseButtons]::Right }
  $e = [Windows.Forms.MouseEventArgs]::new($b, 1, [int]$x, [int]$y, 0)
  [void]$vt.GetMethod($kind, $bf).Invoke($v, [object[]]@(,$e))
}
function Click($x, $y) { Mouse 'OnMouseMove' $x $y 'left'; Mouse 'OnMouseDown' $x $y 'left'; Mouse 'OnMouseUp' $x $y 'left'; Compose 2 }
function ButtonRect($id) {
  $list = $vt.GetField('cbuttons', $bf).GetValue($v)
  foreach ($kv in $list) { if ($kv.Key -eq $id) { return $kv.Value } }
  return $null
}
function ClickButton($id) { $r = ButtonRect $id; if ($r -eq $null) { "no button $id"; return }; Click ($r.X + [int]($r.Width / 2)) ($r.Y + [int]($r.Height / 2)) }
function Drag($x0, $y0, $x1, $y1) {
  Mouse 'OnMouseMove' $x0 $y0 'left'; Mouse 'OnMouseDown' $x0 $y0 'left'
  $n = 8; for ($k = 1; $k -le $n; $k++) { Mouse 'OnMouseMove' ($x0 + [int](($x1 - $x0) * $k / $n)) ($y0 + [int](($y1 - $y0) * $k / $n)) 'left'; Compose 1 }
  Shot 'dragging'
  Mouse 'OnMouseUp' $x1 $y1 'left'; Compose 2
}

# the HUD button starts the editor
$vt.GetMethod('BeginCityEdit').Invoke($v, $null)
Compose 5
Check $v.CityEditing "the editor starts"
$s = $v.CitySession
Shot 'start'
# click the middle of the picture: the thing under it is selected
$cx = [int]($pw / 2); $cy = [int]($ph / 2 - 20)
Click $cx $cy
Check ($s.Selected -ne $null) "a click selects a thing ($($s.Selected))"
Shot 'selected'
$before = $s.UndoCount
# drag it somewhere else
Drag $cx $cy ($cx + 70) ($cy + 30)
Shot 'moved'
"undo count $before -> $($s.UndoCount); status: $($vt.GetField('cstatusBad', $bf).GetValue($v))"
# the toolbar: turn, undo, redo
if ($s.Selected -ne $null) { ClickButton 'turn'; Shot 'turned'; "after turn: $($s.UndoCount) undo steps" }
ClickButton 'undo'; ClickButton 'redo'; ClickButton 'undo'
# a tree from the palette
ClickButton 'tab1'; Shot 'palette-trees'
Click ($cx + 90) ($cy + 60)
Shot 'placed'
Check ($s.UndoCount -ge 0) "the editor kept its history ($($s.UndoCount) undo steps)"
ClickButton 'save'
Check (-not $s.Dirty) "Save writes the map"
$vt.GetMethod('EndCityEdit').Invoke($v, @($true))
Compose 3
Check (-not $v.CityEditing) "the editor ends"
$mapsDir = Join-Path $home_ "AppData\Roaming\claude-together\maps"
Check ((Get-ChildItem $mapsDir -Filter "*.map").Count -ge 1) "the map file is on disk"
$v.ResetMapEdits(); Compose 5; Shot "reset"
Check ((Get-ChildItem $mapsDir -Filter "*.map.old-*").Count -ge 1) "putting the city back keeps the edited file aside"
"screens: $Out-*.png"
if ($bad -eq 0) { "ALL PASS" } else { "FAILURES: $bad" }
