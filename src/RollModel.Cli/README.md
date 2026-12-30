# dice

`dice` rolls dice for tabletop games from the command line. It applies rules such as advantage, bonus dice, and
rerolls for you, and shows every die behind the total. It works offline on Windows and Linux.

## Contents

- [Install](#install)
- [Your first roll](#your-first-roll)
- [Dice strings](#dice-strings)
- [Options](#options)
  - Choose which dice count: [`--advantage`](#--advantage), [`--disadvantage`](#--disadvantage),
    [`--keep-highest`](#--keep-highest-n), [`--keep-lowest`](#--keep-lowest-n)
  - Change low dice: [`--reroll`](#--reroll-n), [`--reroll-limit`](#--reroll-limit-n), [`--min`](#--min-n),
    [`--include-added`](#--include-added)
  - Bonus dice: [`--add`](#--add-dice), [`--subtract`](#--subtract-dice)
  - Multiply the dice: [`--multiply`](#--multiply-n)
  - Repeat and label: [`--times`](#--times-n), [`--label`](#--label-text)
  - Output and information: [`--json`](#--json), [`--help`](#--help), [`--version`](#--version)
- [How rules combine](#how-rules-combine)
- [Text output](#text-output)
- [JSON output](#json-output)
- [Errors](#errors)
- [Common rolls](#common-rolls)
- [Use with an AI agent](#use-with-an-ai-agent)

## Install

Download the `dice` file for your platform from the
[latest release](https://github.com/tjh90/roll-model/releases/latest). It needs no other software.

### Windows

1. Right-click `dice-<version>-win-x64.zip` and choose **Extract All**.
2. Open the extracted `dice-<version>` folder, right-click an empty part of it, and choose **Open in
   Terminal**.
3. Make a roll:

   ```powershell
   ./dice 1d20+5
   ```

To run `dice` from any folder:

1. Move the `dice-<version>` folder to where you want to keep it.
2. In the Start menu, search for **Edit environment variables for your account** and open it.
3. Under the user variables, select **Path**, choose **Edit**, then **New**, and enter the folder's full path.
4. Close and reopen your terminal.

### Linux

In the folder you downloaded to, run these with the version in the file's name:

```bash
tar -xzf dice-<version>-linux-x64.tar.gz
cd dice-<version>
./dice 1d20+5
```

To run `dice` from any folder, copy it to `~/.local/bin`:

```bash
mkdir -p ~/.local/bin
cp dice ~/.local/bin/
```

If the `dice` command is then not found, sign out and back in. Ubuntu adds this folder to your `PATH` when you
sign in, but only if the folder exists.

## Your first roll

The rest of this guide assumes that `dice` is on your `PATH`. If it is not, run `./dice` from its own folder
instead.

Roll one 20-sided die and add 5:

```text
dice 1d20+5
```

```text
Total: 22
  Main: d20 [17]
  Modifier: +5
```

- **Total** is the result of the roll: 17 + 5 = 22.
- **Main** lists the dice you asked for. Here, one d20 showed 17.
- **Modifier** is the number added to the dice.

Rolls are random, so your numbers will differ from the examples in this guide.

## Dice strings

A dice string says what to roll, such as `2d6+3`: two six-sided dice, plus 3.

| Part | Example | Accepted values | If left out |
|------|---------|-----------------|-------------|
| Number of dice | `2` | 1 to 100 | 1 |
| Sides on each die | `d6` | 2 to 100 | Required |
| Modifier | `+3` or `-1` | -1000 to +1000 | 0 |

Write it without spaces. The `d` can be a capital letter. Each command takes one dice string, and dice of
another size are added with [`--add`](#--add-dice).

A single die, with the number left out:

```text
dice d20
```

```text
Total: 7
  Main: d20 [7]
  Modifier: +0
```

A negative modifier:

```text
dice 1d4-1
```

```text
Total: 1
  Main: d4 [2]
  Modifier: -1
```

## Options

- Options can go before or after the dice string.
- `--times 6` and `--times=6` mean the same.
- Only `--add` and `--subtract` can be repeated. Any other option can be given once.
- `N` is always a whole number.

### `--advantage`

Rolls two d20s and keeps the highest.

- **Accepted values**: none.
- **Needs**: a single d20, such as `1d20+5`. The second die is rolled for you.
- **Cannot be used with**: `--disadvantage`, `--keep-highest`, `--keep-lowest`, or `--include-added`. Advantage
  and disadvantage cancel out, so if you have both, make a plain roll.

```text
dice 1d20+5 --advantage
```

```text
Total: 19
  Main: d20 [2, dropped] d20 [14]
  Modifier: +5
```

### `--disadvantage`

Rolls two d20s and keeps the lowest.

- **Accepted values**: none.
- **Needs**: a single d20, such as `1d20+2`. The second die is rolled for you.
- **Cannot be used with**: `--advantage`, `--keep-highest`, `--keep-lowest`, or `--include-added`.

```text
dice 1d20+2 --disadvantage
```

```text
Total: 16
  Main: d20 [18, dropped] d20 [14]
  Modifier: +2
```

### `--keep-highest N`

Counts only the highest N dice.

- **Accepted values**: 1 to the number of dice rolled.
- **Cannot be used with**: `--keep-lowest`, `--advantage`, or `--disadvantage`.

```text
dice 4d6 --keep-highest 3
```

```text
Total: 10
  Main: d6 [3] d6 [2, dropped] d6 [4] d6 [3]
  Modifier: +0
```

### `--keep-lowest N`

Counts only the lowest N dice.

- **Accepted values**: 1 to the number of dice rolled.
- **Cannot be used with**: `--keep-highest`, `--advantage`, or `--disadvantage`.

```text
dice 2d20 --keep-lowest 1
```

```text
Total: 18
  Main: d20 [18] d20 [19, dropped]
  Modifier: +0
```

### `--reroll N`

Rerolls each die that shows N or lower, once. The new value stands, even if it is lower.

- **Accepted values**: 1 to one less than the number of sides. With
  [`--include-added`](#--include-added), the smallest die sets the limit.
- **With advantage or disadvantage**: at most one of the two dice is rerolled.

```text
dice 1d20+2 --reroll 1
```

```text
Total: 15
  Main: d20 [1, rerolled to 13]
  Modifier: +2
```

### `--reroll-limit N`

Rerolls at most N dice. If more qualify, those furthest below their average are rerolled first. For dice of one
size, those are the lowest.

- **Accepted values**: 1 to 100, or only 1 with advantage or disadvantage.
- **Needs**: `--reroll`.

Here four dice show 2 or lower, but only three are rerolled. One of them shows 2 again, which stands.

```text
dice 8d6 --reroll 2 --reroll-limit 3
```

```text
Total: 33
  Main: d6 [1, rerolled to 6] d6 [2, rerolled to 2] d6 [3] d6 [6] d6 [5] d6 [6] d6 [1, rerolled to 3] d6 [2]
  Modifier: +0
```

### `--min N`

Counts each die that shows less than N as N.

- **Accepted values**: 1 to the number of sides. With [`--include-added`](#--include-added), the smallest die sets
  the limit.

```text
dice 2d6+3 --min 3
```

```text
Total: 12
  Main: d6 [1, raised to 3] d6 [6]
  Modifier: +3
```

### `--include-added`

Applies `--reroll` and `--min` to the dice from `--add` as well. Use it for rules that cover both kinds of dice,
such as counting any 1 or 2 on a damage die as a 3. Leave it out for rules that cover only the main dice, such as
rerolling a 1 on a d20, so that bonus dice are not changed.

- **Accepted values**: none.
- **Needs**: at least one `--add`, and `--reroll` or `--min` or both.
- **Cannot be used with**: `--advantage` or `--disadvantage`.
- **Does not change**: dice from `--subtract`, or how `--keep-highest` and `--keep-lowest` work.

```text
dice 2d6+3 --add 1d8 --min 3 --include-added
```

```text
Total: 15
  Main: d6 [5] d6 [4]
  Added: d8 [2, raised to 3]
  Modifier: +3
```

`--reroll-limit` is then one limit for all the dice. Those furthest below their average are rerolled first, because
they have the most to gain. A d10 averages 5.5 and a d6 averages 3.5, so here the d10 showing 2 is rerolled before
any d6:

```text
dice 2d10 --add 4d6 --reroll 2 --reroll-limit 2 --include-added
```

```text
Total: 27
  Main: d10 [2, rerolled to 7] d10 [6]
  Added: d6 [5] d6 [2] d6 [1, rerolled to 6] d6 [1]
  Modifier: +0
```

If dice are equally far below their average, they are rerolled in the order rolled, starting with the main dice.

### `--add DICE`

Rolls bonus dice and adds them to the total.

- **Accepted values**: dice such as `1d4`, without a modifier. The limits are those for a
  [dice string](#dice-strings).
- **Can be repeated**, with one group of dice each time. A roll can have up to 10 groups in total, counting
  both `--add` and `--subtract`.

```text
dice 1d20+5 --add 1d4 --add 1d6
```

```text
Total: 24
  Main: d20 [15]
  Added: d4 [1] d6 [3]
  Modifier: +5
```

### `--subtract DICE`

Rolls bonus dice and subtracts them from the total.

- **Accepted values**: the same as for `--add`.
- **Can be repeated**, within the same limit of 10 groups.

```text
dice 1d20+3 --subtract 1d4
```

```text
Total: 9
  Main: d20 [10]
  Subtracted: d4 [4]
  Modifier: +3
```

### `--multiply N`

Multiplies the total of the dice by N, including any dice from `--add` and `--subtract`.

- **Accepted values**: 2 to 1000.
- **Cannot be used with**: a modifier in the dice string, not even `+0`. Rules differ on whether the modifier is
  multiplied too. A roll of 500 + 1d10 x 25 leaves it out, but doubling everything in a roll includes it. Leave out
  the modifier, then apply it yourself: for that roll, use `dice 1d10 --multiply 25` and add 500.
- **With `--times`**: each result is multiplied separately.
- **Not for critical hits that double the dice**: roll twice as many dice instead, such as `4d6+3` for `2d6+3`.

A distance of 6d6 x 10 feet:

```text
dice 6d6 --multiply 10
```

```text
Total: 210
  Main: d6 [1] d6 [2] d6 [3] d6 [4] d6 [5] d6 [6]
  Modifier: +0
  Multiplier: x10
```

### `--times N`

Makes the whole roll N times. Each result is separate, and there is no combined total.

- **Accepted values**: 1 to 100.

```text
dice 4d6 --keep-highest 3 --times 2
```

```text
Roll 1 of 2
Total: 13
  Main: d6 [1] d6 [6] d6 [1, dropped] d6 [6]
  Modifier: +0

Roll 2 of 2
Total: 12
  Main: d6 [4] d6 [3] d6 [2, dropped] d6 [5]
  Modifier: +0
```

### `--label TEXT`

Prints a label with the result, so that you can tell rolls apart. With `--times`, one label covers every
result.

- **Accepted values**: 1 to 200 characters on one line.
- **Quotes**: put the label in single quotes, so that your shell passes it on unchanged. See
  [Labels](#labels) for apostrophes and other special cases.

```text
dice 1d20+4 --label 'Goblin attack'
```

```text
Goblin attack
Total: 16
  Main: d20 [12]
  Modifier: +4
```

### `--json`

Prints the result as JSON, for scripts and AI agents. [JSON output](#json-output) explains every field.

- **Accepted values**: none.

```text
dice 1d20+2 --reroll 1 --json
```

```text
[{"label":null,"total":15,"modifier":2,"multiplier":1,"natural":null,"main":[{"sides":20,"original":1,"face":13,"final":13,"rerolled":true,"raised":false,"dropped":false}],"added":[],"subtracted":[]}]
```

### `--help`

Describes the command and every option, with examples. `-h` and `-?` do the same.

- **Accepted values**: none.

```text
dice --help
```

This is part of the output:

```text
Usage:
  dice <dice> [options]

Arguments:
  <dice>  Dice to roll, with an optional modifier: 1d20, 2d6+3, or 1d4-1.
```

### `--version`

Prints the version of `dice`.

- **Accepted values**: none.
- **Cannot be used with**: a dice string or any other option.

```text
dice --version
```

```text
2.0.0
```

## How rules combine

Rules apply in this order, whatever order you type them in:

1. **Reroll** low dice, with `--reroll`.
2. **Raise** dice to the minimum, with `--min`.
3. **Keep** the highest or lowest dice, with a keep option, advantage, or disadvantage.

They affect only the main dice, unless [`--include-added`](#--include-added) applies the first two to the dice from
`--add` as well. Nothing changes the dice from `--subtract`. The bonus dice and the modifier are then applied to the
total. With `--multiply`, there is no modifier, and the total is multiplied last.

For example, this rerolls 1s, counts anything below 3 as 3, keeps the best three dice, and adds a d4:

```text
dice 4d6+2 --reroll 1 --min 3 --keep-highest 3 --add 1d4
```

```text
Total: 18
  Main: d6 [2, raised to 3, dropped] d6 [3] d6 [6] d6 [1, rerolled to 6]
  Added: d4 [1]
  Modifier: +2
```

1. The last die showed 1, so it was rerolled and became 6.
2. The first die showed 2, so it was raised to 3.
3. The first two dice then both counted as 3, and one had to be dropped. The tie was settled by the number
   each die showed, so the 2 was dropped.
4. The total is 3 + 6 + 6, plus 1 from the d4, plus 2 from the modifier, which makes 18.

### Ties

When dice are tied for being kept, the number each die showed before `--min` decides. The higher is kept for
`--keep-highest` and advantage, and the lower for `--keep-lowest` and disadvantage. If that is also a tie, the
die rolled first is kept.

### Natural 20 and natural 1

The total is marked `(natural 20)` or `(natural 1)` when exactly one main d20 is kept and it shows that number.

- A reroll counts, so a 1 that is rerolled to 13 is not a natural 1.
- `--min` does not count, so a 1 that is raised to 10 is still a natural 1.
- A d20 from `--add` or `--subtract` never counts.

## Text output

```text
dice 1d20+5 --advantage --add 1d4 --label 'Goblin attack'
```

```text
Goblin attack
Total: 28 (natural 20)
  Main: d20 [8, dropped] d20 [20]
  Added: d4 [3]
  Modifier: +5
```

| Line | When it appears | Meaning |
|------|-----------------|---------|
| `Goblin attack` | With `--label` | The label, once at the top |
| `Roll 1 of 2` | With `--times 2` or more | Which result this is |
| `Total` | Always | The result, and whether it was a natural 20 or natural 1 |
| `Main` | Always | The dice you asked for, in the order rolled |
| `Added` | With `--add` | Bonus dice that were added |
| `Subtracted` | With `--subtract` | Bonus dice that were subtracted |
| `Modifier` | Always | The number added or subtracted, or `+0` |
| `Multiplier` | With `--multiply` | What the dice were multiplied by, such as `x10` |

Each die is shown as its size, then its history in brackets:

| Example | Meaning |
|---------|---------|
| `d6 [4]` | A d6 showed 4 |
| `d6 [1, rerolled to 5]` | It showed 1, and was rerolled once to 5 |
| `d6 [2, raised to 3]` | It showed 2, and counts as 3 because of `--min` |
| `d6 [2, dropped]` | It showed 2, and is not in the total |

One die can have more than one of these, such as `d6 [1, rerolled to 2, raised to 3, dropped]`.

### Labels

Inside single quotes, a shell does not treat any character as special except the single quote itself.

| Case | Bash | PowerShell |
|------|------|------------|
| An apostrophe, as in *Thief's attack* | `'Thief'\''s attack'` | `'Thief''s attack'` |
| A label that starts with a hyphen | `--label='-5 penalty'` | `--label='-5 penalty'` |

On Windows, PowerShell has two limits:

- **Windows PowerShell 5.1**, the version that comes with Windows, removes double quotes inside a label. Newer
  versions do not.
- **Any version** may garble accented letters when it captures the output of `dice`, such as in a variable or a
  file. To fix this, run this first:

  ```powershell
  [Console]::OutputEncoding = [Text.Encoding]::UTF8
  ```

  JSON output is not affected.

## JSON output

With `--json`, the output is one line that holds a list, with one object for each result. It is a list even
when there is only one result. Every field is always present.

This is the example from [`--json`](#--json), spread out for reading:

```json
[
  {
    "label": null,
    "total": 15,
    "modifier": 2,
    "multiplier": 1,
    "natural": null,
    "main": [
      {
        "sides": 20,
        "original": 1,
        "face": 13,
        "final": 13,
        "rerolled": true,
        "raised": false,
        "dropped": false
      }
    ],
    "added": [],
    "subtracted": []
  }
]
```

Each result has these fields:

| Field | Value | Meaning |
|-------|-------|---------|
| `label` | Text or `null` | The label, or `null` if none was given |
| `total` | Number | The result of the roll |
| `modifier` | Number | The modifier, or 0 |
| `multiplier` | Number | The multiplier, or 1 |
| `natural` | `20`, `1`, or `null` | Whether it was a natural 20, a natural 1, or neither |
| `main` | List of dice | The dice you asked for, in the order rolled, including dropped dice |
| `added` | List of dice | Dice from `--add`, or an empty list |
| `subtracted` | List of dice | Dice from `--subtract`, as positive numbers, or an empty list |

Each die has these fields:

| Field | Value | Meaning |
|-------|-------|---------|
| `sides` | Number | The number of sides |
| `original` | Number | The number it first showed |
| `face` | Number | The number it showed after any reroll |
| `final` | Number | The number that counts, after any minimum |
| `rerolled` | `true` or `false` | Whether it was rerolled |
| `raised` | `true` or `false` | Whether the minimum raised it |
| `dropped` | `true` or `false` | Whether it was left out of the total |

Accented letters and some symbols in labels are written as codes such as `\u00E9`. Programs that read JSON turn
them back into the original text.

## Errors

If something is wrong with a command, nothing is rolled, and a message explains the problem:

```text
dice 2d20 --advantage
```

```text
Advantage and disadvantage need a single d20. Use 1d20; the second die is rolled automatically.
```

Results go to standard output, and error messages to standard error. Messages are plain text, even with
`--json`. Scripts can check the exit code:

| Exit code | Meaning |
|-----------|---------|
| 0 | Success |
| 1 | An unexpected failure |
| 2 | Something was wrong with the command |

These combinations are rejected:

| Combination | What to do instead |
|-------------|--------------------|
| `--advantage` with `--disadvantage` | They cancel out, so make a plain roll |
| `--advantage` or `--disadvantage` with anything other than a single d20 | Use `1d20`, with any modifier |
| `--advantage` or `--disadvantage` with a keep option | Leave out the keep option |
| `--advantage` or `--disadvantage` with a `--reroll-limit` above 1 | Leave out the limit, or use 1 |
| `--keep-highest` with `--keep-lowest` | Choose one |
| `--reroll-limit` without `--reroll` | Add `--reroll` |
| `--include-added` without `--reroll` or `--min` | Add one of them, or leave out `--include-added` |
| `--include-added` without `--add` | Leave out `--include-added` |
| `--include-added` with `--advantage` or `--disadvantage` | Roll the added dice separately |
| `--multiply` with a modifier | Leave out the modifier, and [apply it yourself](#--multiply-n) |

## Common rolls

Change the modifiers and dice to match your game.

| Roll | Command |
|------|---------|
| A d20 with a modifier | `dice 1d20+5` |
| With advantage | `dice 1d20+5 --advantage` |
| With disadvantage | `dice 1d20+5 --disadvantage` |
| With a bonus die | `dice 1d20+5 --add 1d4` |
| With a penalty die | `dice 1d20+3 --subtract 1d4` |
| With advantage and a bonus die | `dice 1d20+5 --advantage --add 1d4` |
| Rerolling a 1 | `dice 1d20+2 --reroll 1` |
| Weapon damage | `dice 1d8+4` |
| The same damage on a critical hit that doubles the dice | `dice 2d8+4` |
| Damage with extra dice of another size | `dice 1d8+4 --add 2d6` |
| Damage, counting any 1 or 2 as a 3 | `dice 2d6+3 --min 3` |
| The same, with an extra 1d8 that follows the same rule | `dice 2d6+3 --add 1d8 --min 3 --include-added` |
| Damage, rerolling up to three dice that show 1 or 2 | `dice 8d6 --reroll 2 --reroll-limit 3` |
| The same, with dice of two sizes | `dice 2d10 --add 4d6 --reroll 2 --reroll-limit 3 --include-added` |
| The best three of four dice, six times | `dice 4d6 --keep-highest 3 --times 6` |
| A distance of 6d6 x 10 feet | `dice 6d6 --multiply 10` |

There is no option for critical hits. Double the number of dice instead, and leave the modifier as it is. Do not
use `--multiply`, which doubles what the dice show rather than rolling more of them.

`dice` does not compare a total with a target, or halve damage. Do that with the total.

## Use with an AI agent

The `dice` agent skill is a set of instructions that teach an AI agent how to run `dice`. It works in any folder,
such as the one that holds your campaign.

### Add the skill by itself

The skill is the [`skills/dice`](https://github.com/tjh90/roll-model/tree/main/skills/dice) folder of the
repository. Add it with any skill installer, or copy the folder to the place where your agent looks for skills. You
need only `dice`: the repository's other skills are for developing this project.

You do not need to install `dice` first. If the agent cannot find it, the skill tells it to download `dice` to
`~/.local/bin`. Your agent's own settings decide whether it asks you first.

### Add the skill from a download

The `dice` download has the same skill in its `skills/dice` folder. First put `dice` on your `PATH`, as described
under [Install](#install).

For Claude Code, copy the skill from the `dice-<version>` folder to your personal skills. In PowerShell:

```powershell
New-Item -ItemType Directory -Force ~/.claude/skills
Copy-Item -Recurse -Force skills/dice ~/.claude/skills/
```

In Bash:

```bash
mkdir -p ~/.claude/skills
cp -r skills/dice ~/.claude/skills/
```

Restart Claude Code if it was open when you changed your `PATH`. Then ask for a roll in your own words, such as
"roll a goblin's attack with advantage, +4 to hit".

To use the skill in one campaign only, copy it to `.claude/skills` in that campaign's folder instead. When you
install a new version of `dice`, copy its skill again.

### Other agents

The skill follows the open [Agent Skills](https://agentskills.io) format, so other agents that support it can
use the same folder. This has not been tested.
