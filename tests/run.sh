#!/bin/sh
# Compiles the core with CoreTests and runs it in a throw-away home folder. Needs Mono.
set -e
cd "$(dirname "$0")/.."
WORK=$(mktemp -d)
BIN="$WORK/bin"; FAKE_HOME="$WORK/home"
mkdir -p "$BIN" "$FAKE_HOME/.config" "$WORK/fakebin"
# Stand-in for 'cmd /c mklink /J <link> <target>' so folder links work off Windows.
printf '#!/bin/sh\nln -s "$5" "$4"\n' > "$WORK/fakebin/cmd.exe"
chmod +x "$WORK/fakebin/cmd.exe"
CORE=$(grep -v '^#' tests/sources.txt | tr '\n' ' ')
mcs -sdk:4.5 -langversion:5 -main:CoreTests -out:"$BIN/tests.exe" \
  -r:System.Management.dll -r:System.Web.Extensions.dll -r:System.Core.dll -r:System.IO.Compression.dll -r:System.IO.Compression.FileSystem.dll \
  $CORE tests/CoreTests.cs tests/AgentTests.cs tests/FloorTests.cs tests/UpperTests.cs tests/LayerTests.cs tests/AssetTests.cs tests/MapTests.cs tests/ConnectTests.cs tests/EditTests.cs tests/LightTests.cs tests/AirportTests.cs tests/InteriorTests.cs tests/AnnexTests.cs tests/SheetTests.cs tests/EntranceTests.cs tests/FinalTests.cs tests/ZooHouseTests.cs tests/ZooTests.cs tests/AnimalTests.cs tests/PortTests.cs tests/SeaTests.cs tests/CoachTests.cs tests/StationTests.cs tests/TowerTests.cs tests/FuelTests.cs tests/DriveTests.cs tests/FoodTests.cs tests/CommerceTests.cs tests/SchoolTests.cs tests/HospitalTests.cs tests/MuseumTests.cs tests/ChurchTests.cs tests/FollowTests.cs tests/ResidentTests.cs tests/SiteTests.cs tests/HomeTests.cs tests/TalkTests.cs tests/PeopleTests.cs tests/OutingTests.cs tests/UpdateTests.cs
HOME="$FAKE_HOME" XDG_CONFIG_HOME="$FAKE_HOME/.config" PATH="$WORK/fakebin:$PATH" mono "$BIN/tests.exe"
