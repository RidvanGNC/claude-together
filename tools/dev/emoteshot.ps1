# Shows feelings in the office: runs the floor until some workers show a feeling, then takes a picture: powershell -File toolsdevemoteshot.ps1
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
$cf = $vt.GetField('crowd', $bf)
$best = 0; $bestSec = 0
for ($sec = 0; $sec -lt 1500; $sec += 3) {
  $v.Simulate(3)
  $crowd = $cf.GetValue($v)
  $shown = 0
  foreach ($npc in $crowd.Npcs) { if ([int]$npc.Showing -ne 0 -and $npc.ShowLeft -gt 0 -and $npc.Level -eq 0 -and -not $npc.Outside -and -not $crowd.IsHidden($npc)) { $shown++ } }
  if ($shown -gt $best) { $best = $shown; $bestSec = $sec; if ($best -ge 2) { break } }
}
$pic = $vt.GetMethod('Picture').Invoke($v, $null)
$scale = 3
$big = New-Object Drawing.Bitmap ($pic.Width * $scale), ($pic.Height * $scale)
$g = [Drawing.Graphics]::FromImage($big); $g.InterpolationMode = 'NearestNeighbor'; $g.PixelOffsetMode = 'Half'
$g.DrawImage($pic, (New-Object Drawing.Rectangle 0, 0, $big.Width, $big.Height), (New-Object Drawing.Rectangle 0, 0, $pic.Width, $pic.Height), 'Pixel'); $g.Dispose()
$big.Save("$Out-emotes.png")
if ($best -gt 0) { "ALL OK: $best workers show a feeling (after $bestSec s); picture $Out-emotes.png" } else { "FAIL: nobody showed a feeling" }
