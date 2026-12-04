# Opens the asset manager window from the built exe (no user in front of it), drives it like a person would and saves screenshots.
# Usage: powershell -File tools\dev\assetui.ps1 [-Exe <ClaudeTogether.exe>] [-Out <prefix>]
# It works in a throw-away home folder, so the real assets are never touched. Prints one line per check (OK / FAIL) and the screenshots' names.
param([string]$Exe = (Join-Path $env:TEMP "ct-dev\out\ClaudeTogether.exe"), [string]$Out = (Join-Path $env:TEMP "ct-dev\ui"))
$home_ = Join-Path $env:TEMP "ct-dev\uihome"
if (Test-Path $home_) { Remove-Item $home_ -Recurse -Force }
New-Item -ItemType Directory -Force $home_ | Out-Null
$env:CLAUDE_TOGETHER_HOME = $home_
$env:CLAUDE_TOGETHER_DEV = "1"
Add-Type -AssemblyName System.Windows.Forms, System.Drawing
$asm = [Reflection.Assembly]::LoadFrom($Exe)
$bf = [Reflection.BindingFlags]'Public,NonPublic,Instance,Static'
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$form = [Activator]::CreateInstance($asm.GetType('ClaudeTogether.AssetManagerForm'))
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
Shot "start"
Check ($form.ListCount -gt 100) "the list shows all the assets ($($form.ListCount))"
$form.FilterIncomplete($true); Check ($form.ListCount -gt 100) "only incomplete: everything of the city (nothing of it has views yet)"; $form.FilterIncomplete($false)
$form.SearchFor("lamp"); Check ($form.ListCount -ge 1 -and $form.ListCount -lt 10) "search finds the lamp ($($form.ListCount))"; $form.SearchFor("")
[void]$form.SelectAsset("prop.street.lamp"); [Windows.Forms.Application]::DoEvents()
Check (-not $form.SaveEnabled) "an incomplete asset cannot be saved"
Shot "lamp"
$form.TypeInto("height", "52")
Check (-not $form.SaveEnabled) "a change alone does not open Save (views missing)"
$form.TypeInto("view-i", "front"); $form.TypeInto("view-j", "side")
Check ($form.SaveEnabled) "with both views Save opens"
$form.TypeInto("height", "tall")
Check (-not $form.SaveEnabled) "text that is not a number closes Save"
Shot "bad-text"
$form.TypeInto("height", "52")
Check ($form.SaveEnabled) "a number opens Save again"
$form.ClickSave(); [Windows.Forms.Application]::DoEvents()
$core = $asm.GetType('ClaudeTogether.AssetRegistry').GetProperty('Current').GetValue($null)
$lamp = $core.Get("prop.street.lamp")
Check ($lamp.Footprint.Height -eq 52 -and -not $lamp.Legacy) "saved: height 52, no longer legacy"
Shot "saved"
[void]$form.SelectAsset("vehicle.tram"); Shot "tram"
[void]$form.SelectAsset("building.hospital"); Shot "hospital"
[void]$form.SelectAsset("plant.tree.pine"); Shot "pine"
[void]$form.SelectAsset("interior.mosque.minbar"); [Windows.Forms.Application]::DoEvents()
Check (-not $form.SaveEnabled) "a piece of a room can be looked at but not saved"
Shot "room-piece"
[void]$form.SelectAsset("vehicle.saloon"); Shot "saloon-lights"
$form.TypeInto("lights", "shape=bogus"); Shot "bad-light"
$form.TypeInto("lights", "shape=cone src=16,0,6 core=3 outer=50 cone=40 steps=4 when=night"); Shot "cone-light"
$form.Close()
"screens: $Out-*.png"
if ($bad -eq 0) { "ALL PASS" } else { "FAILURES: $bad" }
