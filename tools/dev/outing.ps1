# Sends a worker out into the city and takes pictures of it on its way and inside, from the built exe without a window:
# powershell -File tools\dev\outing.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Kind Market] [-Hour 11] [-Scale 3] [-Walk 12]
# Kind: Market, Library, Mall, Gym, Bank or Mosque. Walk: seconds after leaving the office for the picture in the street.
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\out-"), [string]$Kind = "Market", [double]$Hour = 11, [int]$Scale = 3, [double]$Walk = 12, [string]$Lang = "en", [int]$Zoom = 2)
$home_ = Join-Path $env:TEMP "ct-dev\outinghome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
if (-not $env:CLAUDE_TOGETHER_MAP_SEED) { $env:CLAUDE_TOGETHER_MAP_SEED = '0' }
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$asm.GetType('ClaudeTogether.Loc').GetField('Lang').SetValue($null, $Lang)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$acctT = $asm.GetType('ClaudeTogether.Account')
$list = [Activator]::CreateInstance([Collections.Generic.List[object]].GetGenericTypeDefinition().MakeGenericType($acctT))
$stateT = $asm.GetType('ClaudeTogether.CardState')
$states = [Activator]::CreateInstance([Collections.Generic.Dictionary[string,object]].GetGenericTypeDefinition().MakeGenericType([string], $stateT))
$presT = $asm.GetType('ClaudeTogether.Presence')
$pres = [Activator]::CreateInstance([Collections.Generic.Dictionary[string,object]].GetGenericTypeDefinition().MakeGenericType([string], $presT))
$names = 'work', 'personal', 'client-a', 'research', 'lab'
foreach ($n in $names) {
  $a = [Activator]::CreateInstance($acctT); $a.Name = $n; $a.Desktop = 'secondary'
  $list.Add($a); $states[$n] = [Enum]::Parse($stateT, 'Running'); $pres[$n] = [Enum]::Parse($presT, 'Idle')
}
$office = $asm.GetType('ClaudeTogether.OfficeState').GetMethod('Default').Invoke($null, $null)
for ($d = 0; $d -lt 5; $d++) { $office.Desks[$d].Account = $names[$d] }
$v.SetOffice($office)
$v.SetAccounts($list, $states, $pres)
$v.Freeze(([datetime]'2026-06-15').AddHours($Hour), 5000)
$v.Simulate(1)
$crowd = $vt.GetField('crowd', $bf).GetValue($v)
$crowd.OutingChance = 0
$kindT = $asm.GetType('ClaudeTogether.InteriorKind')
$k = [Enum]::Parse($kindT, $Kind)
$who = $null
foreach ($n in $names) { if ($crowd.SendOut($n, $k)) { $who = $n; break } }
if (-not $who) { "nobody could be sent out"; exit 1 }
$npc = $crowd.Find($who)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
function Save-Picture($name) {
  [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null)
  $pic = $vt.GetMethod('Picture').Invoke($v, $null)
  $big = New-Object Drawing.Bitmap ($pic.Width * $Scale), ($pic.Height * $Scale)
  $g = [Drawing.Graphics]::FromImage($big); $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
  $g.DrawImage($pic, (New-Object Drawing.Rectangle 0, 0, $big.Width, $big.Height), (New-Object Drawing.Rectangle 0, 0, $pic.Width, $pic.Height), 'Pixel'); $g.Dispose()
  $big.Save("$Out$name.png"); "$name saved"
}
# in the street
for ($t = 0; $t -lt 120 -and -not $npc.Outside; $t++) { $v.Simulate(0.5) }
$v.Simulate($Walk)
$o = $npc.Out
if ($o -and $o.Walk) {
  $v.SetFloor(2); $v.Simulate(0.1)
  $wa.GetField('ZoomStep').SetValue($null, $Zoom)
  $camX = $wa.GetField('CamX').GetRawConstantValue(); $camY = $wa.GetField('CamY').GetRawConstantValue()
  $i = $o.Walk.I; $j = $o.Walk.J
  $wa.GetField('PanX').SetValue($null, [int]($camX + ($i - $j) * 24 - 248)); $wa.GetField('PanY').SetValue($null, [int]($camY + ($i + $j) * 12 - 150))
  $v.Simulate(0.2); for ($q = 0; $q -lt 60; $q++) { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null) }
  Save-Picture "street"
  "walking at $([math]::Round($o.Walk.I,1)),$([math]::Round($o.Walk.J,1)) phase $($o.Phase)"
}
# inside
for ($t = 0; $t -lt 600 -and $npc.Out -and $npc.Out.Phase -ne 2; $t++) { $v.Simulate(1) }
if ($npc.Out -and $npc.Out.Phase -eq 2) {
  $variant = $npc.Out.Place.Variant
  $v.Simulate(12)
  $v.ShowRoom($Kind.ToLowerInvariant() + ":" + $variant); $v.Simulate(1)
  $wa.GetField('roomZoom', $bf).SetValue($null, 0)                      # the smallest zoom, to see as much of the room as can be
  foreach ($q in $vt.GetField('room', $bf).GetValue($v).People) { if ($q.Guest) { "$($q.Guest) at $([math]::Round($q.I,1)),$([math]::Round($q.J,1)) $($q.State) posture $($q.Posture)" } }
  Save-Picture "room"
  $v.Simulate(15); Save-Picture "room2"
} else { "never got inside" }
