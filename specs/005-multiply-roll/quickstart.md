# Quickstart: Multiply a Roll

How to confirm that the feature meets the [specification](./spec.md). Run commands from the repository root, in
PowerShell or Bash. Prerequisites are in the [CLI
quickstart](../001-dice-roller-cli/quickstart.md#prerequisites).

## Build and test

```text
dotnet restore
dotnet format --no-restore --verify-no-changes
dotnet build --no-restore
dotnet test --project tests/RollModel.Tests --no-build
```

Expected: every command exits with code 0 and no warnings.

Existing tests that compare text output must pass without being edited. In those that compare JSON, the only
change to the expected output is `"multiplier":1` (SC-004).

## Command line

Publish `dice` and add it to your `PATH`, as in the [CLI
quickstart](../001-dice-roller-cli/quickstart.md#publish). Formats and messages are in the
[contract](./contracts/multiplier.md).

| Command | Expected |
|---------|----------|
| `dice 6d6 --multiply 10` | A total of 10 times the dice, and `Multiplier: x10` |
| `dice 6d6 --multiply 10 --times 3` | Three results, each multiplied |
| `dice 3d6 --reroll 1 --min 3 --keep-highest 2 --add 1d4 --subtract 1d6 --multiply 10` | (Kept dice + d4 - d6) x 10 |
| `dice 6d6 --multiply 10 --json` | One line, with `"multiplier":10` |
| `dice 1d20+5` | No mention of a multiplier |
| `dice 1d20+5 --json` | `"multiplier":1` |
| `dice 6d6+0` | Accepted, as before |

Each of these prints one message to standard error, prints nothing to standard output, and exits with code 2:

| Command | Message mentions |
|---------|------------------|
| `dice 1d10+500 --multiply 25` | That a roll with a modifier cannot be multiplied, and why |
| `dice 2d6-1 --multiply 2` | The same |
| `dice 6d6+0 --multiply 10` | The same |
| `dice 6d6 --multiply 1` | From 2 to 1000 |
| `dice 6d6 --multiply 1001` | From 2 to 1000 |
| `dice 6d6 --multiply 1.5` | Needing a whole number |
| `dice 6d6 --multiply 10 --multiply 10` | The repeated option |

## Desktop app

```text
dotnet run --project src/RollModel.Desktop
```

| Do this | Expect |
|---------|--------|
| Choose 6 dice and d6, turn on `Multiply`, and roll | `6d6, multiply by 10`, a total of 10 times the dice, and `x10` under `Multiplier` |
| Copy it as text, then as JSON | The CLI's formats, with the multiplier |
| Set the modifier to 5 and roll | The CLI's message, no new result, and your choices kept |
| Set the modifier to 0 and roll | A new result |
| Press `Roll again` on an earlier multiplied roll | Another roll with the same multiplier |
| Press `Reset choices` and roll | One d20, with no multiplier |

Do this once with the keyboard alone.

## Documents and agents

- Check that `--help`, the guide, and the skill agree on the option, its accepted values, and the JSON field.
- **SC-006**: give an agent only the skill, then a fresh one only the output of `dice --help`. Ask each for the
  commands for "how far away are they, 6d6 x 10 feet?" and "a critical hit for 2d6+3: double the dice, not the
  modifier".
  Expected: `dice 6d6 --multiply 10` and `dice 4d6+3`, first time.
