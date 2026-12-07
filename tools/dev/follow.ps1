# The follow camera: an agent is sent to the market and followed, from the office door through the street into the building, then home; pictures of the menu, the card, the street and the room.
# powershell -File tools\dev\follow.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Hour 11]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\follow"), [double]$Hour = 11, [string]$Lang = "en")
$home_ = Join-Path $env:TEMP "ct-dev\followhome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_MAP_SEED = '0'
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$asm.GetType('ClaudeTogether.Loc').GetField('Lang').SetValue($null, $Lang)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$v = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.FloorView'))
$vt = $v.GetType()
$v.Width = 1280; $v.Height = 800
$acctT = $asm.GetType('ClaudeTogether.Account')
$list = [Activator]::CreateInstance([Collections.Generic.List[object]].GetGenericTypeDefinition().MakeGenericType($acctT))
$stateT = $asm.GetType('ClaudeTogether.CardState')
$states = [Activator]::CreateInstance([Collections.Generic.Dictionary[string,object]].GetGenericTypeDefinition().MakeGenericType([string], $stateT))
$presT = $asm.GetType('ClaudeTogether.Presence')
$pres = [Activator]::CreateInstance([Collections.Generic.Dictionary[string,object]].GetGenericTypeDefinition().MakeGenericType([string], $presT))
$names = 'work', 'personal', 'client-a'
foreach ($n in $names) {
  $a = [Activator]::CreateInstance($acctT); $a.Name = $n; $a.Desktop = 'secondary'
  $list.Add($a); $states[$n] = [Enum]::Parse($stateT, 'Running'); $pres[$n] = [Enum]::Parse($presT, 'Idle')
}
$office = $asm.GetType('ClaudeTogether.OfficeState').GetMethod('Default').Invoke($null, $null)
for ($d = 0; $d -lt 3; $d++) { $office.Desks[$d].Account = $names[$d] }
$v.SetOffice($office)
$v.SetAccounts($list, $states, $pres)
$v.Freeze(([datetime]'2026-06-15').AddHours($Hour), 5000)
$v.Simulate(2)
$crowd = $vt.GetField('crowd', $bf).GetValue($v)
$crowd.OutingChance = 0
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
function Lvl() { $vt.GetField('level', $bf).GetValue($v) }
function Pic($name) { [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null); $pic = $vt.GetMethod('Picture').Invoke($v, $null); $pic.Save("$Out-$name.png"); $pic.Dispose() }
$kindT = $asm.GetType('ClaudeTogether.InteriorKind')
Pic 'office'
$v.OpenCard('work'); Pic 'card'; $v.CloseCard()
$vt.GetMethod('ShowFollowMenu', $bf).Invoke($v, $null); Pic 'menu'
[void]$vt.GetMethod('CloseMenu', $bf).Invoke($v, $null)
$sent = $crowd.SendOut('work', [Enum]::Parse($kindT, 'Market'))
Check $sent "the worker is sent to the market"
$v.Follow('work')
Check ($v.Following -eq 'work') "the camera follows it"
$t = 0; $sawStreet = $false; $sawRoom = $false; $shotStreet = $false
while ($t -lt 900 -and -not $sawRoom) {
  $v.Simulate(0.5); $t += 0.5
  $l = Lvl
  if ($l -eq 2) { $sawStreet = $true; if (-not $shotStreet -and $t -gt 8) { Pic 'street'; $shotStreet = $true } }
  if ($l -eq 3) { $sawRoom = $true }
}
Check $sawStreet "the camera went out into the street ($t s)"
Check $sawRoom "the camera went into the building with it"
$v.Simulate(4); Pic 'room'
# it comes out again
$cameOut = $false
while ($t -lt 1800 -and -not $cameOut) { $v.Simulate(0.5); $t += 0.5; if ((Lvl) -eq 2) { $cameOut = $true } }
Check $cameOut "the camera comes out of the building when the person does"
$v.Simulate(3); Pic 'street2'
# home and back
$v.FollowHome('work'); $v.Simulate(8)
Check ((Lvl) -eq 3) "the home of the account can be shown"
Pic 'home'
$v.BackToOffice(); $v.Simulate(12)
Check (((Lvl) -eq 0) -and ($v.Following -eq $null)) "back to the office lets go"
Pic 'back'
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
