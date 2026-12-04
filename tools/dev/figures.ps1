# Draws sheets of the people of the city from the built exe: the three bodies from eight sides, and every pose frame by frame.
# Usage: powershell -File tools\dev\figures.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Zoom 6] [-Dressed]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\figures"), [int]$Zoom = 6, [switch]$Dressed)
$env:CLAUDE_TOGETHER_HOME = Join-Path $env:TEMP "ct-dev\figurehome"
New-Item -ItemType Directory -Force $env:CLAUDE_TOGETHER_HOME | Out-Null
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$lookT = $asm.GetType('ClaudeTogether.CharacterLook'); $bodyT = $asm.GetType('ClaudeTogether.BodyKind'); $poseT = $asm.GetType('ClaudeTogether.PoseKind'); $hairT = $asm.GetType('ClaudeTogether.HairStyle')
$wa = $asm.GetType('ClaudeTogether.WorldArt'); $px = $asm.GetType('ClaudeTogether.Px'); $npc = $asm.GetType('ClaudeTogether.FloorNpc'); $facingT = $asm.GetType('ClaudeTogether.Facing')
$draw = $wa.GetMethod('DrawFigure', $bf)
$citizen = $npc.GetMethod('DrawCitizen', $bf)
function Look($body, $skin, $hair, $colour) {
  $l = $lookT.GetMethod('Bare', $bf).Invoke($null, [object[]]@([Enum]::ToObject($bodyT, $body)))
  $lookT.GetField('Skin', $bf).SetValue($l, $skin); $lookT.GetField('Hair', $bf).SetValue($l, [Enum]::Parse($hairT, $hair)); $lookT.GetField('HairColour', $bf).SetValue($l, $colour)
  return $l
}
function Sheet($name, $cols, $rows, $cw, $ch, $paint) {
  $bmp = New-Object Drawing.Bitmap ($cols * $cw), ($rows * $ch)
  $g = [Drawing.Graphics]::FromImage($bmp)
  $g.Clear([Drawing.Color]::FromArgb(255, 150, 158, 150))
  for ($r = 0; $r -lt $rows; $r++) { for ($c = 0; $c -lt $cols; $c++) { if ((($r + $c) % 2) -eq 0) { $g.FillRectangle((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 166, 172, 164))), $c * $cw, $r * $ch, $cw, $ch) } } }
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
$people = @((Look 0 1 'None' 1), (Look 1 1 'None' 1), (Look 2 1 'None' 1), (Look 0 2 'Short' 1), (Look 1 0 'Long' 3), (Look 2 1 'Pigtails' 2))
# the bodies from eight sides, and the old worker of the city beside them for the measure
Sheet 'sides' 9 6 22 30 { param($p)
  for ($r = 0; $r -lt 6; $r++) {
    for ($d = 0; $d -lt 8; $d++) { Fig $p $people[$r] 'Stand' 0 $d ($d * 22 + 11) ($r * 30 + 25) }
    [void]$citizen.Invoke($null, [object[]]@($p, [int](977 * ($r + 3) * 7919), 0, [int](8 * 22 + 11), [int]($r * 30 + 25), [Enum]::ToObject($facingT, $r % 4), 0))
  }
}
$poses = @(@('Walk', 8), @('Run', 8), @('Carry', 8), @('Cheer', 6), @('Stand', 4), @('Sit', 1))
foreach ($dir in 1, 0, 6) {
  Sheet "poses-$dir" 8 6 24 32 { param($p)
    for ($r = 0; $r -lt 6; $r++) { for ($f = 0; $f -lt $poses[$r][1]; $f++) { Fig $p $people[3 + ($r % 3)] $poses[$r][0] $f $dir ($f * 24 + 12) ($r * 32 + 27) } }
  }
}
# people in clothes: every place, three bodies each, from the front, the side and the back
$outfit = $asm.GetType('ClaudeTogether.Outfitter'); $settingT = $asm.GetType('ClaudeTogether.Setting')
$make = $outfit.GetMethod('Make', $bf, $null, [Type[]]@([int], $bodyT, $settingT), $null)
function Dressed($seed, $body, $place) { return $make.Invoke($null, [object[]]@([int]$seed, [Enum]::ToObject($bodyT, $body), [Enum]::ToObject($settingT, $place))) }
Sheet 'places' 18 8 20 30 { param($p)
  for ($place = 0; $place -lt 8; $place++) {
    for ($n = 0; $n -lt 6; $n++) {
      $who = Dressed (4099 * ($n + 1) + 17 * $place) ($n % 3) $place
      $x = $n * 60
      Fig $p $who 'Stand' 0 1 ($x + 10) ($place * 30 + 25); Fig $p $who 'Walk' 2 0 ($x + 30) ($place * 30 + 25); Fig $p $who 'Walk' 5 4 ($x + 50) ($place * 30 + 25)
    }
  }
}
Sheet 'street' 16 6 20 30 { param($p)
  for ($n = 0; $n -lt 96; $n++) { $who = Dressed (7 + $n * 6151) ($(if ($n % 9 -eq 8) { 2 } else { $n % 2 })) 0; Fig $p $who 'Stand' 0 (@(1, 0, 2, 1)[$n % 4]) (($n % 16) * 20 + 10) ([math]::Floor($n / 16) * 30 + 25) }
}
# how long a new picture takes: every frame of walking, from eight sides, for the six people
[void]$wa.GetMethod('ForgetFigures', $bf).Invoke($null, $null)
$make = $wa.GetMethod('FigureSprite', $bf)
$walk = [Enum]::Parse($poseT, 'Walk')
$clock = [Diagnostics.Stopwatch]::StartNew(); $n = 0
foreach ($who in $people) { for ($d = 0; $d -lt 8; $d++) { for ($f = 0; $f -lt 8; $f++) { [void]$make.Invoke($null, [object[]]@($who, $walk, $f, $d)); $n++ } } }
"$n pictures in $($clock.ElapsedMilliseconds) ms"
