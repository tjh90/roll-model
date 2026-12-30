# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/2.0.0/), and this project
adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- The agent skill says where to download `dice` and where to put it, so you can add the skill by itself, without the
  `dice` download. Your agent's own settings decide whether it asks you before installing `dice`.

### Changed

- The agent skill for `dice` says that it needs a shell and `dice` 2.1.0 or later, and that macOS is not supported.
- The agent skill tells agents not to make up a result when `dice` cannot be run.

### Fixed

- The agent skill no longer says that downloading `dice` may need a GitHub account.

## [2.1.0] - 2026-12-28

### Added

- Apply a reroll or minimum to added dice as well as the main dice, such as counting every 1 or 2 as a 3 when the
  dice have different sizes. Use `--include-added` in `dice`, or **Apply reroll and minimum to added dice** in the
  desktop app. It is off unless you choose it, so existing rolls do not change.
- Multiply a roll, such as a distance of 6d6 x 10 feet, with `dice 6d6 --multiply 10` or the desktop app's
  **Multiply** rule. A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is
  multiplied too.
- JSON results have a `multiplier` field, which is 1 when a roll is not multiplied.

### Changed

- The help, guide, and agent skill for `dice`, and the explanations in the desktop app, now describe rolls by what a
  rule does. None of them depends on knowing one game.
- Building from source now uses the Release configuration by default. To use Debug instead, add `-c Debug`.

## [2.0.0] - 2026-12-25

This is a major version because the desktop app is a large addition. Nothing in the `dice` command has
changed in a breaking way.

### Added

- A desktop app for Windows and Linux, as a separate download. It can make every roll that `dice` can, lists
  your results, and copies them as text or JSON.
- A [guide to `dice`](https://github.com/tjh90/roll-model/blob/main/src/RollModel.Cli/README.md) that explains
  every option, with examples and their output. It is included in the `dice` download.
- An agent skill that teaches AI agents how to run `dice`. It is included in the `dice` download, and the guide
  explains how to add it to Claude Code.

### Changed

- The `dice` download now holds a `dice-<version>` folder, with the program inside it. If a script extracts the
  download, update the path that it uses.

## [1.0.0] - 2026-12-24

### Added

- Roll dice from the command line on Windows and Linux, such as `dice 1d20+5`.
- Roll a d20 with `--advantage` or `--disadvantage`.
- Add or subtract bonus dice with `--add` and `--subtract`.
- Keep only some of the dice with `--keep-highest` or `--keep-lowest`.
- Reroll low dice once with `--reroll`, and limit how many with `--reroll-limit`.
- Raise low dice to a minimum with `--min`.
- Repeat a roll with `--times`, and name it with `--label`.
- See every die behind a total, and whether a d20 was a natural 20 or natural 1.
- Get results as JSON with `--json`, for scripts and AI agents.

[Unreleased]: https://github.com/tjh90/roll-model/compare/v2.1.0...HEAD
[2.1.0]: https://github.com/tjh90/roll-model/releases/tag/v2.1.0
[2.0.0]: https://github.com/tjh90/roll-model/releases/tag/v2.0.0
[1.0.0]: https://github.com/tjh90/roll-model/releases/tag/v1.0.0
