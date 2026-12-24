# Roll Model

A dice roller for D&D 2024. It has a command-line tool, `dice`, that is easy for both people and AI
agents to use. A browser UI that shares the same rolling rules is planned.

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
[latest release](https://github.com/tjh90/roll-model/releases/latest). It needs no other software.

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
dotnet test --no-build -c Release
```

To create a single executable that runs without .NET installed, use `win-x64` or `linux-x64` to
match your platform:

```text
dotnet publish src/RollModel.Cli --no-restore -c Release -r win-x64 -o publish
```

The [quickstart](specs/001-dice-roller-cli/quickstart.md) covers the remaining checks. Project rules
are in the [constitution](.specify/memory/constitution.md).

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
