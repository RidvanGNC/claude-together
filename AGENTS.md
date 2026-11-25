# AGENTS.md

Guide for AI assistants working with or inside this repository. Humans: see [README.md](README.md).

**Project:** `claude-together`, a Windows tool that runs several accounts of Claude and ChatGPT (Codex) side by side on one PC.
**Binaries:** `ClaudeTogether.exe` (GUI) and `claude-together.exe` (CLI), built from the same C# 5 source.
**License:** MIT, © 2026 Rıdvan Gonca. Keep the copyright header in every source file.

## Scope: your own accounts, on your own computer

This tool is for **people working with their own Claude and ChatGPT accounts on their own computer**: several accounts side by side, with common settings, and their own work split or handed off between them, by hand or with an agent they direct.

It is **not** for selling, renting or sharing accounts, or for giving other people access to an account. It has no network code except the automatic update check and two optional features the user can switch on (the weather and the prayer times, see below), sends no data about the user or the accounts anywhere and has no remote access.

As an agent you must:

- Work only with accounts that belong to the user, on the user's computer.
- **Never** help set up account sharing, resale or access for other people.
- **Never** add network code, telemetry or remote control to this project. The one exception is the update check in `src/Core/Core.Update.cs`: a single request for the latest release of this project on GitHub (and the download of a release the user agreed to install). The only other requests are the two optional online features in `src/Core/Core.Online.cs` (weather and prayer times, see "Optional online features"): off until the user switches them on, one request each at a fixed rhythm, nothing but a rounded place in them. Do not add any other request, do not send anything about the user or the accounts, and keep every off switch working.
- Run state-changing commands (`setup`, `login`, `open`, `close`, `skill install`, `install`, `uninstall`) only when the user asked for them in this conversation.
- Use `delegate` when the user's task calls for handing work to another of their accounts (see below). Do not loop on usage-limit errors; report them to the user.

Read-only commands (`list`, `scan`, `whoami`, `env`, `activity`, `version`, `help`) are fine to use to answer questions. `hooks install` and `remove` change the settings of the user's agents: run them only when the user asked for it.

## Using the CLI (for the user's own terminal)

Windows only. Commands are written for `cmd`/PowerShell.

