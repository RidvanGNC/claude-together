# The people of closed accounts at home and in the city: all accounts closed in the evening, pictures of one walking home, its flat, and the walk to the office when its account opens.
# powershell -File tools\dev\residents.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Hour 18]
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\res"), [double]$Hour = 18, [string]$Lang = "en")
$home_ = Join-Path $env:TEMP "ct-dev\reshome"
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
$v.Simulate(2)
$crowd = $vt.GetField('crowd', $bf).GetValue($v)
$crowd.OutingChance = 0
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
# every account closes
foreach ($n in $names) { $pres[$n] = [Enum]::Parse($presT, 'Away'); $states[$n] = [Enum]::Parse($stateT, 'Ready') }
$v.SetAccounts($list, $states, $pres)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
function Pic($name) {
  [void]$vt.GetMethod('Compose', $bf).Invoke($v, $null)
  $pic = $vt.GetMethod('Picture').Invoke($v, $null); $pic.Save("$Out-$name.png"); $pic.Dispose()
}
$who = $null; $t = 0
while ($t -lt 400 -and -not $who) {
  $v.Simulate(1); $t++
  foreach ($n in $names) { $w = $crowd.WhereIs($n); if ($w.Kind.ToString() -eq 'Street' -and $crowd.Find($n) -eq $null) { $who = $n; break } }
}
Check ($who -ne $null) "somebody walks home through the street after the accounts closed ($t s)"
if ($who) { $v.Simulate(3) }
$v.SetFloor(2); $v.Simulate(0.2)
Pic 'city'
$homeOf = $crowd.HomeFor($who)
"home of ${who}: $($homeOf.Id) key $($homeOf.Key)"
# at home
$left = 0
while ($left -lt 900 -and $crowd.WhereIs($who).Kind.ToString() -ne 'Home') { $v.Simulate(2); $left += 2 }
Check ($crowd.WhereIs($who).Kind.ToString() -eq 'Home') "it gets home ($left s)"
$v.ShowRoom("Home:$($homeOf.Key)"); $v.Simulate(5)
Pic 'flat'
$life = $vt.GetField('room', $bf).GetValue($v)
$guest = $false
foreach ($p in $life.People) { if ($p.Guest -eq $who) { $guest = $true } }
Check $guest "its person is in its flat"
if ($bad -eq 0) { "ALL OK: pictures $Out-*.png" } else { "FAILED: $bad" }
