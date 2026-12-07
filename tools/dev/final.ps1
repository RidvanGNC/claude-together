# All the places in one sitting: how long the program takes to show its first picture, every map and every room its first and its later pictures, how much memory is held
# at the end, and whether every furnishing of the catalogue can be drawn.
# Usage: powershell -File tools\dev\final.ps1 [-Exe <ClaudeTogether.exe>] [-Frames 20]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [int]$Frames = 20)
$home_ = Join-Path $env:TEMP "ct-dev\finalhome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_MAP_SEED = '0'
$watch = [Diagnostics.Stopwatch]::StartNew()
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$v.Width = 1280; $v.Height = 800
$compose = $vt.GetMethod('Compose', $bf)
$self = [Diagnostics.Process]::GetCurrentProcess()
function Mem() { [GC]::Collect(); [GC]::WaitForPendingFinalizers(); [GC]::Collect(); $self.Refresh(); "{0:N0} MB private, {1:N0} MB managed" -f ($self.PrivateMemorySize64 / 1MB), ([GC]::GetTotalMemory($true) / 1MB) }
$script:at = New-Object DateTime 2026,6,15,12,0,0
function Tick() { $script:at = $script:at.AddMilliseconds(66); $v.Freeze($script:at, 5000) }
function First() { $sw = [Diagnostics.Stopwatch]::StartNew(); [void]$compose.Invoke($v, $null); $sw.ElapsedMilliseconds }
function Later() { $sum = 0; $max = 0; for ($k = 0; $k -lt $Frames; $k++) { Tick; $v.Simulate(0.066); $ms = First; $sum += $ms; if ($ms -gt $max) { $max = $ms } }; "{0,6:N1} ms a picture, {1} ms at most" -f ($sum / $Frames), $max }
Tick; $v.Simulate(1); [void](First)
"start of the program to the first picture of the office: $($watch.ElapsedMilliseconds) ms"
"office: $(Later); $(Mem)"

$watch.Restart(); $v.SetFloor(2); $v.Simulate(1); [void](First)
"city: first $($watch.ElapsedMilliseconds) ms, $(Later)"

$sheets = $asm.GetType('ClaudeTogether.AnnexSheets').GetProperty('All', $bf)
if ($sheets) { $all = $sheets.GetValue($null, $null) } else { $all = $asm.GetType('ClaudeTogether.AnnexSheets').GetField('All', $bf).GetValue($null) }
foreach ($sheet in $all) {
  $id = $sheet.GetType().GetProperty('Id', $bf).GetValue($sheet, $null)
  $watch.Restart(); $v.EnterSheet($id); $v.Simulate(2); [void](First)
  "map {0,-10} first {1,5} ms, {2}" -f $id, $watch.ElapsedMilliseconds, (Later)
}
"after every map: $(Mem)"

$rooms = 'bank:0', 'market:1', 'library:0', 'mosque:0', 'police:0', 'gym:0', 'changing:0', 'lobby:0', 'gates:0', 'mall:0', 'mall:1', 'mall:2', 'mall:3', 'home:0', 'entrance:0', 'garage:4', 'church:0', 'museum:0',
  'hospital:0', 'hospital:1', 'hospital:2', 'school:0', 'barber:0', 'gallery:0', 'restaurant:0', 'restaurant:1', 'restaurant:2', 'drivethru:0', 'fuelshop:0', 'fuelshop:1', 'station:0', 'station:1',
  'coachhall:0', 'pier:0', 'zoohouse:0', 'zoohouse:1', 'zoohouse:2', 'zoohouse:3', 'zoohouse:4'
foreach ($room in $rooms) {
  $watch.Restart(); $v.ShowRoom($room); $v.Simulate(1); [void](First)
  "room {0,-13} first {1,5} ms, {2}{3}" -f $room, $watch.ElapsedMilliseconds, (Later), $(if ($v.Indoors) { '' } else { '  NOT INDOORS' })
}
"after every room: $(Mem)"

# the same round again, in the evening and at noon once more: what is held must level off, not grow with every visit
foreach ($hour in 21.5, 12.0, 21.5, 12.0) {
  $script:at = (New-Object DateTime 2026,6,15).AddHours($hour); Tick
  foreach ($sheet in $all) { $v.EnterSheet($sheet.GetType().GetProperty('Id', $bf).GetValue($sheet, $null)); $v.Simulate(1); [void](First) }
  foreach ($room in $rooms) { $v.ShowRoom($room); $v.Simulate(1); [void](First) }
  "all maps and rooms again at $hour h: $(Mem)"
}

# every furnishing of the catalogue as the asset manager draws it
$pieces = $asm.GetType('ClaudeTogether.AssetInteriors').GetProperty('Pieces', $bf).GetValue($null, $null)
$draw = $asm.GetType('ClaudeTogether.WorldArt').GetMethod('RoomPiecePicture', $bf)
$bad = @(); $count = 0; $watch.Restart()
foreach ($p in $pieces) {
  $count++
  $name = "$($p.GetType().GetField('Room', $bf).GetValue($p))/$($p.GetType().GetField('Slug', $bf).GetValue($p))"
  try { $pic = $draw.Invoke($null, @($p)); if ($pic) { $pic.Dispose() } else { $bad += $name } } catch { $bad += "$name ($($_.Exception.InnerException.GetType().Name))" }
}
"catalogue: $count furnishings drawn in $($watch.ElapsedMilliseconds) ms, $($bad.Count) without a picture $($bad -join ', ')"

$watch.Restart(); $v.SetFloor(0); $v.Simulate(1); [void](First)
"back in the office: $($watch.ElapsedMilliseconds) ms, $(Later); $(Mem)"
