# Draws sheets of the animals from the built exe: every kind from eight sides, and every pose frame by frame.
# Usage: powershell -File tools\dev\animals.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Zoom 4]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\animals"), [int]$Zoom = 4)
$env:CLAUDE_TOGETHER_HOME = Join-Path $env:TEMP "ct-dev\animalhome"
New-Item -ItemType Directory -Force $env:CLAUDE_TOGETHER_HOME | Out-Null
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$lookT = $asm.GetType('ClaudeTogether.AnimalLook'); $kindT = $asm.GetType('ClaudeTogether.AnimalKind'); $poseT = $asm.GetType('ClaudeTogether.AnimalPose')
$wa = $asm.GetType('ClaudeTogether.WorldArt'); $px = $asm.GetType('ClaudeTogether.Px')
$draw = $wa.GetMethod('DrawAnimal', $bf)
$of = $lookT.GetMethod('Of', $bf)
function Look($kind, $number, $male, $young) { return $of.Invoke($null, [object[]]@([Enum]::ToObject($kindT, $kind), [int]$number, [bool]$male, [bool]$young)) }
function Sheet($name, $cols, $rows, $cw, $ch, $paint) {
  $bmp = New-Object Drawing.Bitmap ($cols * $cw), ($rows * $ch)
  $g = [Drawing.Graphics]::FromImage($bmp)
  $g.Clear([Drawing.Color]::FromArgb(255, 132, 160, 112))
  for ($r = 0; $r -lt $rows; $r++) { for ($c = 0; $c -lt $cols; $c++) { if ((($r + $c) % 2) -eq 0) { $g.FillRectangle((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 146, 172, 124))), $c * $cw, $r * $ch, $cw, $ch) } } }
  $p = [Activator]::CreateInstance($px, $bf, $null, [object[]]@($g), $null)
  & $paint $p
  $g.Dispose()
  $big = New-Object Drawing.Bitmap ($bmp.Width * $Zoom), ($bmp.Height * $Zoom)
  $bg = [Drawing.Graphics]::FromImage($big)
  $bg.InterpolationMode = [Drawing.Drawing2D.InterpolationMode]::NearestNeighbor; $bg.PixelOffsetMode = [Drawing.Drawing2D.PixelOffsetMode]::Half
  $bg.DrawImage($bmp, 0, 0, $big.Width, $big.Height)
  $bg.Dispose(); $bmp.Dispose()
  $big.Save("$Out-$name.png"); $big.Dispose()
  "$Out-$name.png"
}
function Fig($p, $look, $pose, $frame, $dir, $x, $y) { [void]$draw.Invoke($null, [object[]]@($p, $look, [Enum]::Parse($poseT, $pose), [int]$frame, [int]$dir, [int]$x, [int]$y, $true)) }
$kinds = 14
# every kind from eight sides, seven to a sheet
foreach ($half in 0, 1) {
  Sheet "sides-$half" 8 7 76 92 { param($p)
    for ($r = 0; $r -lt 7; $r++) { $who = Look ($half * 7 + $r) 3 $true $false; for ($d = 0; $d -lt 8; $d++) { Fig $p $who 'Stand' 0 $d ($d * 76 + 38) ($r * 92 + 72) } }
  }
}
# every pose, one column each, seen from the side and from the front corner
$poses = 'Stand', 'Walk', 'Run', 'Eat', 'Drink', 'Sleep', 'Sit', 'Swim'
foreach ($dir in 0, 1) {
  foreach ($half in 0, 1) {
    Sheet "poses-$dir-$half" 8 7 76 92 { param($p)
      for ($r = 0; $r -lt 7; $r++) { $who = Look ($half * 7 + $r) 3 $true $false; for ($c = 0; $c -lt 8; $c++) { Fig $p $who $poses[$c] 0 $dir ($c * 76 + 38) ($r * 92 + 72) } }
    }
  }
}
# walking, frame by frame, and the second frame of the quiet poses
foreach ($half in 0, 1) {
  Sheet "walk-$half" 8 7 76 92 { param($p)
    for ($r = 0; $r -lt 7; $r++) { $who = Look ($half * 7 + $r) 3 $true $false; for ($f = 0; $f -lt 8; $f++) { Fig $p $who 'Walk' $f 0 ($f * 76 + 38) ($r * 92 + 72) } }
  }
}
# different animals of one kind, females and young
foreach ($half in 0, 1) {
  Sheet "family-$half" 8 7 76 92 { param($p)
    for ($r = 0; $r -lt 7; $r++) { for ($n = 0; $n -lt 8; $n++) { Fig $p (Look ($half * 7 + $r) ($n * 5 + 1) ($n -lt 3) ($n -ge 6)) 'Stand' 0 1 ($n * 76 + 38) ($r * 92 + 72) } }
  }
}
# how long new pictures take: walking, eight sides, every kind
[void]$wa.GetMethod('ForgetAnimals', $bf).Invoke($null, $null)
$make = $wa.GetMethod('AnimalSprite', $bf)
$walk = [Enum]::Parse($poseT, 'Walk')
$clock = [Diagnostics.Stopwatch]::StartNew(); $n = 0
for ($k = 0; $k -lt $kinds; $k++) { $who = Look $k 1 $true $false; for ($d = 0; $d -lt 8; $d++) { for ($f = 0; $f -lt 8; $f++) { [void]$make.Invoke($null, [object[]]@($who, $walk, $f, $d)); $n++ } } }
"$n pictures in $($clock.ElapsedMilliseconds) ms"
# the preview window of developer mode, driven and saved
$formT = $asm.GetType('ClaudeTogether.AnimalPreviewForm')
$form = [Activator]::CreateInstance($formT, $true)
$form.Show(); [Windows.Forms.Application]::DoEvents()
foreach ($case in @(@(0, 1), @(1, 3), @(8, 7))) {
  [void]$formT.GetMethod('ChooseKind', $bf).Invoke($form, [object[]]@([int]$case[0]))
  [void]$formT.GetMethod('ChoosePose', $bf).Invoke($form, [object[]]@([int]$case[1]))
  [void]$formT.GetMethod('Advance', $bf).Invoke($form, [object[]]@([double]0.3))
  [Windows.Forms.Application]::DoEvents()
  $shot = New-Object Drawing.Bitmap $form.Width, $form.Height
  $form.DrawToBitmap($shot, (New-Object Drawing.Rectangle 0, 0, $form.Width, $form.Height))
  $shot.Save("$Out-window-$($case[0]).png"); $shot.Dispose()
  "$Out-window-$($case[0]).png"
}
$form.Close()
