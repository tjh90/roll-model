# Contract: Including Added Dice

What this feature adds to the existing contracts. During implementation, the same changes are made to the
[core](../../001-dice-roller-cli/contracts/core-api.md), [CLI](../../001-dice-roller-cli/contracts/cli.md), and
[desktop UI](../../003-desktop-ui/contracts/ui.md) contracts, which remain the reference afterwards.

## Core

`RollRequest.Add` is replaced by `public AddedDice Added { get; init; }`, which has no dice by default. `AddedDice`
is a new record: `AddedDice(IReadOnlyList<string> Add, bool IncludeAdded = false)`.

### Order of random values

| `IncludeAdded` | Order for each repetition |
|----------------|---------------------------|
| false | Main dice, rerolls from the lowest die upwards, added groups, subtracted groups (unchanged) |
| true | Main dice, added groups, rerolls from the greatest expected gain down, subtracted groups |

### Validation messages

These come after the keep count message and before the reroll value message, in this order:

| Problem | Message |
|---------|---------|
| Neither a reroll nor a minimum | `Added dice can be included only in a reroll or a minimum, and this roll has neither.` |
| No added dice | `This roll has no added dice to include in the reroll or minimum.` |
| Advantage or disadvantage | `Advantage and disadvantage cannot be used when the reroll or minimum includes added dice. Roll the added dice separately.` |

The reroll value and minimum messages do not change. With `IncludeAdded`, `{sides}` is the smallest main or added
die. For example, `2d6 --add 1d4 --min 5 --include-added` gives `The minimum for a d4 must be from 1 to 4.`

## Command line

| Option | Help description |
|--------|------------------|
| `--include-added` | `Apply the reroll and minimum to added dice as well.` |
| `--reroll-limit N` | `Reroll at most N dice, furthest below average first. Needs --reroll.` (changed) |

`--include-added` is a flag, so it takes no value and can be given only once. It comes after `--min` in the help.

The second paragraph of the help becomes:

```text
Rules apply in this order: reroll, then minimum, then keep. They affect only
the main dice, unless --include-added applies reroll and minimum to --add dice
as well. A natural 20 or natural 1 is flagged when exactly one d20 is kept.
```

These examples are added to the help, `tests/smoke/examples.txt`, and the table in the CLI quickstart:

| Heading in the help | Command |
|---------------------|---------|
| `Great Weapon Fighting with extra damage dice:` | `dice 2d6+3 --add 1d8 --min 3 --include-added` |
| `Ice Storm, rerolling up to three dice with Empowered Spell:` | `dice 2d10 --add 4d6 --reroll 2 --reroll-limit 3 --include-added` |

### Output

The layout and the JSON fields do not change. An added die uses the same words as a main die, apart from `dropped`:

```text
Total: 14
  Main: d6 [1, raised to 3] d6 [5]
  Added: d8 [2, raised to 3]
  Modifier: +3
```

## Desktop app

| Item | Value |
|------|-------|
| Control | Checkbox, below `Add bonus dice` |
| Name | `Apply reroll and minimum to added dice` |
| Shown when | At least one row is set to Add, and `Reroll low dice` or `Minimum value` is on |
| Explanation | `Use this for rules that cover every damage die, such as Great Weapon Fighting, but not with Bless or Guidance.` |
| In `Your roll` and each result | `include added dice`, after the reroll and minimum, such as `2d6+3, add 1d8, minimum 3, include added dice` |

While the checkbox is hidden, the option is not in effect.

## Documents

| Document | Change |
|----------|--------|
| Guide | An entry for `--include-added` after `--min`, in the same form as the others, and a link to it in the contents |
| Guide and skill | The order in which a limited reroll takes dice: the most to gain first, which is the lowest for dice of one size |
| Guide and skill | `How rules combine`: the rules affect only main dice unless `--include-added` is given. Keep rules never affect bonus dice, and nothing affects subtracted dice. |
| Guide and skill | The accepted values of `--reroll` and `--min` depend on the smallest die that they apply to |
| Guide and skill | The new rejected combinations |
| Guide | The two example commands, under `Common rolls`, in terms that do not depend on one game |
| Guide, root README, and changelog | No references to D&D or its rules, as far as practical |
| Skill | The two example commands, under `Common D&D rolls` |
| Changelog | One entry under `Added`, covering `dice` and the desktop app |

The skill says what the option does and which D&D rules need it. It does not tell an agent when to roll.
