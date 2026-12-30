# Contract: Guide, Skill, and CLI Downloads

What each document must contain, and where users find it. The facts about `dice` come from the [CLI
contract](../../001-dice-roller-cli/contracts/cli.md) and its [specification](../../001-dice-roller-cli/spec.md).

## CLI downloads

```text
dice-<version>/
├── dice.exe, or dice on Linux
├── README.md
└── skills/
    └── dice/
        └── SKILL.md
```

- The archives keep their names: `dice-<version>-win-x64.zip` and `dice-<version>-linux-x64.tar.gz`.
- Each archive holds only this folder. `dice` is marked as executable on Linux.
- Debug symbols are not included.

The [release contract](../../002-versioned-releases/contracts/release.md) is updated to match.

## Rules for both documents

- Links lead only to a heading in the same document or to a full web address.
- A `dice` command that can be copied is on one line, starts with `dice`, and has no prompt before it. Its output
  goes in a separate code block.
- Example output is copied from a real run.
- Labels in examples use single quotes.
- Rolls are described by what a rule does. No game is named, nor the spells, features, or mechanics of one game.
- Examples work in PowerShell and Bash. Where that is not possible, each has its own block.

## Guide: `src/RollModel.Cli/README.md`

Sections, in this order:

| Section | Contents | Requirements |
|---------|----------|--------------|
| Introduction and contents | What `dice` is, and links to every section and option | SC-006 |
| Install | Download, extract, run, and add to the `PATH`, on Windows and Linux | FR-002, FR-028 |
| Your first roll | `dice 1d20+5`, what each line of output means, and that results are random | FR-002, FR-006 |
| Dice strings | Count, sides, and modifier, with what can be left out and the limits | FR-003 |
| Options | One entry for each of the 14 options | FR-004 |
| How rules combine | Order, bonus dice, natural 20 and 1, and a worked example | FR-005 |
| Text output | Every line and mark | FR-006 |
| JSON output | Every field, with an example, and that it is always a list | FR-007 |
| Errors | Exit codes, where messages appear, a rejected command, and rejected combinations | FR-008 |
| Common rolls | Roll and command | FR-009 |
| Use with an AI agent | Adding the skill by itself or from a download, with steps for Claude Code, and a note about other agents | FR-012 |

Each option's entry has these parts, in this order:

1. The option and its value, as the heading
2. What it does
3. Accepted values, whether it can be repeated, and what it needs or conflicts with
4. An example command
5. Example output

`--help` shows a short extract instead of its full output.

"Text output" also covers accented labels in PowerShell, and double quotes in labels in Windows PowerShell
5.1.

## Skill: `skills/dice/SKILL.md`

The file starts with these fields and no others:

```yaml
---
name: dice
description: >-
  Rolls dice with the `dice` command-line tool, and shows how to read the result. Covers attack rolls, saving
  throws, checks, damage, and other tabletop game rolls, with advantage, disadvantage, bonus and penalty dice,
  rerolls, minimums, and keeping the highest or lowest dice. Useful when a dice roll is needed, whether it is
  described in words or written in dice notation such as 2d6+3.
license: GPL-3.0
compatibility: >-
  Needs a shell and the dice program, for Windows x64 or Linux x64. macOS is not supported. Installing dice needs
  network access, but using it does not.
---
```

The wording of the description can be adjusted if the trials in the [quickstart](../quickstart.md) show that
agents miss it.

| Section | Contents | Requirements |
|---------|----------|--------------|
| Check that `dice` is available | The section in the [standalone skill contract](../../007-standalone-skill/contracts/standalone-skill.md): how to find `dice`, the oldest version that works, how to install it, and what to do if it cannot be run | FR-014, FR-018, FR-019 |
| Command | Its form, and the parts and limits of a dice string | FR-014, FR-015 |
| Options | A table of every option with its accepted values, and the rejected combinations | FR-015 |
| How rules combine | Order, bonus dice, and natural 20 and 1 | FR-015 |
| Common rolls | Roll and command | FR-016 |
| What `dice` does not do | Such as halving damage, comparing with a target, or a critical hit option | FR-016 |
| Output | A text and a JSON example of the same roll, with every mark and field | FR-017 |
| Errors | Exit codes, and that the message says what to change | FR-014 |
| Labels | Quoting in Bash and PowerShell, and labels that start with a hyphen | FR-020 |

The skill also:

- has fewer than 500 lines and 5,000 tokens;
- says that `dice --help` is correct for the installed version if the two differ;
- says that it needs the dice and what the rules do to them, not the names of a game's rules;
- does not say when to roll, whether to accept, change, or repeat a result, or what to tell players, except when
  `dice` cannot be run;
- contains none of the text that Claude Code replaces or runs: `$ARGUMENTS`, `$` followed by a digit, or an
  exclamation mark followed by a backtick.

## Root README

- Keeps one `dice` example with its output, and minimal install steps that match the new folder.
- Links to the guide for everything else, and to the skill.
- Has no table of options or of example commands.
- Keeps its sections on the desktop app, building, and releasing.
