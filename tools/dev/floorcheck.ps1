# Compiles and runs the floor and city tests (FloorTests + UpperTests, the world and core sources) in a throw-away home folder. Prints ALL PASS or the failures.
# Usage: powershell -File tools\dev\floorcheck.ps1
$root = Split-Path (Split-Path $PSScriptRoot)
Set-Location $root
$work = Join-Path $env:TEMP "ct-dev"
New-Item -ItemType Directory -Force $work | Out-Null
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$exe = Join-Path $work "floorcheck.exe"
& $csc /nologo /codepage:65001 /main:FloorCheck "/out:$exe" /r:System.Management.dll /r:System.Web.Extensions.dll /r:System.Core.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll src\Localization.cs src\Core\*.cs src\World\*.cs tests\FloorTests.cs tests\UpperTests.cs tests\FloorCheck.cs 2>&1 | Select-String -NotMatch warning | Select-Object -First 20
$env:CLAUDE_TOGETHER_HOME = Join-Path $work "testhome"
& $exe 2>&1 | Select-Object -Last 40
