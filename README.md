# Roll Model

A dice roller for D&D 2024. It has a desktop app, and a command-line tool, `dice`, that is easy for both
people and AI agents to use. They share the same rolling rules.

## Examples

```text
> dice 1d20+5 --advantage --add 1d4 --label "Goblin attack"
Goblin attack
Total: 28 (natural 20)
  Main: d20 [8, dropped] d20 [20]
  Added: d4 [3]
  Modifier: +5
```

| Command | Use |
|---------|-----|
| `dice 1d20+3 --subtract 1d4` | Saving throw under Bane |
| `dice 4d6 --keep-highest 3 --times 6` | Six ability scores |
| `dice 2d6+3 --min 3` | Damage with Great Weapon Fighting |
| `dice 1d20+2 --reroll 1` | Ability check with Halfling Luck |
| `dice 1d20+5 --json` | Any roll as JSON |

Run `dice --help` for every option. The full output format is in the
[command-line contract](specs/001-dice-roller-cli/contracts/cli.md).

## Install

Download the file for your platform from the
[latest release](https://github.com/tjh90/roll-model/releases/latest). Neither program needs a .NET
installation or a network connection.

### Desktop app

Keep the extracted files together, because the app needs the files beside it.

**Windows**: right-click `roll-model-<version>-win-x64.zip` and choose **Extract All**, then open
`roll-model.exe`. Windows may warn that it does not recognise the app, because the download is not signed.
To open it anyway, choose **More info**, then **Run anyway**.

**Linux**: the app is tested on the current Ubuntu LTS release, which needs nothing else installed. In the
Files app, right-click `roll-model-<version>-linux-x64.tar.gz` and extract it. Then right-click `roll-model` in
the extracted folder and choose **Run as a Program**, because double-clicking may not open it.

Opening it from the Files app has not been tested yet. If that does not work, use a terminal. In the folder you
downloaded to, run this with the version in the file's name:

```bash
tar -xzf roll-model-<version>-linux-x64.tar.gz
./roll-model-<version>/roll-model
```

### Command line

**Windows**: extract `dice-<version>-win-x64.zip`, then run this in PowerShell from the folder that
holds `dice.exe`:

```powershell
./dice 1d20+5
```

**Linux**: in the folder you downloaded to, run this with the version in the file's name:

```bash
tar -xzf dice-<version>-linux-x64.tar.gz
./dice 1d20+5
```

To run `dice` from any folder, move it to one that is on your `PATH`. The [changelog](CHANGELOG.md)
lists what changed in each version.

## Build

You need the .NET SDK version in [global.json](global.json). Publishing also needs a C++ toolchain,
as described in the [quickstart](specs/001-dice-roller-cli/quickstart.md).

```text
dotnet restore
dotnet build --no-restore -c Release
dotnet test --project tests/RollModel.Tests --no-build -c Release
```

To create programs that run without .NET installed, use `win-x64` or `linux-x64` to match your platform:

```text
dotnet publish src/RollModel.Cli --no-restore -c Release -r win-x64 -o publish/cli
dotnet publish src/RollModel.Desktop --no-restore -c Release -r win-x64 -o publish/desktop
```

The remaining checks are in the quickstarts for the [command line](specs/001-dice-roller-cli/quickstart.md)
and the [desktop app](specs/003-desktop-ui/quickstart.md). Project rules
are in the [constitution](.specify/memory/constitution.md).

### Build telemetry

The desktop app uses [Avalonia](https://avaloniaui.net/). By default, its packages
[report anonymous details of each build](https://www.nuget.org/packages/Avalonia.BuildServices) to
Avalonia's developers. This includes a random identifier for your machine, a hash of the project's name,
and details of your computer and tools, but no source code. Avalonia says that apps built with it send
nothing.

This repository turns the reporting off. You do not need to set anything up. It does this in three ways,
so that a change to one of them does not turn reporting back on:

| Where | What it does | Applies to |
|-------|--------------|------------|
| [ci.yml](.github/workflows/ci.yml) | Sets the environment variable `AVALONIA_TELEMETRY_OPTOUT` to 1 | CI |
| [Directory.Build.targets](Directory.Build.targets) | Sets the same variable at the start of each project's build | Every build |
| [Directory.Build.targets](Directory.Build.targets) | Replaces Avalonia's `AvaloniaStats` build target with an empty one, so that the reporting never runs | Every build |

Avalonia documents only the variable. Setting it from the build and replacing the target are our own
workarounds. An Avalonia update could break the replacement by renaming the target, but the variable would
still apply. After updating Avalonia, follow the
[quickstart](specs/003-desktop-ui/quickstart.md#check-that-build-telemetry-is-off) to check that both still
work.

There are two things to avoid:

- **Installing a free Avalonia Community licence** on a machine that builds this project. Its terms remove
  the right to opt out.
- **Building with `dotnet build -mt`** without setting the variable first, because the build fails. To set
  it in PowerShell:

  ```powershell
  $env:AVALONIA_TELEMETRY_OPTOUT = "1"
  ```

  In Bash:

  ```bash
  export AVALONIA_TELEMETRY_OPTOUT=1
  ```

## Releasing

Add user-visible changes to `[Unreleased]` in [CHANGELOG.md](CHANGELOG.md) in the pull request that
makes them. Leave out internal changes and routine dependency updates.

To make a release:

1. In a pull request, check that `VERSION` in [ci.yml](.github/workflows/ci.yml) suits the changes, and
   move the `[Unreleased]` changes in the changelog under that version and today's date.
2. Merge it, then run the CI workflow on `main` with the **release** option turned on.
3. In a new pull request, increase `VERSION`. Every other build fails until this is merged.

If the run fails, nothing is published. Fix the cause and run it again with the same version. If a
published release has a fault, fix it in a new version.

The [release contract](specs/002-versioned-releases/contracts/release.md) has the full steps and
formats.

## Licence

[GPL-3.0](LICENSE)
