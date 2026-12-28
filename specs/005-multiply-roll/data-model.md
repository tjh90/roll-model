# Data Model: Multiply a Roll

**Plan**: [plan.md](./plan.md)

This lists only what changes. The rest is in the [CLI data model](../001-dice-roller-cli/data-model.md) and the
[desktop data model](../003-desktop-ui/data-model.md), which this feature updates to match.

## RollRequest

| New field | Type | Default | Rule |
|-----------|------|---------|------|
| `Multiplier` | int? | null | 2 to 1000, and only with a dice string that has no modifier |

Null means that the roll is not multiplied.

## RollResult

| Field | Type | Meaning |
|-------|------|---------|
| `Multiplier` (new, after `Modifier`) | int | The multiplier, or 1 |
| `Total` (changed) | int | (Kept main dice + added dice - subtracted dice) x multiplier + modifier, using final values |

At least one of these is always true: `Multiplier` is 1, or `Modifier` is 0. `Natural` and every `DieResult` are the
same with or without a multiplier.

## DiceString

Internal to the core.

| New field | Type | Meaning |
|-----------|------|---------|
| `HasModifier` | bool | Whether a modifier was written, including `+0` or `-0` |

## RollForm

In the desktop app.

| New field | Type | When the app opens |
|-----------|------|--------------------|
| `HasMultiplier`, `Multiplier` | yes or no; whole number or empty | No; 10 |

The existing rules for the form apply: a rule that is off is left out, an empty field stops the roll, and a reset
restores the first values. The notation leaves out a modifier of 0, so such a roll can be multiplied.

## DisplayedRepetition

In the desktop app.

| New field | Type | Meaning |
|-----------|------|---------|
| `Multiplier` | text or empty | The multiplier, such as `x10`, or empty if there is none |
