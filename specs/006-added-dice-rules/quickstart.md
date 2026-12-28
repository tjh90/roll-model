# Quickstart: Reroll and Minimum for Added Dice

How to confirm that the feature meets the [specification](./spec.md). Run every command from the repository root,
in PowerShell or Bash.

## Prerequisites

The same as for the [CLI quickstart](../001-dice-roller-cli/quickstart.md#prerequisites).

## Automated checks

```text
dotnet restore
dotnet format --no-restore --verify-no-changes
dotnet build --no-restore
dotnet test --project tests/RollModel.Tests --no-build
```

Expected: every command exits with code 0. The tests use fixed dice values, so they cover:

- every acceptance scenario in User Stories 1 to 4;
- the order of rerolls, including ties and several added groups;
- each message in the [contract](./contracts/include-added.md);
- the same text and JSON from the CLI and the app for every documented example.

The tests that existed before this feature must pass with the same dice and expected results. Their only edits are
to build requests with `AddedDice`, and to add the new option and examples. This shows that existing commands have
not changed (SC-002).

## Try the command line

Results are random, so repeat a command until the dice show what you want to check. After `--`, options go to
`dice`.

| Command | Expected |
|---------|----------|
| `dotnet run --project src/RollModel.Cli -- 2d6+3 --add 1d8 --min 3 --include-added` | No die counts as less than 3, including the d8 |
| `dotnet run --project src/RollModel.Cli -- 2d10 --add 4d6 --reroll 2 --reroll-limit 1 --include-added` | At most one die is rerolled. A d10 showing 1 or 2 is chosen before any d6. |
| `dotnet run --project src/RollModel.Cli -- 1d20+2 --add 1d4 --reroll 1` | The d4 is never rerolled |

Each of these prints one message to standard error, prints nothing to standard output, and exits with code 2:

| Options after `2d6` | Message mentions |
|---------------------|------------------|
| `--add 1d4 --include-added` | Having neither a reroll nor a minimum |
| `--min 3 --include-added` | Having no added dice |
| `--subtract 1d4 --min 3 --include-added` | Having no added dice |
| `--add 1d4 --min 5 --include-added` | A d4 accepting a minimum from 1 to 4 |
| `--add 1d4 --reroll 4 --include-added` | A d4 accepting a reroll value from 1 to 3 |

`1d20 --advantage --add 1d4 --reroll 1 --include-added` is rejected too, and its message mentions advantage.

## Try the desktop app

```text
dotnet run --project src/RollModel.Desktop
```

1. Choose 2d6+3, and turn on **Bonus dice** with an added 1d8. The new checkbox is not shown yet.
2. Turn on **Minimum value**, and enter 3. The checkbox appears with the bonus dice.
3. Turn it on. **Your roll** says `2d6+3, add 1d8, minimum 3, include added dice`.
4. Roll until the d8 shows 1 or 2. It is shown as raised to 3.
5. Turn off **Minimum value**. The checkbox goes away, and the roll no longer includes added dice.
6. Press **Roll again** on the earlier result. It still includes added dice.
7. Press **Reset choices**, then repeat steps 1 and 2. The checkbox is off.

Do steps 1 to 3 once using only the keyboard.

## Check the documents

1. Compare the help, the [guide](../../src/RollModel.Cli/README.md), and the
   [skill](../../skills/dice/SKILL.md) with the [contract](./contracts/include-added.md). None may still say that
   reroll and minimum never affect added dice, or that a limited reroll always takes the lowest dice.
2. Give an agent only the skill, and ask for the command for each of these (SC-005):

   | Request | Should use `--include-added` |
   |---------|------------------------------|
   | 2d6+3 damage and an extra 1d8. Any 1 or 2 on a damage die counts as a 3 | Yes |
   | 2d10 and 4d6 damage, rerolling up to three damage dice that show 1 or 2 | Yes |
   | An attack at +5 with a bonus d4. A 1 on the d20 is rerolled once | No |
   | A check at +9 with a bonus d4. A 9 or lower on the d20 counts as a 10 | No |
   | 8d6 damage, rerolling up to three dice that show 1 or 2 | No |
