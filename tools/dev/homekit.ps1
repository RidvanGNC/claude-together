# Pictures of the art of the homes, for looking at it closely. Builds the program (into a folder of this checkout) and draws:
#   piece:<kind>      every look of a piece in four directions, with people (HomeThing numbers; "pieces" draws all of them)
#   flat:<key>        a flat (design*100+unit), "entrance:<design>" the entrance of a block
# Usage: powershell -File tools\dev\homekit.ps1 -What piece:1,flat:0 [-People 2] [-Hour 12] [-Theme -1] [-Zoom 3] [-NoBuild]
param([string[]]$What = @('flat:0'), [int]$People = 2, [double]$Hour = 12, [int]$Theme = -1, [int]$Zoom = 3, [switch]$NoBuild, [string]$Out = "")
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
# loaded from bytes so that the next build can write the file again
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Join-Path $work "out\ClaudeTogether.exe")))
[void]$asm.GetType('ClaudeTogether.Theme').GetMethod('Init', $bf).Invoke($null, $null)
$wa = $asm.GetType('ClaudeTogether.WorldArt')
$list = @()
foreach ($w in ($What -split ',')) {
  if ($w -eq 'pieces') {
    $all = $asm.GetType('ClaudeTogether.HomePieces').GetProperty('All', $bf)
    $dict = if ($all) { $all.GetValue($null) } else { $asm.GetType('ClaudeTogether.HomePieces').GetField('All', $bf).GetValue($null) }
    foreach ($k in $dict.Keys) { $list += "piece:$k" }
  } else { $list += $w }
}
foreach ($w in $list) {
  try {
    $bmp = $wa.GetMethod('HomePreview', $bf).Invoke($null, [object[]]@([string]$w, [int]$Theme, [double]$Hour, [int]$People, [int]$Zoom))
    $name = Join-Path $Out (($w -replace ':', '') + "-p$People-h$([int]$Hour)-t$Theme.png")
    $bmp.Save($name); "{0}  {1}x{2}  {3}" -f $w, $bmp.Width, $bmp.Height, $name
    $bmp.Dispose()
  } catch { "FAILED $w : $($_.Exception.InnerException.Message)"; $_.Exception.InnerException.StackTrace }
}
