# Draws every feeling in its bubble (and a plain tail-less icon row) into one picture, checks that each picture is 9 by 9 letters the bubble knows.
# Usage: powershell -File tools\dev\emotes.ps1 [-Exe <ClaudeTogether.exe>] [-Out <png>]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\emotes.png"))
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$em = $asm.GetType('ClaudeTogether.Emote'); $art = $asm.GetType('ClaudeTogether.EmoteArt')
$names = [Enum]::GetNames($em) | Where-Object { $_ -ne 'None' }
$cols = 8; $rows = [math]::Ceiling($names.Count / $cols)
$bmp = New-Object Drawing.Bitmap ($cols * 22), ($rows * 24)
$g = [Drawing.Graphics]::FromImage($bmp); $g.Clear([Drawing.Color]::FromArgb(0xB8, 0xD8, 0x9C))
$px = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.Px'), [object[]]@($g))
$bad = 0; $k = 0
foreach ($n in $names) {
  $e = [Enum]::Parse($em, $n)
  $r = $art.GetMethod('Rows').Invoke($null, [object[]]@($e))
  if ($r -eq $null -or $r.Count -ne 9 -or ($r | Where-Object { $_.Length -ne 9 }).Count -gt 0) { "FAIL $n has no 9 x 9 picture"; $bad++ }
  $cx = [int](($k % $cols) * 22 + 11); $tip = [int]([math]::Floor($k / $cols) * 24 + 21)
  $art.GetMethod('Draw').Invoke($null, [object[]]@($px, $e, $cx, $tip, 1.0, 5.0))
  $k++
}
$big = New-Object Drawing.Bitmap ($bmp.Width * 5), ($bmp.Height * 5)
$gg = [Drawing.Graphics]::FromImage($big); $gg.InterpolationMode = 'NearestNeighbor'; $gg.PixelOffsetMode = 'Half'
$gg.DrawImage($bmp, (New-Object Drawing.Rectangle 0, 0, $big.Width, $big.Height), (New-Object Drawing.Rectangle 0, 0, $bmp.Width, $bmp.Height), 'Pixel')
$big.Save($Out)
if ($bad -eq 0) { "ALL OK: $($names.Count) feelings; picture $Out" } else { "$bad FAILED"; exit 1 }
