# Every floor covering of the homes side by side (WorldArt.HomeFloorSheet). Builds the program into a folder of this checkout and writes a PNG.
# Usage: powershell -File tools\dev\floorsheet.ps1 [-Theme 0] [-Tone 0,1,2] [-Hour 12] [-Zoom 3] [-NoBuild]
param([int]$Theme = 0, [string[]]$Tone = @('0'), [double]$Hour = 12, [int]$Zoom = 3, [switch]$NoBuild, [string]$Out = "")
$root = Split-Path (Split-Path $PSScriptRoot)
$tag = if ($root -match 'worktrees') { Split-Path $root -Leaf } else { 'main' }
$work = Join-Path $env:TEMP "ct-dev\kit-$tag"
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
foreach ($t in ($Tone -split ',')) {
  try {
    $bmp = $wa.GetMethod('HomeFloorSheet', $bf).Invoke($null, [object[]]@([int]$Theme, [int]$t, [double]$Hour, [int]$Zoom))
    $name = Join-Path $Out "floors-t$Theme-c$t-h$([int]$Hour)-z$Zoom.png"
    $bmp.Save($name); "{0}x{1}  {2}" -f $bmp.Width, $bmp.Height, $name
    $bmp.Dispose()
  } catch { "FAILED : $($_.Exception.InnerException.Message)"; $_.Exception.InnerException.StackTrace }
}
