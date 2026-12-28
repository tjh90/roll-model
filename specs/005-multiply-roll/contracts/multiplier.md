# Contract: Multiplier

What this feature adds to the existing contracts. The implementation adds it to them, and they remain the full
reference:

- [Command line](../../001-dice-roller-cli/contracts/cli.md)
- [Core API](../../001-dice-roller-cli/contracts/core-api.md)
- [Desktop UI](../../003-desktop-ui/contracts/ui.md)

## Core

`RollRequest` gains `int? Multiplier`, and `RollResult` gains `int Multiplier`, as described in the
[data model](../data-model.md). The order of random values does not change.

These messages come after every existing one, in this order:

| Problem | Message |
|---------|---------|
| Multiplier | `The multiplier must be from 2 to 1000.` |
| Multiplier with a modifier | `A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is multiplied too. Leave out the modifier.` |

## Command line

`--multiply N` can be given once. Other problems with it get the existing messages for a number option:

| Problem | Message |
|---------|---------|
| No value | `Required argument missing for option: '--multiply'.` |
| Not a whole number | `--multiply needs a whole number, not '{value}'.` |
| Repeated | `--multiply can be given only once.` |

### Text output

A `Multiplier` line comes last in each result, and only when a multiplier is used. `Modifier` still always appears.

`dice 6d6 --multiply 10`

```text
Total: 210
  Main: d6 [1] d6 [2] d6 [3] d6 [4] d6 [5] d6 [6]
  Modifier: +0
  Multiplier: x10
```

### JSON output

`multiplier` is always present, after `modifier`:

| Result field | Type | Meaning |
|--------------|------|---------|
| `multiplier` | integer | The multiplier, or 1 |

`dice 1d4 --multiply 10 --json`

```json
[{"label":null,"total":30,"modifier":0,"multiplier":10,"natural":null,"main":[{"sides":4,"original":3,"face":3,"final":3,"rerolled":false,"raised":false,"dropped":false}],"added":[],"subtracted":[]}]
```

### Help

`--help` describes the option, says what it multiplies and why it cannot be used with a modifier, lists the JSON
field, and says that a critical hit is not made by multiplying. This example joins the others, in the help and in
`examples.txt`:

```text
dice 6d6 --multiply 10
```

## Desktop app

| Extra rule | Control | Name |
|------------|---------|------|
| `Multiply`, between `Minimum value` and `Repeat` | Number, starting at 10 | `Multiply by` |

- **Explanation**, with the control and as the button's tooltip: `Multiplies the total of the dice. Cannot be used
  with a modifier.`
- **Description of the roll**: `multiply by {n}`, after any minimum and before any repeat, such as
  `6d6, multiply by 10, 3 times`.
- **Empty or malformed number**: `Multiply by needs a whole number.`
- **Results**: each repetition shows `Multiplier` and `x{n}` after the dice, in the latest result and in earlier
  ones, unless there is no multiplier. A modifier of 0 stays hidden, as now.
- **Copying**: exactly what the CLI prints, as now.
