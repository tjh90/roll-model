---
name: dice
description: >-
  Rolls dice with the `dice` command-line tool, and shows how to read the result. Covers attack rolls, saving
  throws, checks, damage, and other tabletop game rolls, with advantage, disadvantage, bonus and penalty dice,
  rerolls, minimums, keeping the highest or lowest dice, and multiplied rolls such as 6d6 x 10. Useful when a dice
  roll is needed, whether it is described in words or written in dice notation such as 2d6+3.
license: GPL-3.0
compatibility: >-
  Needs a shell and the dice program, for Windows x64 or Linux x64. macOS is not supported. Installing dice needs
  network access, but using it does not.
---

# dice

`dice` makes one kind of roll per command, applies the rules you choose as options, and prints the total and
every die behind it. Results are random and cannot be seeded. Nothing is saved between commands.

`dice` works with any game, and does not know the names of any game's rules, spells, or features. A command needs
only the dice to roll, the modifier, and what the rules do to the dice, such as "reroll a 1 once".

## Check that `dice` is available

Try these in order:

```text
dice --version
~/.local/bin/dice --version
```

Each prints a version number, such as `2.1.0`. Use the first one that works and is 2.1.0 or later. If that is the
second, start every command with `~/.local/bin/dice` instead of `dice`. If you know that `dice` is somewhere else, run
it by its full path. In PowerShell, put `&` before a path in quotes.

If `dice --help` differs from this skill, the help is right for the installed version.

### Install `dice`

If neither command works, or the version is too old, `dice` can be installed on Windows x64 and Linux x64. macOS is not
supported.

To install it, download the `dice` file for the platform from <https://github.com/tjh90/roll-model/releases/latest>. Its
name is `dice-<version>-win-x64.zip` or `dice-<version>-linux-x64.tar.gz`. Extract it, and put the program, `dice.exe` or
`dice`, in `~/.local/bin`. It needs nothing else.

If `dice` still cannot be run, tell the user why. Do not make up a result in its place.

## Command

```text
dice <dice> [options]
```

`<dice>` is one dice string, such as `1d20`, `2d6+3`, or `1d4-1`, with no spaces:

| Part | Accepted values | If left out |
|------|-----------------|-------------|
| Number of dice | 1 to 100 | 1 |
| Sides | 2 to 100 | Required |
| Modifier | -1000 to +1000 | 0 |

Dice of another size are added with `--add`.

## Options

| Option | Effect | Accepted values |
|--------|--------|-----------------|
| `--advantage` | Rolls two d20s and keeps the highest | Needs a single d20, such as `1d20+5` |
| `--disadvantage` | Rolls two d20s and keeps the lowest | Needs a single d20 |
| `--keep-highest N` | Counts only the highest N dice | 1 to the number of dice |
| `--keep-lowest N` | Counts only the lowest N dice | 1 to the number of dice |
| `--reroll N` | Rerolls each die showing N or lower, once. The new value stands. | 1 to one less than the sides |
| `--reroll-limit N` | Rerolls at most N dice, furthest below average first | 1 to 100. Needs `--reroll`. |
| `--min N` | Counts each die below N as N | 1 to the number of sides |
| `--include-added` | Applies `--reroll` and `--min` to `--add` dice as well | None. Needs `--add`, and `--reroll` or `--min`. |
| `--add DICE` | Rolls bonus dice and adds them | Such as `1d4`, with no modifier |
| `--subtract DICE` | Rolls bonus dice and subtracts them | Such as `1d4`, with no modifier |
| `--multiply N` | Multiplies the total of the dice by N | 2 to 1000. Needs a dice string with no modifier. |
| `--times N` | Makes the whole roll N times, with separate results | 1 to 100 |
| `--label TEXT` | Prints a label with the result | 1 to 200 characters on one line |
| `--json` | Prints JSON instead of text | None |
| `--help` | Describes every option | None |
| `--version` | Prints the version | Must be the only argument |

- Options can go before or after the dice string.
- `--add` and `--subtract` can be repeated, up to 10 groups in total. Any other option can be given once.

These combinations are rejected:

- `--advantage` with `--disadvantage`. They cancel out, which is a plain roll.
- `--advantage` or `--disadvantage` with anything other than a single d20, with a keep option, or with a
  `--reroll-limit` above 1.
- `--keep-highest` with `--keep-lowest`.
- `--reroll-limit` without `--reroll`.
- `--include-added` without `--add`, without either `--reroll` or `--min`, or with `--advantage` or
  `--disadvantage`.
- `--multiply` with a modifier in the dice string, even `+0`. Rules differ on whether the modifier is multiplied
  too. For 500 + 1d10 x 25, `dice 1d10 --multiply 25` gives the part before 500 is added.

## How rules combine

- The order is always reroll, then minimum, then keep, whatever order the options are in.
- These rules affect only the main dice, unless `--include-added` applies reroll and minimum to dice from `--add`
  as well. Keep rules never affect bonus dice, and nothing affects dice from `--subtract`.
- `--include-added` is for rules that cover both main and added dice, such as counting any 1 or 2 on a damage die as
  a 3. Rules that cover only the main dice, such as rerolling a 1 on a d20, do not use it, even when the roll has
  bonus dice.
- With `--include-added`, the smallest main or added die limits the values of `--reroll` and `--min`, and
  `--reroll-limit` is one limit for all of those dice.
- Of the dice showing N or lower, a limited reroll takes those with the most to gain: the die's average minus the
  number it shows. For dice of one size, that is the lowest first. Ties go in the order rolled, main dice first.
- `--multiply` applies last, to the kept main dice plus added dice minus subtracted dice. With `--times`, each
  result is multiplied separately.
