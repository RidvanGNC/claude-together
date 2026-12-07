# Compiles and runs the floor and city tests (FloorTests + UpperTests with the logic-only sources of tests\sources.txt) in a throw-away home folder.
# Prints ALL PASS or the failures. Usage: powershell -File tools\dev\floorcheck.ps1
$root = Split-Path (Split-Path $PSScriptRoot)
Set-Location $root
$work = Join-Path $env:TEMP "ct-dev"
if ($root -match 'worktrees') { $work = Join-Path $env:TEMP ("ct-dev\wt-" + (Split-Path $root -Leaf)) }     # checkouts side by side do not share a folder
New-Item -ItemType Directory -Force $work | Out-Null
$csc = "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
$exe = Join-Path $work "floorcheck.exe"
if (Test-Path $exe) { Remove-Item $exe -Force }
$sources = Get-Content tests\sources.txt | Where-Object { $_ -and -not $_.StartsWith("#") } | ForEach-Object { $_.Replace("/", "\") }
$out = & $csc /nologo /codepage:65001 /main:FloorCheck "/out:$exe" /r:System.Management.dll /r:System.Web.Extensions.dll /r:System.Core.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll @sources tests\FloorTests.cs tests\UpperTests.cs tests\LayerTests.cs tests\AssetTests.cs tests\MapTests.cs tests\ConnectTests.cs tests\EditTests.cs tests\LightTests.cs tests\AirportTests.cs tests\InteriorTests.cs tests\AnnexTests.cs tests\SheetTests.cs tests\EntranceTests.cs tests\FinalTests.cs tests\ZooHouseTests.cs tests\ZooTests.cs tests\AnimalTests.cs tests\PortTests.cs tests\SeaTests.cs tests\CoachTests.cs tests\StationTests.cs tests\TowerTests.cs tests\FuelTests.cs tests\DriveTests.cs tests\FoodTests.cs tests\CommerceTests.cs tests\SchoolTests.cs tests\HospitalTests.cs tests\MuseumTests.cs tests\ChurchTests.cs tests\FollowTests.cs tests\ResidentTests.cs tests\SiteTests.cs tests\HomeTests.cs tests\TalkTests.cs tests\PeopleTests.cs tests\OutingTests.cs tests\FloorCheck.cs 2>&1
$out | Select-String -NotMatch warning | Select-Object -First 20
if (-not (Test-Path $exe)) { Write-Output "COMPILE FAILED"; exit 1 }
$env:CLAUDE_TOGETHER_HOME = Join-Path $work "testhome"
Remove-Item (Join-Path $env:CLAUDE_TOGETHER_HOME "AppData\Roaming\claude-together\maps") -Recurse -Force -ErrorAction SilentlyContinue   # map files of earlier runs may be from other rules
& $exe 2>&1 | Select-Object -Last 40
