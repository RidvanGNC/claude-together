# Takes pictures of the office from the built exe, without a window: powershell -File tools\dev\officeshot.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Shots "name,floor,rotation,hour,scale;..."]
# floor: 0 the office, 1 the floor above; rotation 0 or 2; hour 0-24 (the clock is frozen); scale: how many times the picture is enlarged. Five sample accounts (work, personal, client-a, research, lab) run, the others sit idle.
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\of"), [string]$Shots = "office,0,0,12,3", [string]$Lang = "en")
$home_ = Join-Path $env:TEMP "ct-dev\officehome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$asm.GetType('ClaudeTogether.Loc').GetField('Lang').SetValue($null, $Lang)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$acctT = $asm.GetType('ClaudeTogether.Account')
$listT = [Collections.Generic.List[object]].GetGenericTypeDefinition().MakeGenericType($acctT)
$list = [Activator]::CreateInstance($listT)
$stateT = $asm.GetType('ClaudeTogether.CardState')
$dictT = [Collections.Generic.Dictionary[string,object]].GetGenericTypeDefinition().MakeGenericType([string], $stateT)
$states = [Activator]::CreateInstance($dictT)
$running = [Enum]::Parse($stateT, 'Running')
$presT = $asm.GetType('ClaudeTogether.Presence')
$pdictT = [Collections.Generic.Dictionary[string,object]].GetGenericTypeDefinition().MakeGenericType([string], $presT)
$pres = [Activator]::CreateInstance($pdictT)
$k = 0
foreach ($n in 'work', 'personal', 'client-a', 'research', 'lab') {
  $a = [Activator]::CreateInstance($acctT); $a.Name = $n; $a.Desktop = 'secondary'
  $list.Add($a); $states[$n] = $running
  $pres[$n] = [Enum]::Parse($presT, $(if ($k -lt 3) { 'Busy' } else { 'Idle' })); $k++
}
$hud = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.HudModel'))
$hud.Sub = "5 accounts · 4 running"; $hud.RunText = "Run all"; $hud.ViewText = "Classic view"; $hud.DecorateText = "Decorate"; $hud.ShowView = $true; $hud.ShowDecorate = $true
$v.SetHud($hud)
$office = $asm.GetType('ClaudeTogether.OfficeState').GetMethod('Default').Invoke($null, $null)
$names = 'work', 'personal', 'client-a', 'research', 'lab'
for ($d = 0; $d -lt 5; $d++) { $office.Desks[$d].Account = $names[$d] }
$v.SetOffice($office)
$v.SetAccounts($list, $states, $pres)
$v.Freeze(([datetime]'2026-06-15').AddHours(12), 5000)
$v.Simulate(1)
foreach ($s in $Shots.Split(';')) {
  $a = $s.Split(','); $name = $a[0]; $floor = [int]$a[1]; $rot = [int]$a[2]; $hour = [double]$a[3]; $scale = [int]$a[4]
  $v.SetFloor($floor); $v.SetRotation($rot)
  $v.Freeze(([datetime]'2026-06-15').AddHours($hour), 5000)
  $v.Simulate(6)
  $pic = $vt.GetMethod('Picture').Invoke($v, $null)
  $big = New-Object Drawing.Bitmap ($pic.Width * $scale), ($pic.Height * $scale)
  $g = [Drawing.Graphics]::FromImage($big); $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
  $g.DrawImage($pic, (New-Object Drawing.Rectangle 0, 0, $big.Width, $big.Height), (New-Object Drawing.Rectangle 0, 0, $pic.Width, $pic.Height), 'Pixel'); $g.Dispose()
  $big.Save("$Out-$name.png"); "$name saved ($($pic.Width)x$($pic.Height))"
}