- With advantage or disadvantage, `--reroll` rerolls at most one of the two dice.
- A natural 20 or natural 1 is flagged when exactly one main d20 is kept and it shows that number. A reroll
  changes what it shows, but `--min` does not.

## Common rolls

| Roll | Command |
|------|---------|
| A d20 with a modifier, such as an attack, saving throw, or check at +5 | `dice 1d20+5` |
| With advantage | `dice 1d20+5 --advantage` |
| With disadvantage | `dice 1d20+5 --disadvantage` |
| With a bonus die | `dice 1d20+5 --add 1d4` |
| With a penalty die | `dice 1d20+3 --subtract 1d4` |
| With advantage and a bonus die | `dice 1d20+5 --advantage --add 1d4` |
| Rerolling a 1 on the d20 | `dice 1d20+2 --reroll 1` |
| Rerolling a 1 on the d20, but not on the bonus die | `dice 1d20+2 --add 1d4 --reroll 1` |
| Counting a d20 roll of 9 or lower as a 10 | `dice 1d20+9 --min 10` |
| Weapon damage | `dice 1d8+4` |
| The same damage on a critical hit that doubles the dice but not the modifier | `dice 2d8+4` |
| Damage with extra dice of another size | `dice 1d8+4 --add 2d6` |
| Damage, counting any 1 or 2 as a 3 | `dice 2d6+3 --min 3` |
| The same, with an extra 1d8 that follows the same rule | `dice 2d6+3 --add 1d8 --min 3 --include-added` |
| Damage, rerolling up to three dice that show 1 or 2 | `dice 8d6 --reroll 2 --reroll-limit 3` |
| The same, with dice of two sizes | `dice 2d10 --add 4d6 --reroll 2 --reroll-limit 3 --include-added` |
| The best three of four d6, six times | `dice 4d6 --keep-highest 3 --times 6` |
| A distance of 6d6 x 10 feet | `dice 6d6 --multiply 10` |
| The same roll for four creatures | `dice 1d20+2 --times 4 --label 'Goblins'` |

## What `dice` does not do

- Compare a total with a target number
- Halve damage
- Multiply a roll that has a modifier
- Set a lowest total, such as at least 1 damage
- Double the dice for a critical hit, which is done by asking for more dice, not with `--multiply`
- Add up the results of `--times`
- Remember earlier rolls, hit points, or modifiers

## Output

### Text

```text
dice 4d6+2 --reroll 1 --min 3 --keep-highest 3 --add 1d4
```

```text
Total: 18
  Main: d6 [2, raised to 3, dropped] d6 [3] d6 [6] d6 [1, rerolled to 6]
  Added: d4 [1]
  Modifier: +2
```

- `Total` is the result. ` (natural 20)` or ` (natural 1)` follows it when flagged.
- `Main` is the dice from the dice string, in the order rolled. `Added` and `Subtracted` appear only when there
  are such dice.
- `Multiplier`, such as `Multiplier: x10`, is the last line when `--multiply` is used. `Total` already includes it.
- Each die shows the number it first rolled, then any of `rerolled to`, `raised to`, and `dropped`. The last
  number shown is the one that counts, unless the die was dropped.
- With `--label`, the label is the first line. With `--times`, each result starts with a line such as
  `Roll 1 of 6`.

### JSON

`dice 1d20+2 --reroll 1` gave this as text:

```text
Total: 15
  Main: d20 [1, rerolled to 13]
  Modifier: +2
```

With `--json`, the same roll looks like this:

```json
[{"label":null,"total":15,"modifier":2,"multiplier":1,"natural":null,"main":[{"sides":20,"original":1,"face":13,"final":13,"rerolled":true,"raised":false,"dropped":false}],"added":[],"subtracted":[]}]
```

The output is always a list with one object for each result, even without `--times`. Every field is always
present.

| Result field | Meaning |
|--------------|---------|
| `label` | The label, or `null` |
| `total` | The result |
| `modifier` | The modifier, or 0 |
| `multiplier` | The multiplier, or 1. `total` already includes it. |
| `natural` | `20`, `1`, or `null` if neither is flagged |
| `main` | The main dice, including dropped dice |
| `added`, `subtracted` | Bonus dice, as positive numbers, or empty lists |

| Die field | Meaning |
|-----------|---------|
| `sides` | The number of sides |
| `original` | The number first rolled |
| `face` | The number after any reroll |
| `final` | The number that counts, after any minimum |
| `rerolled`, `raised`, `dropped` | `true` or `false` |

## Errors

| Exit code | Meaning |
|-----------|---------|
| 0 | Success |
| 1 | An unexpected failure |
| 2 | Something was wrong with the command |

If the exit code is not 0, there is no result. Standard output is empty, and a plain text message on standard
error says what is wrong and which values are accepted. This is so even with `--json`.

## Labels

Put a label in single quotes, so that the shell passes it on as plain text. Inside double quotes, Bash and
PowerShell can run commands that are part of the text.

| Case | Bash | PowerShell |
|------|------|------------|
| An ordinary label | `--label 'Goblin attack'` | `--label 'Goblin attack'` |
| An apostrophe, as in *Thief's attack* | `--label 'Thief'\''s attack'` | `--label 'Thief''s attack'` |
| A label that starts with a hyphen | `--label='-5 penalty'` | `--label='-5 penalty'` |

On Windows:

- Windows PowerShell 5.1 removes double quotes inside a label. PowerShell 7 does not.
- Any version of PowerShell may garble accented letters when it captures text output. Running
  `[Console]::OutputEncoding = [Text.Encoding]::UTF8` first fixes this. JSON output is not affected.
