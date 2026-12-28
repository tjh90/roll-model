# Data Model: Reroll and Minimum for Added Dice

This describes changes to the types in the [core data model](../001-dice-roller-cli/data-model.md) and the
[desktop data model](../003-desktop-ui/data-model.md). Both are updated to match during implementation.

## RollRequest (core)

`Added`, of type `AddedDice`, replaces `Add`. It has no dice by default.

## AddedDice (core)

A new record that keeps the choice beside the dice that it affects.

| Field | Type | Default | Validation |
|-------|------|---------|------------|
| `Add` | list of strings | Required | Dice strings without a modifier; at most 10 groups with `RollRequest.Subtract`, as before |
| `IncludeAdded` | bool | false | When true: needs `Reroll` or `Minimum`, at least one group in `Add`, and a `Mode` of Normal |

When `IncludeAdded` is true, two existing rules change:

| Field | Accepted values |
|-------|-----------------|
| `Reroll.Value` | 1 to one less than the sides of the smallest main or added die |
| `Minimum` | 1 to the sides of the smallest main or added die |

`Reroll.Limit` is still 1 to 100, and applies to main and added dice together. Subtracted dice do not affect any of
these checks.

### Order of checks

The new combinations are checked after the mode and keep checks, and before the reroll and minimum values. All
checks still come before any roll.

## DieResult (core)

The fields do not change. What an added die can hold does:

| Field | Added die, option off | Added die, option on |
|-------|-----------------------|----------------------|
| `Face` | Equals `Original` | The face after any reroll |
| `Final` | Equals `Original` | The higher of `Face` and the minimum |
| `Rerolled`, `Raised` | false | As for a main die |
| `Dropped` | false | false |

Subtracted dice always have three equal values and three false flags.

## Choosing dice to reroll

1. The candidates are the dice in the pool that show the reroll value or lower. The pool is the main dice, followed
   by the added dice in the order given if `IncludeAdded` is true.
2. Sort them by expected gain, `(sides + 1) / 2 - face`, highest first. Equal dice stay in pool order.
3. Take as many as the limit allows, or all of them if there is no limit. Advantage and disadvantage still allow
   only one.

## RollForm (desktop)

| New field | Type | When the app opens |
|-----------|------|--------------------|
| `IncludeAdded` | yes or no | No |
| `CanIncludeAdded` | yes or no, worked out from the other choices | No |

- `CanIncludeAdded` is yes when at least one bonus dice row is set to Add, and reroll or minimum is on.
- The request includes added dice only when both fields are yes.
- `IncludeAdded` keeps its value while the checkbox is hidden, as `HasRerollLimit` does. If the checkbox appears
  again, it shows that value.
- Changing a bonus dice row, reroll, or minimum updates both `CanIncludeAdded` and the summary.
