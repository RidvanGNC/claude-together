# Builds the GUI and the CLI with the compiler of Windows into a folder (default: %TEMP%\ct-dev\out). Usage: powershell -File tools\dev\build.ps1 [-Out folder]
param([string]$Out = (Join-Path $env:TEMP "ct-dev\out"))
$ErrorActionPreference = "Stop"
$root = Split-Path (Split-Path $PSScriptRoot)
if (-not $PSBoundParameters.ContainsKey('Out') -and $root -match 'worktrees') { $Out = Join-Path $env:TEMP ("ct-dev\wt-" + (Split-Path $root -Leaf) + "\out") }
Set-Location $root
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
New-Item -ItemType Directory -Force $Out | Out-Null
$refs = @("/r:System.Windows.Forms.dll","/r:System.Drawing.dll","/r:System.Management.dll","/r:System.Web.Extensions.dll","/r:System.Core.dll","/r:System.IO.Compression.dll","/r:System.IO.Compression.FileSystem.dll")
& $csc /nologo /codepage:65001 /target:winexe "/out:$Out\ClaudeTogether.exe" /win32icon:assets\app.ico @refs /recurse:src\*.cs
if ($LASTEXITCODE -ne 0) { Write-Output "GUI BUILD FAILED"; exit 1 }
& $csc /nologo /codepage:65001 /target:exe /define:CLI "/out:$Out\claude-together.exe" /win32icon:assets\app.ico @refs /recurse:src\*.cs
if ($LASTEXITCODE -ne 0) { Write-Output "CLI BUILD FAILED"; exit 1 }
Write-Output "BUILD OK ($Out)"
