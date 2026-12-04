# Opens the character manager window from the built exe (no user in front of it), drives it like a person would and saves screenshots.
# Usage: powershell -File tools\dev\charui.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>] [-Lang en|tr]
# It works in a throw-away home folder, so the real characters are never touched. Prints one line per check (OK / FAIL) and the screenshots' names.
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\char"), [string]$Lang = 'tr')
$home_ = Join-Path $env:TEMP "ct-dev\charhome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_DEV = "1"
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
$asm.GetType('ClaudeTogether.Loc').GetField('Lang', $bf).SetValue($null, $Lang)
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$form = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.CharacterManagerForm'))
$form.Show()
[Windows.Forms.Application]::DoEvents()
$bad = 0
function Check($ok, $name) { if ($ok) { "OK   $name" } else { "FAIL $name"; $script:bad++ } }
function Shot($name) {
  [Windows.Forms.Application]::DoEvents()
  $bmp = New-Object Drawing.Bitmap $form.Width, $form.Height
  $form.DrawToBitmap($bmp, (New-Object Drawing.Rectangle 0, 0, $form.Width, $form.Height))
  $bmp.Save("$Out-$name.png"); $bmp.Dispose()
}
$form.Advance(0.3)
Shot "start"
Check ($form.SavedCount -eq 0) "nothing is saved in a new home"
$form.ChooseBody(0); $men = @($form.Choices(0), $form.Choices(1), $form.Choices(2), $form.Choices(3))
$form.ChooseBody(1); $women = @($form.Choices(0), $form.Choices(1), $form.Choices(2), $form.Choices(3))
$form.ChooseBody(2); $kids = @($form.Choices(0), $form.Choices(1), $form.Choices(2), $form.Choices(3))
Check (($men + $women + $kids | Where-Object { $_ -ge 4 }).Count -eq 12) "all twelve categories offer clothes (man $men, woman $women, child $kids)"
$form.ChooseBody(1)
$form.ChooseGarment(0, "Headscarf"); $form.ChooseGarment(1, "Long robe"); $form.ChooseGarment(3, "Socks")
$form.ChoosePose(0); $form.Advance(0.2)
Shot "robe"
$before = $form.LookKey
$form.SaveAs("work")
Check ($form.SavedCount -eq 1) "a character is saved under a name"
$form.ChooseBody(0); $form.ChoosePlace(4); $form.ChoosePose(1); $form.Advance(0.25)
Check ($form.LookKey -ne $before) "choosing another body and place changes the look"
Shot "police"
$form.SaveAs("guard")
$form.LoadSaved("work")
Check ($form.LookKey -eq $before) "loading brings the saved look back"
$form.ChooseBody(2); $form.ChoosePlace(3); $form.ChoosePose(5); $form.Advance(0.3)
Shot "child-sport"
$form.SaveAs("kid")
$form.RemoveSaved("guard")
Check ($form.SavedCount -eq 2) "a deleted character leaves the list"
$file = Get-Content (Join-Path $home_ "AppData\Roaming\claude-together\assets\characters.json") -Raw
Check ($file -match '"removed":\[\{' -and $file -match '"guard"') "and is kept among the removed ones in the file"
$form.ChooseBody(0); $form.ChoosePlace(5); $form.ChoosePose(4); $form.Advance(0.2)
Shot "worker"
$form.SaveAs("kid")
$form.Close()
"screens: $Out-*.png"
if ($bad -eq 0) { "ALL PASS" } else { "FAILURES: $bad" }
