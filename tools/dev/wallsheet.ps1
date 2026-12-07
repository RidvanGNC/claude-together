# Copyright (c) 2026 Rıdvan Gonca. Licensed under the MIT License (see LICENSE). Keep this notice.
# Pictures of the walls of flats (src\City\Homes\Painters\WorldArt.HomeWalls.cs):
#   finishes-<kind>.png   every finish of a kind of room, side by side along the far wall, with the low walls between them
#   door-<style>-<n>.png  the front door of a flat in its four kinds: shut, and swung open for somebody who is leaving
# Usage: powershell -File tools\dev\wallsheet.ps1 [-Hour 12] [-Zoom 3] [-NoBuild] [-Out folder]
param([double]$Hour = 12, [int]$Zoom = 3, [switch]$NoBuild, [string]$Out = "")
$root = Split-Path (Split-Path $PSScriptRoot)
$tag = if ($root -match 'worktrees') { Split-Path $root -Leaf } else { 'main' }
$work = Join-Path $env:TEMP "ct-dev\walls-$tag"
if ($Out -eq "") { $Out = Join-Path $work "pics" }
New-Item -ItemType Directory -Force $Out | Out-Null
if (-not $NoBuild) {
  & powershell -NoProfile -File (Join-Path $PSScriptRoot "build.ps1") -Out (Join-Path $work "out") | Select-String -NotMatch warning
  if ($LASTEXITCODE -ne 0) { exit 1 }
}
$env:CLAUDE_TOGETHER_HOME = Join-Path $work "home"
New-Item -ItemType Directory -Force $env:CLAUDE_TOGETHER_HOME | Out-Null
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $work "out\ClaudeTogether.exe")))
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
function New-Of([string]$name) { [Activator]::CreateInstance($asm.GetType("ClaudeTogether.$name"), $true) }
function Save-Room($room, [string]$name, [scriptblock]$people) {
  $lifeType = $wa.GetNestedType('PreviewLife', $bf)
  $life = [Activator]::CreateInstance($lifeType, [object[]]@($room))
  if ($people) { & $people $life }
  $bmp = $wa.GetMethod('PreviewPicture', $bf).Invoke($null, [object[]]@($life, [double]$Hour, [int]$Zoom))
  $path = Join-Path $Out "$name-h$([int]$Hour).png"
  $bmp.Save($path); "{0}x{1}  {2}" -f $bmp.Width, $bmp.Height, $path
  $bmp.Dispose()
}

$kinds = $asm.GetType('ClaudeTogether.PlanRoomKind')
$variant = 8000
$put = $asm.GetType('ClaudeTogether.HomePieces').GetMethod('Put', $bf)
$south = [Enum]::Parse($asm.GetType('ClaudeTogether.Heading'), 'South')
foreach ($pair in @(@('Living', 'LivingWalls', 'living'), @('Bedroom', 'BedroomWalls', 'bedroom'), @('Bedroom', 'ChildWalls', 'child'), @('Kitchen', 'KitchenWalls', 'kitchen'), @('Bath', 'BathWalls', 'bath'), @('Hall', 'HallWalls', 'hall'))) {
  $list = $wa.GetField($pair[1], $bf).GetValue($null)
  # two rows of rooms, so that the sheet is not too wide: the first along the far wall on the right, the rest along the left one
  $n = $list.Length; $top = [int][Math]::Ceiling($n / 2.0)
  $r = New-Of 'Interior'
  $r.Kind = [Enum]::Parse($asm.GetType('ClaudeTogether.InteriorKind'), 'Home'); $r.Variant = $variant++
  $r.W = $top * 3; $r.D = [Math]::Max(3, ($n - $top) * 3 + 3)
  $lay = New-Of 'HomeLayout'; $r.Data = $lay
  for ($k = 0; $k -lt $n; $k++) {
    $h = New-Of 'HomeRoom'; $h.Kind = [Enum]::Parse($kinds, $pair[0]); $h.Wall = if ($k -eq 0) { $n } else { $k }
    if ($k -lt $top) { $h.I0 = $k * 3; $h.I1 = $k * 3 + 3; $h.J0 = 0; $h.J1 = 3 } else { $h.I0 = 0; $h.I1 = 3; $h.J0 = ($k - $top) * 3 + 3; $h.J1 = $h.J0 + 3 }
    $lay.Rooms.Add($h)
    # a toy chest makes it a child's room (HomeThing.ToyChest)
    if ($pair[2] -eq 'child') { [void]$put.Invoke($null, [object[]]@($r, [int]47, [double]($h.I0 + 1.2), [double]($h.J0 + 1.2), $south, [int]$k)) }
    # a low wall before each room, to see its finish on a low wall too
    [void]$r.Add(20, $h.I0 + 0.4, $h.J1 - 0.06, $h.I1, $h.J1 + 0.06, 12)
    [void]$r.Add(20, $h.I1 - 0.06, $h.J0, $h.I1 + 0.06, $h.J1 - 0.7, 12)
  }
  Save-Room $r ("finishes-" + $pair[2]) $null
}

$flat = $asm.GetType('ClaudeTogether.HomeInterior').GetMethod('Flat', $bf)
foreach ($style in 0..3) {
  foreach ($open in 0, 1) {
    $r = $flat.Invoke($null, [object[]]@([int]0))
    $r.Data.Theme = $style
    Save-Room $r "door-$style-$open" {
      param($life)
      if ($open -eq 1) {
        $q = New-Of 'RoomPerson'; $q.Id = 1; $q.Style = 5; $q.I = $r.W - 0.8; $q.J = $r.DoorI; $q.Leaving = $true
        $q.Face = [Enum]::Parse($asm.GetType('ClaudeTogether.Heading'), 'East')
        $life.People.Add($q)
      }
    }
  }
}
