# Implementation Plan: Reroll and Minimum for Added Dice

**Branch**: `claude/added-dice-reroll-min-9ca7c8` | **Date**: 2026-12-28 | **Spec**: [spec.md](./spec.md)

## Summary

Add one yes-or-no setting to the roll request in the core, beside the added dice. When it is on, the reroll and
minimum rules treat main and added dice as one pool. The CLI offers it as `--include-added`, and the desktop app as
a checkbox with the bonus dice. The output formats need no change. See [research.md](./research.md) for the
reasoning.

## Technical Context

**Language/Version**: C# on .NET 11 (SDK 11.0.101)

**Primary Dependencies**: None added. The CLI uses System.CommandLine, and the desktop app uses Avalonia and
CommunityToolkit.Mvvm, as now.

**Storage**: N/A

**Testing**: xUnit.net v3 with scripted dice, and Avalonia.Headless for the screen. CI also runs the documented
examples in PowerShell and Bash.

**Target Platform**: Windows x64 and Linux x64

**Project Type**: Shared library with a command-line program and a desktop app

**Performance Goals**: Unchanged: a result within half a second. The largest pool is 1,100 dice for each
repetition.

**Constraints**: Requests that are valid today give the same output for the same dice, and draw random values in
the same order. Edits to files that other work also changes stay small.

**Scale/Scope**: One request setting, one CLI option, one checkbox, and three new validation messages

## Constitution Check

*Checked before research and again after design, against version 2.1.0. All gates pass.*

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | The core holds the rules, the validation, and the messages. Each front end only passes on the choice. |
| II. Windows and Linux Parity | Pass | No platform-specific code. CI runs the new examples in both shells on both platforms. |
| III. Tests Ship with Behaviour | Pass | Scripted dice cover each acceptance scenario. The existing rule tests keep their dice and expected results, to show that nothing else changed. |
| IV. Automated Quality Gates | Pass | The existing gates apply unchanged. |
| V. Simplicity and Existing Tooling First | Pass | One code path covers both cases. One small record is added, and no project or dependency. |
| VI. Privacy and Security by Default | Pass | The new input is a yes-or-no value, checked before rolling. The limits on dice still apply. |

| Constraint | Status | How the design complies |
|------------|--------|-------------------------|
| Core runs in a browser | Pass | No new platform APIs |
| Spec Kit sequence and Conventional Commits | Pass | Followed |
| `dice` help, README, and skill updated together | Pass | All three are part of this change. |
| Changelog entry | Pass | Added under `[Unreleased]` |

## Project Structure

### Documentation (this feature)

```text
specs/006-added-dice-rules/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── include-added.md
├── checklists/
│   └── requirements.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
.github/workflows/ci.yml                     # Changed: next version is 2.1.0
CHANGELOG.md                                 # Changed: new entry under [Unreleased]
README.md                                    # Changed: introduction no longer names one game
skills/dice/SKILL.md                         # Changed: the option, rules, and examples
src/
├── RollModel.Core/
│   ├── AddedDice.cs                         # New: the added groups, and whether the rules include them
│   ├── RollRequest.cs                       # Changed: holds AddedDice instead of a list
│   ├── Reroll.cs                            # Changed: comments only
│   ├── RollValidator.cs                     # Changed: new checks, and values checked against the smallest die
│   └── DiceRoller.cs                        # Changed: one pool of dice for reroll and minimum
├── RollModel.Cli/
│   ├── DiceCommand.cs                       # Changed: new option and help text
│   └── README.md                            # Changed: the guide
└── RollModel.Desktop/
    ├── ViewModels/RollForm.cs               # Changed: the choice, and when it is offered
    ├── ViewModels/RollDescription.cs        # Changed: names the option when it is on
    ├── Views/RollFormView.axaml             # Changed: a checkbox with the bonus dice
    └── Views/Styles.axaml                   # Changed: explanations wrap, because the new one is long
tests/
├── RollModel.Tests/
│   ├── Core/IncludeAddedTests.cs            # New: rules and validation
│   ├── Cli/RuleOptionTests.cs               # Changed: output, and repeating the option
│   ├── Cli/JsonOutputTests.cs               # Changed: JSON for an added die that was changed
│   └── Desktop/
│       ├── RollFormTests.cs                 # Changed
│       ├── RollSessionTests.cs              # Changed: Roll again
│       ├── RuleScreenTests.cs               # Changed
│       ├── WindowTests.cs                   # Changed: explanations are not cut off
│       └── ParityTests.cs                   # Changed: the app's choices for the new examples
└── smoke/examples.txt                       # Changed: two new examples
specs/001-dice-roller-cli/
├── contracts/cli.md                         # Changed: the new option
├── contracts/core-api.md                    # Changed: order of random values, and messages
├── data-model.md                            # Changed: the request, and what bonus dice can hold
└── quickstart.md                            # Changed: the table of documented examples
specs/003-desktop-ui/
├── contracts/ui.md                          # Changed: the checkbox
└── data-model.md                            # Changed: the form
```

**Structure Decision**: No project is added. The core tests go in a new file, because the existing rule tests
are likely to be edited by other work.

## Design

The exact names, messages, and wording are in [contracts/include-added.md](./contracts/include-added.md), and
the data in [data-model.md](./data-model.md).

### Rolling

For each repetition, the core:

1. Rolls the main dice and, if the option is on, the added dice. These form the pool.
2. Rerolls qualifying dice in the pool, greatest expected gain first, up to the limit.
3. Raises dice in the pool to the minimum.
4. Applies the keep rule to the main dice.
5. Rolls the added dice, if they were not in the pool, and then the subtracted dice.

With the option off, the pool holds only the main dice, so the steps and the order of random values are the same
as today. For dice of one size, greatest gain first is the same as lowest first, so one rule covers both cases.

The gain is compared as `sides + 1 - 2 × face`, which is twice the expected gain. This keeps it a whole number, so
ties are exact.

### Validation

The three combinations in FR-011 are checked in the core, because a request can express them. Reroll and minimum
values are checked against the smallest die that they apply to. If that die accepts a value, every larger one
does too, and naming it gives the user the tightest limit at once.

### Desktop app

The checkbox appears among the bonus dice controls only when it could have an effect: there is an added group, and
reroll or minimum is on. While it is hidden, the option is left out of the request. This follows the way that
`Limit rerolls` works, and means that the only errors a user can meet are advantage or disadvantage, and a value
that is too high for a die.

### Documents

The help, guide, and skill all say today that the rules never affect bonus dice, and that the lowest dice are
rerolled first. Both statements are corrected wherever they appear. The contract lists the places.

## Risks

- **Other work in progress changes the same files**, mainly `DiceCommand.cs`, `RollRequest.cs`, `RollForm.cs`,
  and the documents. Each edit is a few lines beside the reroll and minimum code, and new core tests have their own
  file. Whichever feature merges second resolves any conflicts and reruns all the checks.
- **A new option needs a minor version**, so this feature raises `VERSION` in `ci.yml` from 2.0.1 to 2.1.0. Other
  work in progress may make the same change.
- **Users may turn the option on for the wrong roll**, such as Bless. It is off by default, and the app, guide, and
  skill all say when it does not apply.

## Complexity Tracking

No constitution violations to justify.
