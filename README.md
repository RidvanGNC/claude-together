<div align="center">

# My Little Agent Universe

**Run several Claude and ChatGPT accounts side by side on one Windows PC. Own window, own sign-in, shared settings.**

🌐 **English** · [Türkçe](readme-locals/README.tr.md)

[![License: MIT](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
![Platform](https://img.shields.io/badge/platform-Windows%2010%20%7C%2011-informational)
![Runtime](https://img.shields.io/badge/runtime-.NET%20Framework%204.x%20(built%20in)-lightgrey)
![Dependencies](https://img.shields.io/badge/dependencies-none-success)

<img src="docs/images/home-en.png" alt="My Little Agent Universe home screen" width="760">

</div>

> **Intended use**
> My Little Agent Universe is for **your own Claude and ChatGPT accounts on your own computer**. Run several of them side by side, share common settings, and split or hand off your own work between them, by hand or with an AI agent you direct.
> It is **not** for selling, renting or sharing accounts, or for giving other people access to your accounts. It has no network code except the automatic update check and two optional features you can switch on (see [Privacy](#privacy)), sends no data about you anywhere and has no remote access.

## Why

Claude Desktop keeps one sign-in per Windows user. If you use a work and a personal account, you sign out and in all day, and an interrupted sign-out can leave your data in a confusing state.

My Little Agent Universe gives each account its own Claude Desktop window and its own sign-in, while the parts you want in common (settings, `CLAUDE.md`, skills, plugins, conversation history) are shared.

## Features

- **A pixel office as the home screen.** Every account has its own desk on a small office floor with a kitchen, toilets and a game room. Click a desk to open its account, right-click for its menu, click an empty desk (small **+**) to add an account at it. The header (logo, status, **Run all**, the menu, **Classic view**, **Decorate**), the settings menu and the decorating panel are drawn in the same pixel art as the office, and the walls grow to fill the window; the window opens exactly as big as the picture. The classic cards are one click away, and they take over when the window is too small.
- **A living office.** The windows show the street at the real time of day (dawn, evening and night too) with cars and passers-by, the clocks show the real time, doors open when somebody comes close, and a click starts the taps, the coffee machine, hob, oven, microwave, toaster, fridge, arcade games or vending machine.
- **A little worker for every open account.** It is at its desk and types while the account is busy, dozes off after a long time of work, and now and then takes a break in a sensible order: a meal (wash the hands, fridge, hob, oven, microwave or toaster, then eat at a table), a drink, the toilet (and wash the hands afterwards), a game of pool (they really aim for the pockets and walk round the table) or arcade, a rest on the sofa. A worker walks in through the front door only when its account opens and out when it closes. The toilet lights switch on when somebody is in, and now and then a cabin goes out of service until a repairman has been. The floor reads only local information: whether Claude Desktop runs and, where Claude Code keeps it, the status of its live sessions; nothing is sent anywhere.
- **Decorate the whole ground floor.** **Decorate** opens a panel to move the desks, add, move or remove furniture in every room (the office, the kitchen, the hall and the game room: tables, sofa, pool table, arcade machines, the things on the kitchen counters, pictures and neon signs) and to choose the floor and the wallpaper of each room. What is built in stays: the toilet cabins, the marble block with the basins, the kitchen cabinets, the stove, the sink and the fridge. Press **R** to turn a thing (a rug lies the other way, other things face the other way). The panel can be dragged by its title, folded to a strip (the button in its corner or the **Tab** key), and folds by itself while you place or move something. Nothing can block the doors, the cabin doors, the basins or any place that people use, so everyone can still walk everywhere; your choices are saved on your computer.
- **Turn the office.** The turn button next to the menu (or the **R** key) turns the whole building half a turn: the other way round, with every piece of furniture, desk and worker drawn again from the new side (backs and sides, not just the front). The view is remembered; decorating always uses the usual view.
- **A small window shows only the office.** When the window cannot hold the whole building at a readable size, the rooms on the side are hidden (the workers in them go on) and only the office stays, with a shorter header; only a smaller window than that switches to the classic cards.
- **Claude and ChatGPT accounts.** **+** asks which agent the account is for. A Claude account gets its own Claude Desktop window; a ChatGPT account runs in [Codex](https://developers.openai.com/codex) in a terminal, with its own `CODEX_HOME` and its own sign-in (`claude-together add work-gpt --provider chatgpt`, then `login`). ChatGPT accounts share their sessions, skills and prompts, so a chat started with one account can be resumed with the other. Codex has to be installed first (`npm install -g @openai/codex`); My Little Agent Universe does not install anything.
- **See what every chat is doing.** Click a worker: a card lists the chats of its account and what each one is doing right now (thinking, running a command, editing a file, waiting for you, idle), for how long, and how many helpers (sub-agents) it has. A worker whose chat waits for you shows a blinking **!**. This needs the hooks of the agents: switch on **Show what the agents are doing** in the menu (or run `claude-together hooks install`). That adds one command to the settings of your agents (a copy of each changed file is kept, your own settings and hooks stay, and **off** takes only ours out again); at every step of a chat the agent then writes a small file on your computer. Nothing is sent anywhere. For ChatGPT, open Codex once, type `/hooks` and trust the hook.
- **Two floors.** An elevator next to the front door takes you to the floor above: a lobby, two meeting rooms with a screen and a table, a storage room with shelves and water jugs, a prayer room with prayer rugs and a niche, and a tea house with a tea counter and little tables, joined by a corridor. Click the elevator and the picture fades out and back in on the other floor. The floor above is shown in the usual view (the turn and decorate buttons are not there).
- **The city outside, and you can change it.** The front door leads to an isometric pixel city with traffic, trams, people, a coast with a car park and a beach, mountains round the edge with a tunnel for every street, and day and night (the lights of street lamps, headlights, brake lights and signals come from the assets). **Edit city** in the street stops everything moving and lets you pick, move, turn, copy, paste, replace, delete and place buildings, trees and things with a pixel toolbar, with undo and redo; every change is checked against placement rules and saved with the map. The map of each seed is kept in a file under `%APPDATA%\claude-together\maps`. In Developer mode the asset manager lists every asset of the city and edits its views, size and lights.
- **An airport at the top of the city.** A long runway with its numbers and markings, a parallel taxiway, an apron with four stands and jet bridges, the hall where passengers wait, a great main lobby under a vaulted roof with a canopy over its doors, a control tower, hangars, fuel tanks and a car park, closed off by flat walls with graffiti here and there. In front lie a drop-off lane where cars and taxis let people out, two tram tracks ending at buffer stops, a bus stop, and the roads to the hangar gates with their police barriers; travellers with suitcases come and go. Aircraft land from the west, taxi to a stand, wait, are pushed back and take off again on a schedule, other aircraft cross the sky high above the city with their shadows, and at night the runway and taxiway lights, the wing lights and the glass of the terminal shine.
- **A school, a funfair and a mall.** The school campus is fenced, with a gate for people and one for cars side by side and a guard between them; the school building, a sports hall, a cafeteria, a court and a playground stand inside. The funfair is fenced too, with a gate and ticket booths on each of its four sides, and a roller coaster, a drop tower, a big wheel, a pirate ship, a big top, teacups, a haunted house, a carousel, a swing ride and bumper cars that all move, with visitors strolling between them. The mall is one closed building of four floors with a glass skylight along its roof; its multi-storey car park stands across the street.
- **Step inside.** Buildings with a speech bubble can be entered: the bank, the markets, the library, the mosque, the police station, the school's sports hall, the airport and the shopping mall. The bank is shown at the same angle as the city with its near walls cut low: customers take a number and wait in the seats until the board calls them to one of the four glass windows, others use the cash machines or sit with an adviser, the guard walks round, and now and then the officer opens the round door of the vault. In a market people take a basket, go round the shelves, the cold shelves, the greengrocer with its scales, the bakery and the butcher, wait in line at one of three tills and leave with a paper bag, while a worker carries boxes from the store room; every market has its own colour and goods. In the library readers take books from the shelves and read them at tables with green lamps, at study desks or in armchairs, borrow and return them at the desk, and children sit in their own corner with its small table and cushions. In the mosque people take their shoes off at the racks, pray, read or sit quietly under the dome's ring of lamps; with the optional prayer times switched on, the rows fill from the front before each prayer and everybody moves with the imam, who on Fridays speaks from the minbar first; women pray in the gallery. In the police station people ask at the glass counter and give statements in a room behind a mirrored wall, officers go about their work under the operations screen, and now and then two of them leave with the patrol car you see parked outside. In the sports hall two teams play basketball and volleyball in turn while the scoreboard keeps count, the teacher whistles and pupils cheer from the stands; in the evening two stay to practise. At the airport travellers check in, pass security and passport control in the lobby and wait at the four gates, where the departure boards and the aircraft outside the windows follow the same timetable as the planes you see in the city; click the glass doors to walk from the lobby to the gates and back. The mall has four floors: shops round an atrium with a fountain, more shops over it, a food court with a play corner, and a cinema with arcade games; shoppers ride the escalators and the glass lift, and you change floors with the buttons in the corner or by clicking an escalator or the lift. Drag to look around, use the mouse wheel to zoom, and **Back to the city** (or Esc) to leave.
- **Your workers go out.** A worker whose account is free now and then leaves by the front door, walks over the pavements and crossings to a market, the library, the mall, the sports hall or the bank (at a prayer time, with that option on, perhaps the mosque), spends a few minutes there and walks back. Its name is over its head in the street and inside, so you can follow it and find it. As soon as that account gets busy again, it runs back to its desk.
- **Homes, and a person who is always somewhere.** Every account's worker has a flat. When the account closes, the same person walks home through the city and lives there by the hour (sleeps, goes out to the shops in the evening, comes back); when it opens again, they walk to the office. **Follow** in the header lists where everybody is and keeps the camera on one of them through doors, streets and rooms.
- **Feelings in bubbles.** Workers and the people of the streets and rooms show how they feel and chat in small pictures, never in words. An account's feeling comes only from its state (busy, free, waiting for you), never from what is written in a chat. Switch it off in the settings menu.
- **New places, on maps of their own.** **New places** in the street opens a list of maps beside the city: landmarks (a clock tower, a shuttle station, factories, a military zone), homes (blocks of flats and gated sites with pools and garages), a church and cemetery, a civic district (museum and hospital), a district of trade and food (barber, car gallery, restaurants, a drive-through, fuel stations, great towers), transport (a central railway station with its platforms below and a coach terminal), a sea front (ferry pier and cargo port) and a zoo with fourteen kinds of animals. Many of their buildings can be entered, each with a day of its own. All companies there are made up.
- **A busy building.** Workers on the same work (and the sub-agents of a chat) meet in a meeting room: one presents at the screen, the others sit round the table and now and then spin on their chairs. Workers stand at the tea counter for a glass of tea, ring up on the wall phone for a meal that a courier brings to the front door (then they eat in the kitchen and wash their hands), and queue for the toilets, going red in the face when they wait too long (the door handles are green when a cabin is free and red when it is taken). A cleaner sits in the tea house, picks up rubbish, mops (sometimes with a wet-floor sign; a worker who walks on a wet floor may slip) and changes the water jugs, which run empty after five uses; a robot wanders about and spins round on a wet floor. Press a bin often enough and it spills. At noon the canteen opens: the cleaner has cooked, the workers queue with trays, eat at the long tables and bring the trays back to be washed. The office cat sleeps in its bed in the corner, eats, drinks and uses the litter box in the hall (the cleaner keeps the bowls full and the box clean); when the robot comes by it may ride on it or run after it. Click the front door and you are in the city: an isometric town of houses, flats, offices, shops, a bank, a mosque, a police station, a doner place, a coffee house, parks and trees, with cars that stop at the lights and queue, people who wait at the kerb and cross at the zebra crossings, street lamps and lit signs at night, all of it going on while you look; drag the map with the mouse to see the rest. Speech bubbles show what you can click: your office (to go back in) and the dumpster, which the cleaner fills with bags and the garbage truck lifts and tips into its back twice a day.
- **Weather and prayer times (optional, off by default).** Switch them on in the menu, under **Online (optional)**: the windows then show the real weather at your place (clouds, rain, snow, fog, storms), and at each prayer time the workers go to the prayer room and pray. See [Privacy](#privacy) for exactly what is sent.
- **One click per account**, or **Run all**, from a small dark GUI. Add accounts with **+**.
- **Guided first-time setup**: Back up → Distribute → Run → Ready. Nothing is deleted.
- **Shared by default**: settings, `CLAUDE.md`, skills, plugins, commands, agents, hooks, history. Sign-in stays per account.
- **Command line too**: `claude-together list`, `open`, `login`, `run`, and more, for people who prefer a terminal.
- **Agent mode**: an AI agent can discover your other accounts (`scan`, `whoami`) and hand a task to one of them (`delegate`). Local only. See [Working across your accounts](#working-across-your-accounts).
- **Safe**: every sign-in is wrapped in a recoverable step; an interrupted one is rolled back on the next start.
- **Simple install**: one MSI, installed for your Windows user only. No admin rights, no dependencies. Turkish and English UI.
- **Updates from inside the app**: when the window opens it looks, once, whether a newer release is published on this project's GitHub page; if there is one it shows what is new and asks. **Update now** downloads the MSI (or the portable zip, when you run the portable files), checks it against `SHA256SUMS.txt` of the same release, closes the app, installs and starts the new version. **Skip this version** and the switch in the settings menu (**Look for updates when the app starts**) are there too, and **Check for updates** in the menu asks on demand.

<details open>
<summary>Screenshot of the office floor</summary>
<br>
<img src="docs/images/floor-en.png" alt="The pixel office: header with buttons, the main office with five desks, kitchen, toilets and game room with workers" width="900">
</details>

<details>
<summary>Screenshot of the decorating panel</summary>
<br>
<img src="docs/images/decorate-en.png" alt="The decorating panel next to the main office" width="700">
</details>

<details>
<summary>Screenshot of the setup wizard</summary>
<br>
<img src="docs/images/wizard-en.png" alt="Setup wizard" width="760">
</details>

## Get it

1. Download **`ClaudeTogether-<version>.msi`** from the [Releases](../../releases) page.
2. Double-click it. If Windows SmartScreen warns about an unknown publisher, choose **More info → Run anyway**.
3. Open **My Little Agent Universe** from the Start Menu. In a new terminal, `claude-together` works too.

The installer needs no administrator rights. It installs for the Windows user who runs it, into `%LOCALAPPDATA%\Programs\ClaudeTogether`, adds that folder to your user `PATH` and adds a Start Menu shortcut. Update by running a newer MSI. Uninstall in **Settings → Apps**; your accounts and Claude data are never touched. For a silent install: `msiexec /i ClaudeTogether-<version>.msi /qn`.

Prefer no installer? Each release also has a `-portable.zip` with the two `.exe` files. They run from any folder. Optionally run `claude-together install` once: it copies both files to `%LOCALAPPDATA%\Programs\ClaudeTogether`, adds that folder to your user `PATH` and adds a Start Menu shortcut, also without admin rights. `claude-together uninstall` removes the `PATH` entry and the shortcut. Both commands step aside when the MSI is installed. A [SHA256SUMS.txt](../../releases) file lists checksums.

## Quick start (GUI)

1. Open **My Little Agent Universe**. On first launch the wizard appears.
2. **Accounts**: name the account that is signed in to Claude right now (it keeps the normal Claude window) and the second account.
3. **Back up**: your current data is copied to backup folders. Claude Desktop is closed for this.
4. **Distribute**: shared parts are gathered in one folder and linked into every account.
5. **Run**: Claude opens for the second account. Sign in there, then quit Claude from the tray icon. The session is saved for that account.
6. **Ready**: open the accounts one by one or all at once. Add more accounts any time with the **+** tile.

## Quick start (command line)

```bat
claude-together setup work personal     :: back up and share common data; "work" is signed in right now
claude-together login personal          :: sign in to the second account
claude-together open --all              :: start Claude Desktop for every account
claude-together list                    :: who is signed in, who is running
claude-together run work -- claude      :: Claude Code in this terminal with the "work" account
```

### Commands

| Command | What it does |
| --- | --- |
| `ui` | Open the graphical app |
| `setup <primary> [<other>...]` | First-time setup: back up, then share common data. `<primary>` is the account signed in to Claude Desktop right now |
| `list` | Show accounts: mode, sign-in state, running state (`--json` for scripts you run yourself) |
| `add <name>` | Add an account, then run `login <name>` |
| `remove <name>` | Remove an account from the list (its data is kept) |
| `login <name>` | Sign in to an account in Claude Desktop |
| `open [<name>...] [--all]` | Start Claude Desktop for accounts, or bring it to front if already running |
| `close [<name>...] [--all]` | Stop Claude Desktop for accounts |
| `run <name> [-- <command>]` | Run a command with the account's Claude Code config folder (default command: `claude`) |
| `env <name>` | Print the account's environment (`--shell cmd\|powershell\|json`) |
| `scan` | Find the accounts on this computer, including folders that are not registered |
| `whoami` | Show which account this session runs as, and whether it may delegate |
| `delegate <name> [options]` | Run one headless Claude Code session as another account and wait for the result |
| `skill install\|remove` | Add or remove the agent skill in the shared skills folder |
| `backup` | Copy current Claude data to backup folders |
| `recover` | Restore data parked by an interrupted login |
| `install` / `uninstall` | Per-user install without the MSI: `PATH` entry and Start Menu shortcut |
| `version`, `help` | |

| Option | Meaning |
| --- | --- |
| `-y`, `--yes` | Skip confirmations (Claude Desktop is closed when a command needs that) |
| `--all` | Apply to every account (`open`, `close`) |
| `--json` | JSON output for `list`, `scan`, `whoami` and `delegate` |
| `--shell cmd\|powershell\|json` | Output format of `env` (default `cmd`) |
| `--lang en\|tr` | Message language. Default: Windows display language, or the `CLAUDE_TOGETHER_LANG` variable |

Exit codes: `0` ok · `1` error · `2` usage error · `3` action needed (for example an account has to sign in).

## Working across your accounts

Claude Code's built-in subagents always run in the account of the current session. To give a task to *another* of your accounts, `claude-together` starts a separate headless Claude Code session (`claude -p`) with that account's config folder. Everything stays on your computer.

**1. Let the agent find your accounts**

```bat
claude-together scan --json       :: accounts on this PC: registered, signed in to Claude Code, signed in to Desktop
claude-together whoami --json     :: which account this session runs as, and whether it may delegate
claude-together skill install     :: put an agent skill in the shared skills folder, so every account's agent knows the above
```

`scan` also lists folders that look like accounts but are not registered. Those are hints only. Add one with `claude-together add <name>`.

**2. Hand a task to another account**

```bat
claude-together delegate personal --prompt-file brief.md --cwd C:\src\app --json
claude-together delegate personal --prompt "Review the diff in this folder" --max-turns 5
claude-together delegate personal --prompt-file brief.md --allow-edits -- --model sonnet
```

| Option | Meaning |
| --- | --- |
| `--prompt <text>` or `--prompt-file <file>` | The task. `--prompt-file -` reads standard input |
| `--cwd <folder>` | Working folder of the other session (default: current folder) |
| `--max-turns <n>` | Limit the number of agent turns |
| `--timeout <seconds>` | Stop the session after this time (default 1800) |
| `--allow-edits` | Let the other session edit files. Without it the session is read-only |
| `-- <options>` | Extra Claude Code options, for example `-- --model sonnet --output-format json` |

With `--json` the result is one object: `account`, `exitCode`, `timedOut`, `seconds`, `output`, `error`. Without it the session's output is shown as it arrives. `delegate` exits `0` on success, `1` if the session failed or timed out, `3` if the target account has no Claude Code sign-in (run `claude-together run <name>`, then `/login`).

Good to know:

- The other session sees none of your conversation, so the task needs to be complete: goal, folder, files, expected result.
- If it edits files, give it its own git worktree or folder. Two sessions in one folder overwrite each other.
- One level only: a delegated session cannot delegate again.
- The target runs with its own sign-in. `ANTHROPIC_API_KEY`, `ANTHROPIC_AUTH_TOKEN` and `CLAUDE_CODE_OAUTH_TOKEN` are removed from its environment, so a variable set for the first account cannot take over.
- Only your own accounts, and within the terms that apply to them (see [Limitations](#limitations)).

## How it works

```
%USERPROFILE%\AGENT_BASE\CLAUDE_BASE\<account>\    Claude Code home of a new account (links into the shared folder)
%USERPROFILE%\AGENT_BASE\CHATGPT_BASE\<account>\   Codex home of a ChatGPT account (CODEX_HOME)
%USERPROFILE%\AGENT_BASE\CHATGPT_BASE\shared\      what the ChatGPT accounts share: sessions, skills, prompts, AGENTS.md
%USERPROFILE%\.claude-shared\            shared: projects, skills, plugins, settings.json, CLAUDE.md, ...
%USERPROFILE%\.claude-<account>\         Claude Code home of an account made by an earlier version (kept where it is)
%APPDATA%\Claude\                        Claude Desktop data of the primary account (the normal window)
%APPDATA%\Claude-<account>\              Claude Desktop data of every other account
%APPDATA%\claude-together\               this app: profiles.json, app.log, activity\ (what the chats do)
```

- **Separate windows.** Claude Desktop is an Electron app. A second window with its own sign-in is started with `--user-data-dir`, and every account's Claude Code uses its own `CLAUDE_CONFIG_DIR`.
- **Sharing.** Folders are shared with directory junctions, files with symbolic links (hard links or copies as fallback). No admin rights are needed; Windows Developer Mode makes file links more reliable.
- **The default folder is shared too.** A Claude that you start without My Little Agent Universe has no account folder and uses `%USERPROFILE%\.claude`. That folder's shared parts are linked to the same shared folder, so its chats are written to the shared place and every account finds them. What was in it is merged first: only files the shared folder lacks are copied, nothing is overwritten, and the old folder stays beside it as `.pre-share-…`. This runs at setup and when you open an account, never while Claude Desktop is running.
- **Why a "login station"?** After you sign in in the browser, Claude opens through a `claude://` link, and Windows always hands that link to the *normal* Claude window. A second window therefore cannot finish a sign-in itself. To work around this, My Little Agent Universe parks the normal data folder, opens a clean Claude, lets you sign in, copies the result to the account's own folder and puts the parked data back. If the app is interrupted in between, the next start restores everything.
- **Your data is never deleted.** Folders set aside get a suffix: `.backup-…`, `.old-…`, `.parked-…`, `.station-…`, `.pre-share-…`; the full backup is `%USERPROFILE%\claude-backup-<time>`. Delete them yourself once you are happy.

## Limitations

- Windows 10/11 only. Needs the Claude Desktop app. macOS and Linux are untested (see [below](#macos-and-linux-untested-help-wanted)).
- All Claude windows share one name and icon in the taskbar.
- Cowork's virtual machine runs for one window at a time.
- `delegate` works with Claude Code only (not Claude Desktop or Cowork), and the target account needs its own Claude Code sign-in.
- Signing in needs the browser to be signed in to claude.ai with the account you are adding. Signing in to another account in the browser first is the usual cause of "wrong account".
- Signing in or refreshing a session closes all Claude Desktop windows for a moment.
- Unofficial. Not affiliated with or endorsed by Anthropic; "Claude" is a trademark of Anthropic. Using several accounts must follow the terms that apply to your accounts. That is your responsibility.

## macOS and Linux: untested, help wanted

My Little Agent Universe has only been written and tried on Windows 10/11. I have **not** tested it on macOS or any Linux shell, and I am looking for people who can help there.

- The Windows-specific parts (WMI process detection, `mklink` junctions, robocopy, the Appx lookup, the MSI installer) will not work on those systems as they are.
- The core ideas (`CLAUDE_CONFIG_DIR`, `--user-data-dir`, the login station) may carry over, so a port looks possible. Credential storage differs on macOS, which needs checking.
- The build and the core tests run under Mono on Linux, but they only cover file logic with a stubbed shell. The app itself has not been run there.

If you use macOS or Linux and want to help, please try it and open an issue with what you saw, or send a pull request. The same intended use applies to any port: your own accounts on your own computer.

## Privacy

Everything stays on your computer. There is no network code except the automatic update check: one request to the list of releases of this project on GitHub when the window opens (you can switch it off in the settings menu, then no request is made; setting `CLAUDE_TOGETHER_NO_UPDATE_CHECK=1` does the same for scripts), and the download of a release when you choose **Update now**. The request carries the version of the program in its User-Agent, as GitHub asks, and nothing else: no account names, no folders, no identifier. Your choice and a skipped version are kept in `%APPDATA%\claude-together\settings.json`. Apart from that, `delegate` only starts the local `claude` program, which talks to Anthropic the way it always does. It reads and writes the folders listed above and writes a local log, `%APPDATA%\claude-together\app.log`. To start Claude Desktop it looks up the install folder with a local PowerShell query (`Get-AppxPackage`). If you switch on **Weather in the windows** or **Pray at the prayer times** (both off by default), the program asks for your city once (the name is sent to open-meteo.com to find its coordinates; only the coordinates, rounded to about a kilometre, are kept). The weather is then one request to open-meteo.com every half hour, and the prayer times one request to aladhan.com per day (coordinates and the date); nothing else is in them, and no account, folder or chat. `CLAUDE_TOGETHER_NO_ONLINE=1` switches both off for good. If you switch on **Show what the agents are doing**, the agents run `claude-together hook` at each step of a chat, which writes one small file per chat to `%APPDATA%\claude-together\activity` (state, the command or file in use, the first words of your prompt as the chat's name); the program reads those files to draw the cards. They are never sent anywhere.

## Build

You need nothing but Windows. The C# compiler that ships with .NET Framework builds it (C# 5, no packages):

```bat
build.cmd
```

This creates `bin\ClaudeTogether.exe` (windowed) and `bin\claude-together.exe` (console) from the same sources. On Linux or macOS with Mono, `sh build.sh` builds the same files, and `sh tests/run.sh` runs the core tests.

```
src/        Program.cs, Cli.cs, Installer.cs, Localization.cs
src/Core/   paths, config, backup, sharing, process, sign-in and agent-mode logic (no UI)
src/App/    pages of the app (home, wizard, update); src/Shared/Ui: controls and dialogs
src/Office/ the pixel office (model, workers, art, floor control)
src/City/   the isometric city (model, traffic, pictures), the insides of buildings, the maps of new places, people and animals; src/Shared: pixel drawing and palette, controls, feelings
tests/      core tests (Mono)
installer/  MSI source (WiX) and license text
.github/    build, test and release workflow
assets/     app icon
```

Translations live in `src/Localization.cs`: English text is the key, Turkish the value.

### Installer and releases

The MSI is built with [WiX](https://wixtoolset.org) v5 from `installer/ClaudeTogether.wxs`, as a per-user package. On every push, the [workflow](.github/workflows/build.yml) builds both executables, runs the core tests, builds the MSI, installs it, smoke-tests the installed CLI and app, uninstalls it, tests `install` and `uninstall` from the portable files and uploads the files as build artifacts. To build the MSI yourself (needs the .NET SDK; use the `Version` from `src/Cli.cs` for `<version>`):

```bat
dotnet tool install --global wix --version 5.0.2
wix extension add --global WixToolset.UI.wixext/5.0.2
build.cmd
wix build installer\ClaudeTogether.wxs -ext WixToolset.UI.wixext -arch x64 ^
  -d Version=<version> -d BinDir=bin -d IconFile=assets\app.ico -d LicenseFile=installer\license.rtf -d LicenseText=LICENSE ^
  -o dist\ClaudeTogether-<version>.msi
```

To publish a release: raise `Version` in `src/Cli.cs` (the only place the version is written; the executables and the MSI take it from there), commit and push to `main`. When the build is green and no tag `v<version>` exists yet, the workflow creates that tag on the tested commit and the GitHub Release with the MSI, the portable zip and checksums. Pushes that keep the same version publish nothing. Pushing a tag by hand still works; the workflow checks that it matches the version.

## Contributing

Issues and pull requests are welcome. Please read [AGENTS.md](AGENTS.md) first; it lists the conventions for people and AI assistants alike. Keep the copyright header at the top of every source file.

## License

[MIT](LICENSE) © 2026 Rıdvan Gonca. Use it for private or commercial purposes, modify it and share it. Keep the copyright notice (the name "Rıdvan Gonca") in the source files and in the license text.
