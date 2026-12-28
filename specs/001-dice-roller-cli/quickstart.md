# Quickstart: Dice Roller Core and CLI

How to build the tool and confirm that it meets the [specification](./spec.md). Run every command
from the repository root, in PowerShell or Bash.

## Prerequisites

- .NET SDK 11.0.101, the exact version pinned in `global.json`
- A C++ toolchain, for publishing only: Visual Studio's "Desktop development with C++" workload on
  Windows, or `clang` and `zlib1g-dev` on Ubuntu

## Build and test

These are the checks that CI runs:

```text
dotnet restore
dotnet format --no-restore --verify-no-changes
dotnet build --no-restore
dotnet test --project tests/RollModel.Tests --no-build
```

Expected: every command exits with code 0 and no warnings.

## Publish

After restoring, use the line for your platform.

```text
dotnet publish src/RollModel.Cli --no-restore -r win-x64 -o publish/cli
dotnet publish src/RollModel.Cli --no-restore -r linux-x64 -o publish/cli
```

Expected: `publish/cli` holds a single executable, `dice.exe` or `dice`, with `README.md` and
`skills/dice/SKILL.md`, plus optional debug symbols.
Add the folder to your `PATH` to run the examples below.

## Validate the examples

Output formats are defined in [contracts/cli.md](./contracts/cli.md).

| Command | Expected |
|---------|----------|
| `dice 1d20+5` | One d20 and a total 5 higher |
| `dice 1d20+5 --advantage --add 1d4` | Two d20s with one dropped, and one added d4 |
| `dice 1d20+3 --subtract 1d4` | One d20, and a d4 taken from the total |
| `dice 4d6 --keep-highest 3 --times 6 --label "Ability scores"` | Six results, each with one of four dice dropped |
| `dice 2d6+3 --min 3` | No die counts as less than 3 |
| `dice 2d6+3 --add 1d8 --min 3 --include-added` | No die counts as less than 3, including the d8 |
| `dice 1d20+2 --reroll 1` | Any 1 is rerolled once |
| `dice 3d10+2 --keep-highest 2 --min 2` | Three dice with one dropped, and none counting as less than 2 |
| `dice 8d6 --reroll 2 --reroll-limit 3` | At most three dice rerolled |
| `dice 2d10 --add 4d6 --reroll 2 --reroll-limit 3 --include-added` | At most three dice rerolled, counting both sizes |
| `dice 6d6 --multiply 10` | A total of 10 times the dice, and `Multiplier: x10` |
| `dice 1d20+5 --json` | One line holding an array of one object |

## Validate errors

Each of these prints one message to standard error, prints nothing to standard output, and exits
with code 2. Check the code with `$LASTEXITCODE` in PowerShell or `$?` in Bash.

| Command | Message mentions |
|---------|------------------|
| `dice 3d6 --keep-highest 5` | Keeping from 1 to 3 dice |
| `dice 1d20 --advantage --disadvantage` | Cancelling out and rolling a plain 1d20 |
| `dice 2d6 --advantage` | Needing a single d20 |
| `dice 1d20 --json --json` | The repeated option |
| `dice 1d20 --min x` | Needing a whole number |

## Validate the remaining success criteria

- **Speed (SC-003)**: time `dice 1d20` in PowerShell with `Measure-Command { dice 1d20 }`, or in
  Bash with `time dice 1d20`. Expected: under half a second.
- **Fairness (SC-004)**: run the explicit fairness test, which CI covers with a looser limit:

  ```text
  dotnet test --project tests/RollModel.Tests -- --explicit only
  ```

  Fair dice fail this about once in 140 runs, so repeat a failure before investigating it.
- **Help for agents (SC-002)**: give an AI agent only the output of `dice --help`, and ask for the
  commands for ten common rolls described in plain language. Expected: at least nine are correct
  first time.
