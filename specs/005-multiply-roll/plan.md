# Implementation Plan: Multiply a Roll

**Branch**: `claude/multiply-roll-option-ff9101` | **Date**: 2026-12-28 | **Spec**: [spec.md](./spec.md)

## Summary

Add an optional multiplier, from 2 to 1000, to the shared core, and offer it as `--multiply N` in the CLI and as an
extra rule in the desktop app. The core multiplies the dice subtotal and rejects a multiplier with any written
modifier. It also formats the new text line and JSON field, so both programs show the same thing. The changes
follow existing patterns and mostly add lines. See [research.md](./research.md) for the choices made.

## Technical Context

**Language/Version**: C# on .NET 11 (SDK 11.0.101)

**Primary Dependencies**: System.CommandLine 3.0.1, Avalonia 12.2.2, and CommunityToolkit.Mvvm 8.4.2. Nothing new.

**Storage**: None

**Testing**: xUnit.net v3 with scripted dice, and Avalonia.Headless for the app's screens. CI also runs every
documented example with the published CLI, in Bash and PowerShell.

**Target Platform**: Windows x64 and Linux x64

**Project Type**: Shared library, with a command-line tool and a desktop app

**Performance Goals**: No change. Results appear within half a second.

**Constraints**: Existing commands keep their exact text output. Public text does not name
games or their mechanics.

**Scale/Scope**: One new option. Totals up to 110,000,000.

## Constitution Check

*Checked before research and again after design, against version 2.2.0. All gates pass.*

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | The core validates, multiplies, and formats. The front ends only collect the number and show the result. |
| II. Windows and Linux Parity | Pass | No platform-specific code. The new example runs in both shells on both platforms in CI. |
| III. Tests Ship with Behaviour | Pass | Each acceptance scenario in Stories 1 to 3 gets a test with scripted dice, in the same pull request. |
| IV. Automated Quality Gates | Pass | The existing checks cover the new code. No suppressions are expected. |
| V. Simplicity and Existing Tooling First | Pass | No new types, projects, or packages. |
| VI. Privacy and Security by Default | Pass | The multiplier is limited before any dice are rolled. Nothing is stored or sent. |

| Workflow rule | Status | How the design complies |
|---------------|--------|-------------------------|
| Help, README, and skill change with the options and output | Pass | All three are part of this change. |
| Public text is neutral between games | Pass | Messages, help, guide, skill, changelog, and app describe what multiplying does to the dice. |
| Conflicting specifications are changed | Pass | The living contracts and data models of features 001 and 003 are updated. |
| Changelog | Pass | Entries go under `[Unreleased]`. The maintainer sets the version when releasing. |

## Project Structure

### Documentation (this feature)

```text
specs/005-multiply-roll/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── multiplier.md
├── checklists/
│   └── requirements.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

Every file below already exists, except for three new test files.

```text
CHANGELOG.md
skills/dice/SKILL.md
specs/
├── 001-dice-roller-cli/
│   ├── contracts/cli.md          # The option, the text line, and the JSON field
│   ├── contracts/core-api.md     # The two messages
│   ├── data-model.md
│   └── quickstart.md             # The new example
└── 003-desktop-ui/
    ├── contracts/ui.md           # The extra rule, and the multiplier in results
    └── data-model.md
src/
├── RollModel.Core/
│   ├── DiceString.cs             # HasModifier
│   ├── RollRequest.cs            # Multiplier
│   ├── RollValidator.cs          # Range, and no modifier
│   ├── DiceRoller.cs             # Multiplies the subtotal
│   ├── RollResult.cs             # Multiplier, which also adds the JSON field
│   └── TextOutput.cs             # Multiplier line
├── RollModel.Cli/
│   ├── DiceCommand.cs            # --multiply and the help text
│   └── README.md                 # The guide
└── RollModel.Desktop/
    ├── ViewModels/
    │   ├── RollForm.cs           # HasMultiplier and Multiplier
    │   ├── RollDescription.cs    # "multiply by 10"
    │   └── DisplayedRepetition.cs
    └── Views/
        ├── RollFormView.axaml    # Extra rule
        └── ResultsView.axaml     # Latest and earlier results
tests/
├── RollModel.Tests/              # Changed, and three new files:
│   ├── Core/MultiplierTests.cs
│   ├── Cli/MultiplyOptionTests.cs
│   └── Desktop/MultiplierScreenTests.cs
└── smoke/examples.txt            # dice 6d6 --multiply 10
```

**Structure Decision**: Keep the existing projects. `JsonOutput.cs` needs no change, because its fields come from
`RollResult`.

## Design

The option, messages, and formats are in [contracts/multiplier.md](./contracts/multiplier.md), and the fields in
[data-model.md](./data-model.md).

### Order of work

1. **Core and CLI together**: adding the field to `RollResult` changes the JSON at once, so its tests change in the
   same step.
2. **Desktop app**: needs only the core. Adding the example to `examples.txt` makes `ParityTests` fail until the app
   can make the same roll, so the example, the help, and the app's choices for it land together.
3. **Documents**: the guide, the skill, the changelog, and the earlier contracts.

### Tests

| Area | What is tested |
|------|----------------|
| Core | The worked examples in the specification, added dice that follow the reroll and minimum, separate results with repeats, a negative subtotal, natural flags, advantage, and the largest total |
| Core validation | 2 and 1000 accepted; -2, 0, 1, and 1001 rejected; `+500`, `-1`, `+0`, and `-0` rejected with a multiplier, and `+0` still accepted without one |
| CLI | Exact text and JSON, and malformed, missing, very large, and repeated values |
| App | Using, clearing, and resetting the rule; the description; the latest and earlier results; the core's message; `Roll again`; and parity with the CLI for the new example, as text and JSON |

Existing tests change only where they list every JSON field, extra rule, core message, or documented example.

### Documents

- **Guide**: an entry for the option in the contents and the options, the order of rules, the text and JSON tables,
  every JSON example, the rejected combinations, and the common rolls. The paragraph on critical hits says not to
  multiply. Rolls are described without naming a game, as the constitution requires.
- **Skill**: the same facts in its own tables. `Halve or double damage` becomes a statement that `dice`
  does not halve damage, or multiply a roll that has a modifier. The
  description mentions multiplying, so that agents recognise when to use it.
- Example output must be real or possible output with a correct total.

## Risks

- **An agent may multiply for a critical hit**, which gives a plausible wrong total. The help, guide, and skill all
  say not to, and SC-006 tests it.
- **Strict JSON readers** could reject an unknown field. The specification accepts this, and the changelog lists the
  field.
- **Working with feature 006**: a roll can use both features. The multiplier applies to whatever values the dice end
  up with, and a test covers the two together. [Research](./research.md#8-working-with-feature-006) says more.

## Complexity Tracking

No violations, and nothing beyond the simplest workable design.
