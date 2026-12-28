# Data Model: Dice Roller Core and CLI

**Date**: 2026-12-24 | **Plan**: [plan.md](./plan.md)

All types belong to the core, cannot be changed after creation, and exist only while a command runs.

## RollRequest

What the caller asked for, before validation. Choices that exclude each other share one field, so an
impossible combination such as advantage with disadvantage cannot be expressed. The core rejects
everything else that is invalid.

| Field | Type | Default | Rule |
|-------|------|---------|------|
| `Dice` | string | Required | `[count]d<sides>[+modifier or -modifier]`; see Dice strings |
| `Mode` | RollMode | `Normal` | Anything but `Normal` needs a single d20 and excludes `Keep` |
| `Keep` | Keep? | null | See below |
| `Reroll` | Reroll? | null | See below |
| `Minimum` | int? | null | 1 to sides |
| `Added` | AddedDice | No dice | See below |
| `Subtract` | list of strings | Empty | Dice strings without a modifier; at most 10 groups with `Added.Add` |
| `Multiplier` | int? | null | 2 to 1000, and only if `Dice` has no modifier, not even `+0` |
| `Times` | int | 1 | 1 to 100 |
| `Label` | string? | null | 1 to 200 characters, with no control characters or line breaks |

### Supporting types

| Type | Members | Rule |
|------|---------|------|
| `RollMode` | Enum: `Normal`, `Advantage`, `Disadvantage` | |
| `KeepWhich` | Enum: `Highest`, `Lowest` | |
| `Keep` | `Which` (KeepWhich), `Count` (int) | `Count` is 1 to the number of main dice |
| `Reroll` | `Value` (int), `Limit` (int?, default null) | `Value` is 1 to sides - 1; `Limit` is 1 to 100, and at most 1 with advantage or disadvantage |
| `AddedDice` | `Add` (list of strings), `IncludeAdded` (bool, default false) | `Add` holds dice strings without a modifier. When `IncludeAdded` is true, `Reroll` and `Minimum` also apply to these dice. That needs either of them, a group in `Add`, and a `Mode` of `Normal`. Their values are then limited by the smallest main or added die. |

A null `Limit` means no cap, except that advantage and disadvantage always reroll at most one die.

### Dice strings

- The format is an optional count, `d` or `D`, sides, and an optional signed modifier.
- Only the digits 0 to 9 are accepted, with no spaces.
- A missing count means 1, and a missing modifier means 0.
- Count is 1 to 100, sides 2 to 100, and the modifier -1000 to +1000. Numbers too large to store are
  reported as out of range.

## RollResult

The outcome of one repetition. A request returns one result per repetition, in the order rolled.

| Field | Type | Meaning |
|-------|------|---------|
| `Label` | string? | The label from the request, unchanged |
| `Total` | int | (Kept main dice + added dice - subtracted dice) x multiplier + modifier, using final values |
| `Modifier` | int | The modifier, or 0 |
| `Multiplier` | int | The multiplier, or 1 |
| `Natural` | Natural? | `Twenty` or `One` when flagged, otherwise null |
| `Main` | list of DieResult | Every main die in the order rolled, including dropped dice |
| `Added` | list of DieResult | Every added bonus die |
| `Subtracted` | list of DieResult | Every subtracted bonus die, as positive values |

`Natural` is set only when exactly one main die is kept, it is a d20, and its `Face` is 20 or 1.
The `Natural` enum has the values `One` = 1 and `Twenty` = 20, so JSON output shows the
number itself.

## DieResult

| Field | Type | Meaning |
|-------|------|---------|
| `Sides` | int | Number of sides |
| `Original` | int | The first face rolled |
| `Face` | int | The face after any reroll; equals `Original` if not rerolled |
| `Final` | int | The value that counts: the higher of `Face` and the minimum |
| `Rerolled` | bool | The die was rerolled, even if it showed the same face again |
| `Raised` | bool | `Final` is higher than `Face` |
| `Dropped` | bool | The die does not count towards the total |

For bonus dice, `Original`, `Face`, and `Final` are equal, and the three flags are false. The exception is added
dice in a request where `Added.IncludeAdded` is true, which can be rerolled and raised like main dice, but never dropped.

## Differences from the specification's entities

- **Dice Group** has no type of its own in results. The `Main`, `Added`, and `Subtracted` lists show
  each die's role, and each die carries its own sides.
- **Advantage and disadvantage** become two d20s with the highest or lowest kept, so results need no
  extra field.