| Goal | Command |
| --- | --- |
| See accounts, login and running state | `claude-together list` (add `--json` to parse) |
| First-time setup (backs up, then shares data) | `claude-together setup <primary> [<other>...]` |
| Add or remove an account | `claude-together add <name> [--provider claude\|chatgpt]` / `remove <name>` |
| Sign an account in | `claude-together login <name>` (ChatGPT: runs `codex login` with the account's `CODEX_HOME`) |
| Open or close Claude Desktop | `claude-together open [<name>...] [--all]` / `close ...` |
| Run Claude Code (or Codex) as an account | `claude-together run <name> [-- <cmd>]` (default `claude` or `codex`) |
| What each chat is doing | `claude-together activity [--json]` (needs the hooks) |
| Let the agents report their chats | `claude-together hooks install` / `remove` / `status` |
| Show an account's env vars | `claude-together env <name> --shell cmd\|powershell\|json` |
| Find accounts, including unregistered folders | `claude-together scan --json` |
| Which account am I, may I delegate? | `claude-together whoami --json` |
| Hand a task to another account | `claude-together delegate <name> --prompt-file brief.md --cwd <dir> --json` |
| Let every account's agent know about this | `claude-together skill install` / `remove` |
| Back up or recover | `claude-together backup` / `recover` |
| Install the portable files without the MSI | `claude-together install` / `uninstall` (PATH and Start Menu shortcut) |

Options: `-y/--yes` skip prompts, `--json`, `--all`, `--shell`, `--lang en|tr`. `delegate` also takes `--prompt`, `--prompt-file` (`-` reads stdin), `--cwd`, `--max-turns`, `--timeout`, `--allow-edits`, and extra Claude Code options after `--`.
Set `CLAUDE_TOGETHER_LANG=en` for stable English output.
Exit codes: `0` ok, `1` error, `2` usage, `3` user action needed (for example, an account must sign in).

Notes for answering questions:

- `<primary>` is the account currently signed in to the normal Claude window.
- `remove` only unlists an account. Its data stays on disk.
- Nothing is ever deleted. Moved data gets a suffix: `.backup-`, `.old-`, `.parked-`, `.station-`, `.pre-share-`.

## Handing work to another account (`delegate`)

Claude Code's built-in subagents run in the current session's account. To use another of the user's accounts, `delegate` starts a separate `claude -p` session with that account's `CLAUDE_CONFIG_DIR`. Local only.

1. **Find targets:** `claude-together scan --json`. Use entries with `registered: true` and `codeSignedIn: true`. Entries with `registered: false` are hints; ask the user first.
2. **Check yourself:** `claude-together whoami --json`. When `canDelegate` is `false` you are already a delegated session and must not delegate again.
3. **Write a complete brief** to a file. The other session sees none of this conversation: goal, folder, files, expected result and format.
4. **Run it:** `claude-together delegate <name> --prompt-file brief.md --cwd <dir> --json`. The session is read-only unless you pass `--allow-edits`. If it edits files, give it its own git worktree or folder.
5. **Check the result:** one JSON object with `exitCode`, `timedOut`, `output`, `error`. Verify the output before relying on it. Exit codes of `delegate`: `0` ok, `1` session failed or timed out, `2` usage error (including the depth limit), `3` target has no Claude Code sign-in.

The target runs with its own sign-in: `ANTHROPIC_API_KEY`, `ANTHROPIC_AUTH_TOKEN` and `CLAUDE_CODE_OAUTH_TOKEN` are removed from its environment. `CLAUDE_TOGETHER_ACCOUNT` and `CLAUDE_TOGETHER_DEPTH` are set for it. Prompts travel through standard input, so quoting is not an issue.

`claude-together skill install` puts a short skill with these steps into the shared skills folder, so every account's agent finds it.

## Updates (the only network code)

`Updates` (`src/Core/Core.Update.cs`, UI in `src/Ui/UpdateUi.cs`, wiring in `HomePage` and `GuiHost.Run`): when the home window opens the program asks `https://api.github.com/repos/RidvanGNC/claude-together/releases/latest` once (User-Agent `claude-together/<version>`, nothing else sent), unless the user switched it off (settings menu, saved in `%APPDATA%\claude-together\settings.json`) or `CLAUDE_TOGETHER_NO_UPDATE_CHECK=1` is set. A higher version than `RunningVersion` (the assembly version, from `Cli.Version`) opens `UpdateForm`: notes, **Update now**, **Later**, **Skip this version**, and a switch for the check at start. The menu has **Check for updates** (always answers).

Installing: `Updates.Prepare` downloads the MSI (when `Installer.MsiInstalled()` and the program runs from `Installer.InstallDir`) or the portable zip to `%APPDATA%\claude-together\updates\<version>`, checks it against `SHA256SUMS.txt` of the same release (no checksum, no install; the release page opens instead), unpacks the zip without letting an entry leave its folder, and for the zip checks that the exe is the announced version. `LaunchApplier` then starts a copy of the program from `updates\runner` with `--apply-update <msi|zip> <staged> <install folder> <pid> <old version>` and the window closes; that copy (see `GuiHost.Run`, before the one-instance mutex) waits for the old process, runs `msiexec /i ... /passive /norestart` or copies the files over the install folder, and starts the program again with `--updated <old version>`, which makes `HomePage` say "Updated from X to Y". Nothing is deleted from the install; staged files are cleaned at the next start. A failed update starts the old version again and says why.

To try it without publishing a release: set `CLAUDE_TOGETHER_UPDATE_FEED` to a file (or URL) that holds a GitHub release answer (asset URLs may be `file:///` URLs) and `CLAUDE_TOGETHER_UPDATE_PRETEND_VERSION` to a lower version. `tests/UpdateTests.cs` does this with generated releases; keep it green when you change `Core.Update.cs`. Never put a token in the program, and never make the request carry anything but the version.

## Troubleshooting

| Symptom | Likely cause and fix |
| --- | --- |
| Exit code 3 from `open` | An account has not signed in. Run `login <name>`. |
| Exit code 3 from `delegate` | The target has no Claude Code sign-in. The user runs `claude-together run <name>`, then `/login`. |
| `A delegated session cannot delegate again.` | Depth limit (one level). Do the work yourself or report back. |
| Login lands in the wrong account | The browser is signed in to claude.ai with another account. Switch it first. |
| "Claude not found" | Claude Desktop is not installed (Store or standalone). Install it, then retry. |
| A previous login was interrupted | Run `claude-together recover`. The next app start also does this. |
| Shared files are copies, not links | Windows Developer Mode is off and file symlinks failed. Enable it, then rerun `setup`. |

Log file: `%APPDATA%\claude-together\app.log`.

## How it works (short)

- **Agent homes (`AGENT_BASE`):** new accounts live in `%USERPROFILE%\AGENT_BASE\CLAUDE_BASE\<name>` and `%USERPROFILE%\AGENT_BASE\CHATGPT_BASE\<name>` (`Paths.AgentBase/ClaudeBase/ChatGptBase`), so the user folder does not fill up. The folder of an account is stored with it (`Account.Dir`, in `profiles.json`); an account without one is from an earlier version and keeps `%USERPROFILE%\.claude-<name>` (`Core.HomeDir`). Nothing is moved: a home may be in use. Always go through `Core.HomeDir(account)`, never build `.claude-<name>` yourself.
- **Providers** (`src/Core/Providers.cs`): `claude` and `chatgpt`. What differs is in one place: the command, the home variable (`CLAUDE_CONFIG_DIR`, `CODEX_HOME`), the base folder, the shared items, how a sign-in looks (`Providers.SignedIn`: Codex keeps it in `auth.json`). `Account.Provider` is "claude" when a config file has none. Names are unique across providers (the office knows workers by name). A ChatGPT account has no window (`Desktop` = `none`): no Desktop code runs for it (`IsRunning` is false, `open`/`close` skip it); `open` in the GUI starts a terminal with `codex`, `login` runs `codex login`. `Core.InitAgentHome` links `sessions`, `skills`, `prompts` and `AGENTS.md` from `CHATGPT_BASE\shared` and writes `cli_auth_credentials_store = "file"` to the account's `config.toml` (otherwise Codex may use the Windows credential store and every account would share one sign-in). `delegate` is Claude only for now.
- Claude Code: `CLAUDE_CONFIG_DIR` = the account's home.
- Claude Desktop: `--user-data-dir=%APPDATA%\Claude-<name>` (the primary account keeps `%APPDATA%\Claude`).
- Shared data lives in `%USERPROFILE%\.claude-shared` and is linked into each account folder (junctions for folders, symlinks for files).
- **The default folder shares too:** `Core.EnsureDefaultShared` links the shared folders of `%USERPROFILE%\.claude` to the store (at `Distribute` and in `StartDesktop`, never while Claude Desktop runs). A Claude started outside the tool has no `CLAUDE_CONFIG_DIR` and would otherwise write chats where the accounts cannot find them ("not found on disk"). Existing content is merged with `CopyMissing` (files the store lacks only, never an overwrite) and the old folder is kept as `.pre-share-<stamp>`. Keep it that way: never overwrite a store file with a default-folder one.
- **Login station:** the `claude://` callback always opens the normal Claude instance. For a non-primary account the tool parks `%APPDATA%\Claude`, starts a clean Claude, waits for the user to sign in and quit, copies the result to `Claude-<name>`, and restores the parked data. `RecoverStation()` undoes an interrupted station.

## Optional online features (the weather and the prayer times)

The user's own wish (2026-11-24): the weather in the windows and workers who pray at the prayer times. Both need the internet, so both are **off until the user switches them on** in the menu ("Online (optional)"), switching on shows a dialog that says exactly what is asked of whom, and `CLAUDE_TOGETHER_NO_ONLINE=1` turns both off for good. `Online` (`Core.Online.cs`): the user types the name of their city (sent once to `geocoding-api.open-meteo.com`, the result is kept as coordinates rounded to two decimals in `settings.json`); the weather is one request to `api.open-meteo.com` every half hour (coordinates only); the prayer times are one request to `api.aladhan.com` per day (coordinates and the date; method 13, the Turkish Presidency of Religious Affairs). User-Agent `claude-together/<version>`, 8 second timeout, a failed request is tried again after five minutes and never reaches the user as an error. Nothing about accounts, folders, chats or the machine is ever in a request; do not add anything to them, and do not add other features that need the internet without the user asking and this section changed first. Parsing is pure and tested (`ParseWeather`, `ParsePrayerDay`, `PrayerDue`); `CLAUDE_TOGETHER_ONLINE_FEED=<folder>` with `place.json`, `weather.json`, `prayer.json` stands in for the internet in tests and screenshots. `OnlineFlow` (`src/Ui/OnlineUi.cs`) runs the timers; `FloorView.SetWeather` makes the windows show clouds, rain, snow, fog or a storm (`FloorAnim.WeatherTint`, `WeatherParticles`) and `SetPrayerDay` makes `StepPrayer` call `Crowd.CallToPrayer` at each prayer time.

## A small window: only the office

When the window is too small for the whole building at scale 2 the floor view does not go classic at once: it shows only the office (`FloorView.SetCompact`, `ViewGeo.Shown(compact)`, `CompactW`: the rooms on the right are cut off at the wall; at 180 degrees the left ones). The picture is still made whole and the workers in the hidden rooms go on; only what is painted and clicked is cropped (`ViewRect`, used by `Scale`, `Origin`, `Logical`, `OnPaint`). In that mode the header is the short one (`FloorHud.Buttons(..., compact)`, `Draw(..., compact)`: the name at small size, no Classic view and no Decorate button). Decorating needs the whole building. Only when even the office does not fit at scale 2 (`HomePage.ApplyMode`) is the classic view shown.

## Two floors and the elevator

The building has two floors of the same size (30 x 17 tiles), each a `Layout` (`Layout.Level` 0 or 1). Level 0 is the office (`FloorPlan.Build(office)`, the player decorates it, the workers live there). Level 1 is `FloorPlan.BuildUpper()`: lobby, corridor, two meeting rooms, storage, prayer room (mescit), tea house (çayhane); fixed, not decorated. The **elevator** (`PropKind.Elevator`, hung on columns 3 and 4 of row 0, `FloorPlan.ElevatorWall`, with `ElevatorFront` kept clear) is on both floors above the same spot, next to the front door; saved offices from before it lose only what stood there (`Decorating.OnElevator`). Doors of the upper floor are `DoorKind.Room`: cut into a wall face (a back row) like the front door, drawn by `FloorAnim.DoorAt`, joining a corridor tile with a room tile. New art goes in `FloorArt.Upper.cs`; lights for the floor above are `FloorArt.UpperEmitters`.

`FloorView` keeps `layout` (ground) for everything about workers and desks and adds `upper`, `level`, `Shown`. The elevator doors (`FloorArt.ElevatorDoors`, a lit cabin with mirror, handrail and buttons) open when the mouse is over them and for a worker (`Crowd.LiftOpen`, `FloorView.liftProgress`, 0.45 s to open): a worker arrives, waits for the door (`LiftStage` 1, 0.9 s), steps in, the door shuts, the ride is out of sight (stage 2), the door opens on the other floor (stage 3) and the worker steps out and walks on. Clicking the elevator (usual view only; `ElevatorAt`) starts `UseElevator`: the building fades to black (`FadeSeconds` 0.35 each way, driven by `Tick`, so tests can `Simulate` it), the floor switches in the dark, the picture comes back. The workers keep walking downstairs while the floor above is shown (the crowd is stepped always, drawn only at level 0). The floor above is shown in view 0 only: going up remembers the view and turns to 0 (`rotBeforeStairs`; `HomePage` does not save that as the player's choice, see `Upstairs`), coming down turns it back; there is no rotate or decorate button upstairs. The floor above has no animated workers yet, no turned views and no wall-hung things in turned views, like the ground floor.

## The life in the building (workers, cleaner, robot)

All in `src/World/Crowd*.cs` (`Crowd` is a partial class; one file per concern) and drawn by `FloorNpc*.cs`; pure data and rules, tested in `tests/UpperTests.cs`.

- **Two floors, one crowd.** A worker has a `Level`; a `Spot` has one. `GoTo` to a spot on the other floor walks to the elevator spot (`UpperSpots.Lift`, the same tiles on both floors), rides (2.4 s, out of sight, `LiftOpen` opens the door in `FloorAnim`) and walks on from the elevator on the other floor (`BeginRide`, `FinishRide`). The crowd keeps running whichever floor is shown.
- **Upstairs places** (`UpperSpots.Errands`): stand at the tea counter (`Pose.Tea`: fill a glass, drink), sit on a stool, pray on a rug (`Pose.Pray`: stand, bow, kneel, sit), sit at a meeting table, present in front of the screen (`Pose.Present`). The tea plan (and the phone plan) are only in `BuildPlan` when the crowd has a floor above: a crowd made without one (`new Crowd(layout, seed)`) lives exactly as before.
- **Meetings.** Workers whose chats have the same working folder (`Crowd.Projects`, set by the floor view from the chats) meet in a free meeting room when two or more of them (helpers count) are around, every few minutes (`TryStartMeetings`, `Meeting`): one presents, turning now and then between the people and the screen; while it looks at the screen each listener has a 25 percent chance to spin once on its chair (`SpinLeft`). A sub-agent of a chat (`Crowd.Helpers`) is a helper worker in a grey-blue shirt who comes along and is gone afterwards.
- **Prayer.** `CallToPrayer` (called at each prayer time when the online feature is on): free workers, and 60 percent of the busy ones, go to a rug, pray, and go back.
- **Phone and meal.** A worker rings up on the wall phone (`PropKind.Phone`, column 16 of the back wall, `FloorPlan.PhoneWall/PhoneFront`); 30 to 50 seconds later a courier comes to the front door (`Crowd.Orders`), hands over the bag and leaves; the worker eats at a table in the kitchen, washes its hands and goes back (`Npc.Delivery` keeps a busy worker from being sent back to the desk meanwhile).
- **The line for the toilets.** When every cabin is taken the worker waits in the hall (`TryQueue`, places in `QueueSpots`); after 10 seconds its face goes red, over 20 more seconds fully (`Npc.Blush`); the handle of each cabin door is red while somebody is in or on the way (`Crowd.CabinBusy`), green otherwise.
- **Staff** (`Crowd.Cleaning.cs`, only with a floor above, with a random generator of their own so the days of the workers do not change): the **cleaner** sits in the tea house, picks up rubbish, mops a line of tiles (each is wet for `WetSeconds`; 40 percent of the time she puts out a sign first) and changes a water jug when a cooler has been used `JugLife` (5) times (new jug from the storage room, the empty one back there). A worker who steps on a wet tile slips with 40 percent (`SlipLeft`: falls, lies, gets up). The **robot** wanders about the office on random ways; on a wet tile it spins and slides on. A **bin** pressed six times in six seconds spills rubbish (`SpillLitter`) that stays until the cleaner has picked it up. The cleaner and robot are drawn in the usual view only (not in the turned views, like everything that is not furniture).
- **Canteen and lunch** (`Crowd.Canteen.cs`, the room is in `FloorPlan.BuildUpper`, south band right: long tables, a serving bar, a tray cart, a cooker). `Crowd.Now` is the clock of the crowd (`FloorView` feeds it with the clock of the picture; tests set it and `AutoClock`). From `CookFrom` (11:30) the cleaner cooks at the canteen cooker; the bar serves from `LunchFrom` (12:00) to 13:15 (`Serving`). In that window each worker takes the plan `tray`, `serve`, `dine`, `trayback`, `desk` (`Npc.Lunching`): queue in the lane (`QueueId` "tray"/"serve", `CanteenLane`, the same queue code as the toilets), take a tray from the stack (`CleanTrays`, 16), have it filled, eat at a long table (`Spot.Id` "dine", nobody shares a seat), put the tray on the cart (`DirtyTrays`) and go back to the desk. The cleaner then carries the dirty trays to the kitchen sink and washes them (`CleanTask.Dishes`), so the stack is full again. Work papers (`Npc.HasDoc`): workers take papers from a bookshelf, sometimes read them at the shelf (`Pose.Read`) and put them back.
- **The cat** (`Crowd.Cat.cs`, art in `FloorNpc.Cat.cs`, only with a floor above, with a random generator of its own). Its things are fixed props in the floor plan: the bed (`PropKind.CatBed`, 15..16 x 15), the food and water bowls (`CatFood`, `CatWater`, 13 and 14 x 15) in the bottom right corner of the main office, and the litter box (`CatLitter`, 28 x 8) in the hall. The corner is blocked for decorating (`FloorPlan.CatCorner`, and `CatFront`, the row above, is a free zone; `Decorating.OnElevator` drops what a saved office had there). The `Cat` mostly sleeps in its bed (`CatMode.Sleep`), wakes, stretches and decides (`CatDecide`): litter box when `Bladder` is high, food when `Hunger` is high, water when `Thirst` is high, otherwise back to bed (55 percent), a walk to a random tile or sitting and washing. Eating takes 0.2 from `Food`, drinking 0.2 from `Water`, the box gets 0.25 `Dirt` per use; an empty bowl makes it sulk for a minute. The cleaner (`CleanTask.CatCare`) fills both bowls below 0.3 and cleans the box above 0.7. When the robot comes within about two tiles of a quiet cat (asleep, sitting, washing; at most every 75 s) `CatMeetsRobot(roll)` decides: below 0.25 it rides on the robot for 9 to 16 s, below 0.5 it runs after it for 7 to 11 s, otherwise nothing. The bowls and the box show their levels live (`FloorAnim.CatBowl`, `CatLitterLive`, `AnimFrame.CatFood/CatWater/CatDirt`). Doors open for the cat (`Crowd.PetNear`). The cat is drawn in the usual view only. Tests in `tests/UpperTests.cs` ("cat:", "robot:").

## The city outside (world view)

Clicking the front door of the office (`FloorView.MainDoorRect`, columns 1 and 2 of the back wall, `FloorPlan.MainDoor`) fades to the city (`FloorView.EnterWorld`, `level == 2`; the header gets a Back button, `HudModel.ShowBack`; clicking the office in the city goes back with `LeaveWorld`). The city is an **isometric** town (tiles of 48 x 24 pixels, `i` to the lower right, `j` to the lower left, like the picture of a city builder), drawn in code and alive all the time: `FloorView.StepCity` runs the traffic whether or not the city is shown. The map can be dragged with the left mouse button (`WorldArt.Drag`, limits `PanLimitX/Y`; a click without movement is a click).

- **Palette** (`src/Ui/Pal.cs`): the whole city is drawn from 22 ramps of 4 tones (88 colours; `Ramp`, `Pal.C(ramp, tone)`: 0 shadow, 1 wall in the shade, 2 wall in the light, 3 top and edges) and a few lights (`Pal.WarmLight`, `LampLight`, `Neon*`). `Pal.Shift` moves every colour with the time of day (darker and bluer at night, orange in the evening); lit windows, signs and lamps use the fixed light colours so they stay bright. New things must use the ramps.
- **Layout** (`src/World/City.cs`, pure): blocks of 9 tiles (2 of road, 1 of pavement, 5 of lot, 1 of pavement); `City.GroundAt(i, j)`; every lot (`City.Lot(bi, bj)`) is a house, two houses, flats, an office block, a shop, a park or pond, or one of the five special lots round our office: bank, mosque, police station, doner place, coffee house (`City.Special`), with buildings (`CityBuilding`), trees (`CityTree`) and small things (`CityProp`: bench, street lamp, hedge, bush, bin, flower tub, stop sign, table with sunshade, speed limit, crossing sign, parked police car, flag). Lot (1, 1) is ours (`WorldScene`).
- **Traffic** (`src/World/CityFlow.cs`, a simulation that only moves forward, run for 2.5 minutes when created): the lights (`CityFlow.Light`, cycle 22 s, with a pause in which both are red); cars follow their lane, keep a distance (`MinGap`), stop at the stop line on red (or yellow when they can stop) and queue, never enter a junction they cannot leave (the "box" rule), and drive off on green; people walk along the pavements and cross a road only while its cars are held (`CrossAllowed`). The garbage truck in the lane in front of our office is an obstacle for the cars (`TruckOn`, `TruckS0/S1`). Tests ("city:") prove it over 400 seconds: no two cars touch, nobody stays in a junction on red, nobody is hit, the cars queue, the people wait and cross.
- **Drawing** (`src/Ui/WorldIso.cs` the kit: boxes drawn as walls column by column with optional textures, polygons for roofs, `Iso.Turned` a box that can be tipped; `WorldBuildings.cs` the buildings with bricks, siding, stucco, blocks, windows with glints, curtains and lit panes at night, awnings, sign boards with lit letters, gable and flat roofs, the bank's columns and pediment, the mosque's domes and minaret; `WorldThings.cs` trees, props, traffic lights (three lamps one above the other on both walls, `LightLamps`), vehicles built from parts that face the right way whatever the direction (`VCar`: saloon, hatchback, van, taxi, police car with a flashing bar, bus, pickup; brake lights, headlights at night), people (`Person`); `WorldArt.cs` the scene). The ground is one bitmap, the buildings, trees and props are sprites made again each quarter of an hour, a few per frame (`spriteBudget`), everything that moves is drawn each frame in depth order (`Item.Key` is about `i + j`). Night: lit windows and signs glow (`Sprite.Glows`), lamps throw a cone and a pool of light, cars have headlights, the police lamp is blue. Weather: tint and `FloorAnim.WeatherParticles`.
- **Speech bubbles** (`WorldArt.BubbleOver`): a white bubble with a black border and a tail over every thing one can use, straight above it, with its name (`Loc.T`): the office ("Office": click to go in) and the dumpster ("Dumpster": click and the lid opens; the tooltip says how many bags are in it). Only things that react to a click get one. `WorldArt.HotAt` gives the thing under the mouse (`OfficeRect`, `BinRect`, set when the city is drawn), `AnimFrame.Hover` highlights its bubble.

Our own corner is in `src/World/World.cs` (pure, tested in `tests/UpperTests.cs`, "street:"): `GarbageTruck` (twice a day, 07:40 and 15:20; a rear loader: it drives in along the road and stops, two men get out and wheel the dumpster to the back of the truck, the lifting arms take it, raise it and tip it over the hopper so that the bags fall in, put it down and the men wheel it back; one function of the seconds since it arrived, 56 s, `EmptyAt` is the moment the dumpster is empty), `DumpsterTrip` (the cleaner: out of the front door, down the path, round to the dumpster, lid up, bag in, back; 15.5 s, `TossAt`), `WorldLife` (bags in the dumpster, at most 12; emptied once per pickup). In `Crowd.World.cs` the cleaner's bag fills (`CleanerBag`: rubbish she picks up, the waste of cooking and washing up, the used cat litter, `BagFull` = 4); when it is full she walks to the front door and goes out (`Npc.Outside`, hidden in the office while `TripAge >= 0`), and the city shows her. It needs a floor above, like the cleaner. The cars in the city are not the ones in the office windows (those are a separate strip in `Motion.cs`).

## What each chat is doing (hooks)

Off by default (`AppSettings.TrackActivity`, menu: "Show what the agents are doing"; `hooks install` in the CLI). Turning it on puts one command into the settings of the agents (`src/Core/Core.HookConfig.cs`): Claude Code `settings.json` (exec form: `command` = `claude-together.exe`, `args` = `["hook","claude"]`, `async`), Codex `hooks.json` in each ChatGPT home (`command`/`commandWindows`; Codex asks the user to trust the hook once with `/hooks`). Only our own entries are ever added, changed or removed (`IsOurs`), the user's other hooks and settings are kept, a changed file is copied aside first, a file that is not valid JSON is left alone, and no settings file is created while a shared `settings.json` exists (linking it later could replace the shared one). The app puts the hooks right again at start when they are on (the program may have moved).

At each step of a chat the agent starts `claude-together hook <claude|chatgpt>` and writes the event to its standard input. `Core.RecordHook` (`Core.Hooks.cs`) turns it into one small file per chat in `%APPDATA%\claude-together\activity\<account>\<session>.json` (state `idle`/`thinking`/`tool`/`waiting`/`compacting`, the tool and what it does, the title from the first prompt, sub-agents, times). `Core.Apply` is the pure state machine (tested); `Core.Chats` reads the files (a busy chat without news for 20 minutes counts as idle, files untouched for 6 hours are forgotten). The hook prints nothing (what a hook prints can become part of the chat), never fails and never blocks. Local files only, no network. `Core.PresenceOf` still reads Claude Code's own `sessions\<pid>.json`; the chats from the hooks are added to it (`Core.Presences`), and they are the only source for a ChatGPT account.

On the floor: clicking a worker opens the `AgentCard` (`src/Ui/AgentCard.cs`, pixel art: the chats, what each does, how long, helpers, an Open button); a worker whose chat waits for the user shows a blinking "!" (`FloorNpc.Bubble`); the tooltip of a worker says what its first chat does.

## Integrating into your own project

Pick the lightest option:

1. **Document it for the user.** Tell them to install the MSI from the Releases page and give them the commands above. This is the right choice for most projects.
2. **Reuse the approach.** Per account, set `CLAUDE_CONFIG_DIR` for Claude Code and pass `--user-data-dir` to Claude Desktop. Use a login station for secondary Desktop sign-ins. See `src/Core/Core.Desktop.cs`.
3. **Embed the core.** `src/Core/*.cs` and `src/Localization.cs` have no UI code and no dependencies, and compile with C# 5 (Windows' built-in `csc` or Mono `mcs`). Call `Core.Load()`, `Core.AddAccount(...)`, `Core.StartDesktop(...)` and so on. Keep the MIT notice and the intent: the user's own accounts, on the user's own computer.

To split the user's own work across their accounts, use `delegate`. Never use any of this to share, resell or give others access to an account.

## Repository map

```
src/Program.cs        entry: GUI, or CLI when built with -define:CLI
src/Cli.cs            command parsing and output
src/Installer.cs      'install' / 'uninstall' for the portable zip: PATH, Start Menu shortcut
src/World/            the office floor as plain data (rooms, walls, doors, desks, furniture) and OfficeState, what the player changes on the ground floor (the desks of the main office, the things in every room, a floor and a wallpaper per room) with the rules in Decorating; Motion.cs holds time of day, the street, traffic and door motion as pure functions of the time; no drawing code, tested with Mono
src/Ui/Pixel.cs       pixel-art drawing helpers and a 3 x 5 font
src/Ui/FloorArt.cs    all the floor art, drawn in code
src/Ui/FloorView.cs   the floor control: whole-number scaling, hover, clicks, decorating mode (drag, place, remove)
src/Ui/FloorPanel.cs  the decorating panel (tabs: furniture, games, wall, style), drawn into the picture in pixel art; it can be dragged and folded (clicks arrive in picture pixels from FloorView)
src/Ui/PixelUi.cs     the one design of the pixel interface: buttons, panels, cells, text wrapping; MenuEntry (one definition of a menu, shown as a pixel menu on the floor and a normal menu in the classic view)
src/World/Npcs.cs     the little workers: Presence, Spots (places to stay, found from the floor), Crowd (arrive, walk with Layout.Path, stay, leave; seeded random, tested)
src/Core/Core.Update.cs  the update check and installing an update (the program's only network access); UI in src/Ui/UpdateUi.cs
src/Ui/FloorHud.cs    the pixel header above the office (logo, status, buttons)
src/World/ViewMap.cs   turning the office: where a place of the floor plan lands in the picture after 1 to 3 quarter turns (and back), how directions turn; pure, tested with Mono
src/Ui/FloorArt.Rot.cs  the turned views: ViewGeo (picture size per view), the flat floor turned as a bitmap, thin walls mapped, and every standing thing built from blocks (`Rig`: a top, the side facing the viewer, flat patches on top) in the colours and sizes of its front picture; the pool table reuses the front picture (turned bitmap), desks, chairs, cabins, back walls, depth items sorted back to front
src/World/Pool.cs     the pool game: physics and the player's shot choice
src/Ui/FloorNpc.cs    draws a worker (4 directions, walking step, typing, sitting, washing, pool, arcade); the look comes from the account name
src/Core/Core.Activity.cs  what an account is doing: Claude Code's sessions\<pid>.json (busy or idle, pid alive) and whether Claude Desktop runs; local reads only
src/Core/Providers.cs  the agents (claude, chatgpt): command, home variable, base folder, shared items, sign-in check
src/Core/Core.Homes.cs  HomeDir, agent homes, the Codex credentials setting, terminal and sign-in for ChatGPT accounts
src/Core/Core.Hooks.cs  what a chat is doing: reading hook calls, the state machine, the per-chat files, words for the status
src/Core/Core.HookConfig.cs  putting the hook into (and taking it out of) the settings of the agents
src/Ui/AgentCard.cs   the card of a worker: its chats and what they do
src/World/Crowd.Floors.cs  two floors: the elevator, tea, prayer, meetings and their helpers, the places upstairs
src/World/Crowd.Cleaning.cs  the cleaner, the robot, rubbish, wet floors and slipping, water jugs
src/World/Crowd.Orders.cs  the wall phone, the courier and the meal, the line for the toilets
src/World/Crowd.Canteen.cs  lunch: cooking, the serving line, trays, eating, the dishes
src/World/City.cs  the isometric city: roads, lots, buildings, trees, signs (pure)
src/World/CityFlow.cs  the traffic: lights, cars that stop and queue, people who cross (simulation, pure)
src/World/World.cs  our corner of the city: the garbage truck, the cleaner's trip to the dumpster, the dumpster (pure)
src/World/Crowd.World.cs  the cleaner's bag and her trips to the dumpster
src/Ui/Pal.cs  the one palette (22 ramps of 4 tones) with the time of day
src/Ui/WorldIso.cs  the isometric drawing kit
src/Ui/WorldBuildings.cs  the buildings of the city
src/Ui/WorldThings.cs  trees, props, traffic lights, vehicles, people
src/Ui/WorldArt.cs  the city drawn in code: ground, scene, dumpster, truck, speech bubbles, dragging
src/World/Crowd.Cat.cs  the office cat: needs, sleep, the bowls and the litter box, the cleaner's care, the robot
src/Ui/FloorNpc.Cat.cs  how the cat looks in each pose
src/Core/Core.Online.cs  the optional weather and prayer times (the program's only other network access)
src/Ui/OnlineUi.cs    the timers of the online features
src/Ui/FloorNpc.Staff.cs  how rubbish, wet floors, signs, the robot, a worker who slipped and the cleaner look
src/Ui/FloorArt.Upper.cs  the art of the floor above and of the elevator: floors, wall faces, meeting tables and screens, prayer rugs and niche, tea counter, shelves, jugs, door signs
src/Ui/FloorAnim.cs   the moving parts (street in the windows, clocks, doors, arcade, taps, kitchen) drawn over the fixed picture
src/Core/Core.Office.cs  LoadOffice / SaveOffice: office.json in %APPDATA%\claude-together
installer/            MSI source (WiX v5, per-user, no admin) and license.rtf
.github/workflows/    build.yml: Mono tests, Windows build, MSI install/uninstall test, tag and release on a new version
src/Localization.cs   Loc.T(en, args) with a Turkish table
src/Core/             paths, config, files, profiles, desktop process handling,
                      Core.Agents.cs (scan, whoami, delegate, skill), AgentKit.cs (skill text)
src/Ui/               WinForms pages, custom-drawn controls, dialogs
tests/                core tests (Mono): sh tests/run.sh (AgentTests.cs: agents, hooks, chats)
assets/app.ico        icon
build.cmd / build.sh  Windows csc / Mono mcs builds
```

## Build and test

```bat
build.cmd           :: Windows, uses the built-in C# compiler
```

```sh
sh build.sh         # Mono: writes bin/ClaudeTogether.exe and bin/claude-together.exe
sh tests/run.sh     # core tests, expects ALL PASS
```

**Platform support:** only Windows 10/11 has been tested. macOS and Linux are untested and help is wanted (see README). Do not tell users it works there.

**Installer and releases:** `installer/ClaudeTogether.wxs` builds a per-user MSI (WiX v5, no admin rights, installs to `%LOCALAPPDATA%\Programs\ClaudeTogether`). `.github/workflows/build.yml` builds, tests, installs and uninstalls it on a Windows runner, and publishes a release when a `v<version>` tag is pushed. The portable zip has `claude-together install` / `uninstall` (`src/Installer.cs`) for the same per-user folder, PATH entry and shortcut; both refuse to run when the MSI is installed, so the two never fight over the same files. Release steps: raise `Version` in `src/Cli.cs` (the only place; `AssemblyInfo.cs` and the MSI take it from there), commit, push to `main`. The workflow creates the tag `v<version>` and the release itself when that version has no tag yet. Do not tag by hand, and do not raise the version unless the user asked for a release: a pushed new version is published at once.

`CLAUDE_TOGETHER_HOME` (tests only) moves the user profile, AppData\Roaming and AppData\Local into one folder, so a test can run on Windows without touching the real accounts. Use it for anything that writes settings or homes; never run the core tests against the real profile.

The Linux test run cannot cover WMI, `mklink`, robocopy, DWM, or launching Claude Desktop. Check those on real Windows.

## Conventions

- English identifiers and comments. Keep comments short and plain.
- C# 5 only: no string interpolation, no `?.`, no expression-bodied members. Declare `using WinTimer = System.Windows.Forms.Timer;` per file that uses it.
- Every user-facing string goes through `Loc.T("English", args)` and needs a Turkish entry in `Localization.cs`. The brand "My Little Agent Universe" is not translated.
- Keep the copyright header ("Rıdvan Gonca") at the top of every source file.
- No network code except the automatic update check (`Updates` in `src/Core/Core.Update.cs`) and the two optional online features (`Online` in `src/Core/Core.Online.cs`). No telemetry.
- The MSI stays per-user: no elevation, no `ALLUSERS`, no HKLM, no machine-wide folders. The workflow checks this.
- Never delete user data. Move it aside with a suffix instead.
- Add a core test for any change to config, linking, backup, or station recovery.
- Decorating (the whole ground floor, 2026-11-25, the user asked): `OfficeState.Items` holds every movable thing of the office, the kitchen, the hall and the game room, in floor tiles (0..29, 0..16). What is built in stays in `FloorPlan.Build`: windows, wall cabinets, the kitchen counters (one fixed run of 7), stove, sink, fridge, the cabins, the marble block with the mirrors, the elevator, the phone, the cat's things and the litter box. Everything else (kitchen tables with their two chairs as one "set", the microwave, toaster, coffee machine and water cooler on the counters, the hall bin, the whole game room, the office) is a `DecorItem` with a `DecorKind` in `Decorating.Catalog` (tab `Group`: furniture, games, wall; `Max` for things that exist once because their animation or game is keyed by kind (pool table, each arcade game, vending machine, cue rack, microwave, toaster, coffee machine); `Only` for a room; `Set`; `Top`/`CounterOnly` for things that stand on a counter). Workers find their places from the props (`Spots.Errands`), so a moved thing moves its place. Every change goes through `Decorating.Check`: each thing lies in one decorated room (not a cabin), not on a back wall row or a last row, not across a wall; wall things hang on the back wall of one room; nothing overlaps; nothing in `KeepClear` (2 x 2 at the entrance, 2 wide and 4 tall at the office doors and 2 x the door's length on the other side of them, the cabin doors and the row in front of them, the elevator, the phone, the cat); desks keep a gap; and from the entrance everybody can still reach every chair, every door and every place of `Spots.Errands`. Each of the four rooms has its own floor and wallpaper (`RoomFloor`, `RoomWall`, `OfficeStyles`, `FloorFor(kind)`); `Floor`/`Wallpaper` are the office's. office.json has `version` 2 (an older file gets the start furniture of the other rooms added when it is read), is read with `OfficeState.FromJson`, which repairs damaged files (it drops only what stands in a wrong place, or what blocks a way) and never throws. The panel (`FloorPanel`) is moved by its title, folded by its button or the Tab key, and is a strip while something is placed or dragged; a click on empty floor in the style tab chooses that room. Lights follow the things (lamps over the tables, the pool table, the neon sign, the machines). The upper floor is not decorated yet. Keep the tests in `tests/FloorTests.cs` ("building:", "kitchen:") and `tests/CoreTests.cs` green.
- Animation: everything that moves is a pure function of the time (src/World/Motion.cs, tested; the street is one strip shared by all windows so traffic stays in sync from window to window). FloorAnim only draws it over the fixed picture, FloorView runs a 15 fps timer that stops while the view is hidden or the window is minimized. A new thing people can start needs an entry in `FloorAnim.KeyAt` and `Duration`.
- Turning: the R key turns the placed, dragged or selected item (`DecorItem.Rot` 0 or 1, saved as `rot`): a rug lies the other way (footprint swaps, `DecorKind.Wid/Hei`), anything else is mirrored (`FloorArt.DrawTurned`). Always check with `Decorating.CanPlaceItem`/`CanAdd(..., rot)`.
- **Only two views** (2026-11-24, the user asked): 0 (usual) and 2 (half a turn); the standing views (1 and 3) are gone from the interface (`FloorView.SetRotation` keeps `turns & 2`, so a saved 1 or 3 becomes 0 or 2; `Turn` toggles 0 and 2). The code for the standing geometry (`ViewMap`, `ViewGeo` portrait, the `Rig` blocks of every thing in four directions) stays, as the user asked: new furniture should still get a `Rig` in all four directions, but nothing has to be drawn for views 1 and 3 until they come back. Turning the office (`ViewMap`, `ViewGeo`, `FloorArt.Rot.cs`): only the picture turns, the floor plan, the workers and the pool game keep their own coordinates. `FloorView.Rotation` is 0 to 3 quarter turns clockwise (turn button next to the menu, R and Shift+R when not decorating, saved in `AppSettings.View`); views 1 and 3 are portrait (17 x 30 tiles) with the header as a column (`FloorHud.Buttons(m, editing, geo)`), view 2 keeps the shape. In a turned view the fixed picture is the flat floor (last row at its full height, `noStrip`) rotated as a bitmap plus mapped thin walls; everything that stands is redrawn each frame as `DepthItem`s sorted by the picture row of its footprint's lower edge: back walls (a block as high as the wall pictures, so what leans on a wall is behind it; windows show from outside in view 2), props and desks as `Rig` blocks (each kind has its own parts in `DrawStanding`; a kind without parts gets a plain block in the colours of its front art), the pool table as the front picture turned, workers with `FloorNpc.DrawView`. Standing things keep the front pictures' convention: they stand on the lower edge of their footprint and their top is a shallow strip (`Rig.Squeezed`), tables and desks show their tops in full (`Rig.Full`). When you change a front picture, look at the same thing in all four views (size, colours, details, how it sits next to the people) and fix its parts. Wall-hung things and the animations (street, doors, taps) are not drawn in turned views. Decorating (`BeginEdit`) always switches to view 0 and back. Positions of workers are mapped with `ViewGeo.Point`, never with the `FloorArt.X/Y` helpers.
- Pool: `PoolGame` (src/World/Pool.cs) is a real little physics model (balls collide, rebound, roll to a stop, fall into six pockets) with a player that picks a ball and a pocket and aims the white ball at the ghost-ball position behind it, with some noise. `Crowd` walks the shooter to a place on the walkway round the table behind the white ball (`StanceFor`), takes turns, and workers fetch a cue from the wall rack (`rack` spot) first and put it back. The table art (5 x 2 tiles, in the middle of the rug) has no balls: `FloorAnim.Table` repaints the felt and draws them from the game. Keep `tests/FloorTests.cs` pool tests green (no ball leaves the felt, strokes end, balls get potted).
- Kitchen chairs move (`Spot.Chair`, `Pull` 0 pushed in .. 1 pulled out, 80 percent are pushed back when somebody gets up): they are not in the fixed picture, `FloorAnim.KitchenChair` draws them.
- Pixel interface: every button, panel and menu of the floor view is made by `PixelUi` (buttons are `PixelUi.ButtonH` high and their text, play triangle and menu bars start on `PixelUi.ContentY`, so they line up); the interface is drawn after the light layer. `FloorPanel` (decorating) and the settings menu (`FloorView.ShowMenu`, entries from `HomePage.SettingsEntries`) are part of the picture, not WinForms controls. Turkish texts use `PixelUi.Text` (a dotted i keeps its dot). The window opens at the picture's size (`MainForm.StartSize`) so no wall is left over.
- Header: the floor view draws its own pixel header (`FloorHud`: logo, name, status, buttons) in the first 28 pixels of the picture and fills the rest of the window with wall boards (`FloorView.PaintWalls`); in floor mode the classic top and bottom bars are hidden. `HomePage.UpdateHud` feeds it; buttons raise `FloorView.HudAction`. `PixelFont` has the Turkish letters.
- Day at the office (`Crowd`): the first `Update` seats the open accounts at their desks (nobody is "let in" at the start; `FloorView` waits for the first look at the accounts); only an account that opens later sends its worker through the front door, and it walks out `Crowd.LeaveDelay` seconds after the account closed. A free worker mostly stays at the desk (90 to 240 s per stay) and sometimes takes a break built by `BuildPlan` from step ids (`Spot.Id`): a meal (`ksink`, `fridge`, one or two of `stove`/`oven`/`micro`/`toaster`, maybe `cooler`, `table`), something small, water, toilet (`cabin` then `hbasin`), vending, a game, the sofa; the desk is always the last step. After long work a worker dozes at the desk (`Npc.Dozing`, the screen stops). A cabin may go out of service after use (`Crowd.BreakChance`, 5 percent); the repairman (`Npc.Repairman`, no account) comes through the front door 3 to 5 minutes later and the cabin works again once he is out. Tests in `tests/FloorTests.cs` ("day:", "cabin:", "desk:") check the order of the steps, the shares of time and that nobody jumps.
- Workers: they live in `Crowd` (src/World/Npcs.cs), driven by `FloorView.Tick`. A new thing a worker can use needs a `Spot` in `Spots.Errands` (walkable tile in front, feet position, the `ActiveProps` key from `FloorAnim.KeyAt`) and a test that it is reachable. Presence comes from `Core.PresenceOf` and is best effort: the sessions file format is not documented, so anything unexpected must fall back to "open means idle". No network code, only local reads.
- The pixel floor: art is drawn in code and scaled by whole numbers; add no image files and no third-party art. Rooms, walls, doors and furniture go into `src/World/FloorPlan.cs` first, and `tests/FloorTests.cs` must keep passing (no overlaps, every spot reachable). The screenshots `docs/images/floor-en.png`, `floor-tr.png` (the floor with its header, drawn from `FloorView.Picture()` at 4x on the wall boards) and `decorate-en.png`, `decorate-tr.png` (the decorating window, cropped) are made with sample names such as work, personal, client-a, never with real account names, in daylight (frozen clock) and in both languages (`Loc.Lang`).
