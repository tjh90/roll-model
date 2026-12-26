# Quickstart: Desktop UI

How to build the app and confirm that it meets the [specification](./spec.md). Run commands from the
repository root, in PowerShell or Bash.

## Prerequisites

- The .NET SDK version pinned in `global.json`
- Windows 11, or the Ubuntu 26.04 LTS desktop
- For publishing only, the C++ toolchain described in the [CLI
  quickstart](../001-dice-roller-cli/quickstart.md#prerequisites)

## Build, test, and run

```text
dotnet restore
dotnet format --no-restore --verify-no-changes
dotnet build --no-restore -c Release
dotnet test --project tests/RollModel.Tests --no-build -c Release
dotnet run --project src/RollModel.Desktop
```

Expected: no warnings or failures, then a window ready to roll 1d20.

## Publish

Use the lines for your platform.

```text
dotnet publish src/RollModel.Cli --no-restore -c Release -r win-x64 -o publish/cli
dotnet publish src/RollModel.Desktop --no-restore -c Release -r win-x64 -o publish/desktop
dotnet publish src/RollModel.Cli --no-restore -c Release -r linux-x64 -o publish/cli
dotnet publish src/RollModel.Desktop --no-restore -c Release -r linux-x64 -o publish/desktop
```

Expected: `publish/cli` holds the CLI. `publish/desktop` holds `roll-model.exe` or `roll-model`, a few native
libraries, two licence files, a `licences` folder, and optional debug symbols.

## Test the published app

These run in CI after publishing.

| Platform | Command | Checks |
|----------|---------|--------|
| Windows | `dotnet test --project tests/RollModel.Desktop.Tests -c Release` | Opens the app, rolls, and copies |
| Linux | `bash tests/smoke/desktop.sh` | Opens the app on a virtual display, rolls by keyboard, and checks the copied text |

The Linux script needs `xvfb`, `xdotool`, and `xclip`. The Windows tests also need the published CLI, and
replace what is on the clipboard. They fail while the computer is locked, because Windows then refuses access
to the clipboard.

## Check that build telemetry is off

Run this after updating Avalonia. CI does not check it.

```text
dotnet build src/RollModel.Desktop --no-incremental -v detailed
```

Expected: the output says `Overriding target "AvaloniaStats"`, and never `Task "AvaloniaStatsTask"`. Unless
`AVALONIA_TELEMETRY_OPTOUT` is already set to 1, it also says `Task "OptOutOfAvaloniaTelemetry"`.

## Check by hand

Control names are in the [UI contract](./contracts/ui.md).

| Do this | Expect |
|---------|--------|
| Open the app and press Enter | One d20 is rolled |
| Make each example roll in `dice --help` | The same kinds of dice, flags, and totals as the CLI |
| Choose 2 dice, d6, and Advantage, then roll | A message about needing a single d20, and no new result |
| Clear `Number of dice`, then roll | `Number of dice needs a whole number.` |
| Label a roll `<b>Goblin</b>` | The label appears exactly as typed |
| Change the choices, then press `Roll again` on an older result | The older roll is repeated and your choices stay |
| Roll 100d100 with 10 bonus groups of 100d100, 100 times | Every total appears, and the window still responds |
| Switch `Dark mode` on and off | The whole window changes and stays readable, and your choices and results stay |
| Open the app twice | Two windows that do not affect each other |
| Close and reopen the app | No results |

## Check before the first release

These cannot be fully automated. Repeat any that a later change could affect.

- **Ubuntu desktop (FR-023)**: on a full Ubuntu 26.04 desktop, not WSL, extract the download and open
  `roll-model` by following the README. Also try double-clicking it. Then correct the README, which says that
  this is untested.
- **Missing files (User Story 3)**: move the executable to an empty folder and open it. A message says
  what is missing.
- **Privacy (FR-026)**: make a roll labelled `zebra-privacy-check`, close the app, and search for that
  text in `%LOCALAPPDATA%` and `%APPDATA%` on Windows, and in `~/.local`, `~/.config`, and `~/.cache` on
  Linux. It must not appear.
- **Offline (FR-025)**: disconnect from the network, open the app, and roll. While it is open, check that
  it has no listening ports, using `Get-NetTCPConnection` or `ss -ltnp`.
- **Keyboard and scaling (FR-021)**: complete every row above using only the keyboard. Repeat with the display
  scale at 200%.
- **First use (SC-001)**: ask five people who have not used the CLI to roll 1d20+5 with advantage. At
  least four should manage it within a minute, without help.
