# Data Model: Desktop UI

**Plan**: [plan.md](./plan.md)

The UI uses `RollRequest`, `RollResult`, and `DieResult` from the core, unchanged. They are described in
the [CLI data model](../001-dice-roller-cli/data-model.md). It adds three types, held only in memory.

## RollForm

What the user has chosen. A number is empty when its field is blank or does not hold a whole number.

| Field | Type | When the app opens |
|-------|------|--------------------|
| `Count` | whole number or empty | 1 |
| `Sides` | whole number or empty | 20 |
| `IsOtherDie` | yes or no: whether the sides are typed | No |
| `Modifier` | whole number or empty | 0 |
| `Mode` | Normal, Advantage, or Disadvantage | Normal |
| `KeepRule` | All, Highest, or Lowest | All |
| `KeepCount` | whole number or empty | 1 |
| `IsRerolling`, `RerollValue` | yes or no; whole number or empty | No; 1 |
| `HasRerollLimit`, `RerollLimit` | yes or no; whole number or empty | No; 1 |
| `HasMinimum`, `Minimum` | yes or no; whole number or empty | No; 2 |
| `IncludeAdded` | yes or no | No |
| `HasMultiplier`, `Multiplier` | yes or no; whole number or empty | No; 10 |
| `BonusDice` | list of `BonusDiceForm`, at most 10 | Empty |
| `IsRepeating`, `Times` | yes or no; whole number or empty | No; 6 |
| `HasLabel`, `Label` | yes or no; text | No; empty |

`BonusDiceForm` holds `IsSubtracted`, `Count`, and `Sides`, starting as an added 1d4.

### Rules

- **Notation** (FR-010): `{Count}d{Sides}`, followed by the modifier with its sign unless it is 0. While
  a needed field is empty, there is no notation.
- **Request**: a rule that is off is left out. An empty label becomes no label. Everything else goes to
  the core as entered, even if out of range.
- **Empty fields**: a needed field that is empty stops the roll, with a message naming it. This is the
  only validation in the UI. The core does the rest.
- **Reroll limit**: can be set only while rerolling is on. Turning rerolling off leaves it out.
- **Including added dice**: `CanIncludeAdded` is yes while a bonus dice row is set to Add and rerolling or the
  minimum is on. Otherwise the choice is left out of the request, but kept in case it can apply again.
- **Bonus dice**: the rule is on while the list has any. Turning it on adds one, and turning it off empties
  the list.
- **Keep**: the rule is on unless `KeepRule` is All. Turning it on chooses Highest.
- **Reset** (FR-011): replaces the form with a new one.

## DisplayedResult

One entry in the list.

| Field | Type | Meaning |
|-------|------|---------|
| `Number` | whole number | Counts up from 1 for each roll since the app opened |
| `Request` | `RollRequest` | What was rolled |
| `Results` | list of `RollResult` | One for each repetition |
| `CopyMessage` | text or empty | How the last attempt to copy it went |

Only `CopyMessage` changes, and copying, rolling, clearing, or resetting empties it. `RollRequest` is immutable, so later changes to the form cannot affect it. Its bonus
dice must be copied from the form rather than shared with it.

## RollSession

Everything on screen. Each window has one.

| Field | Type |
|-------|------|
| `Form` | `RollForm` |
| `Results` | list of `DisplayedResult`, newest first, at most 100 |
| `Error` | text or empty |

| Action | Effect |
|--------|--------|
| Roll | Rolls the form's request. On success, adds a result and clears the error. On failure, sets the error only. |
| Roll again | Rolls a listed result's request and adds a new result. The form is unchanged. |
| Copy as text, Copy as JSON | Puts a listed result on the clipboard, and sets its message to say whether that worked. |
| Clear results | Empties the list. The form and the numbering are unchanged. |
| Reset | Resets the form and clears the error. The list is unchanged. |

Adding a result to a list of 100 removes the oldest.
