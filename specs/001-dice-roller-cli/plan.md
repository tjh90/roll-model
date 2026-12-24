# Implementation Plan: Dice Roller Core and CLI

**Branch**: `claude/speckit-constitution-a1ed72` | **Date**: 2026-12-24 | **Spec**:
[spec.md](./spec.md)

## Summary

Build a C# library holding every dice rule, and a thin command-line program named `dice` that turns
options into a roll request and prints the result as text or JSON. The library works in a browser,
so that the later Blazor UI can reuse it. The program ships as one small native executable per
platform. See [research.md](./research.md) for the reasoning behind each choice.

## Technical Context

**Language/Version**: C# on .NET 11 (SDK 11.0.101)

**Primary Dependencies**: System.CommandLine 3.0.1 (MIT), in the CLI only. The core has none.

**Storage**: N/A

**Testing**: xUnit.net v3 4.0.4 (Apache-2.0) on Microsoft.Testing.Platform; not distributed

**Target Platform**: Windows x64 and Linux x64; the core must also run in browser WebAssembly

**Project Type**: Library and command-line program

**Performance Goals**: Any single roll completes within 500 ms, including startup (SC-003)

**Constraints**: Works offline, stores nothing, and gives the same results in PowerShell and Bash

**Scale/Scope**: A few users; at most 100 repetitions of 1,100 dice per command

## Constitution Check

*Checked before research and again after design. All gates pass.*

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | The core parses dice strings, validates, rolls, and totals. The CLI handles only options and printing. |
| II. Windows and Linux Parity | Pass | CI builds, tests, and publishes on both, and runs the documented examples in PowerShell and Bash on each. |
| III. Tests Ship with Behaviour | Pass | Tests supply scripted dice faces. Every acceptance scenario becomes a test. |
| IV. Automated Quality Gates | Pass | Warnings, analysers, and `dotnet format` fail the build, using the same commands locally and in CI. |
| V. Simplicity and Existing Tooling First | Pass | Three projects and one shipped dependency. No bespoke tooling. |
| VI. Privacy and Security by Default | Pass | Nothing is stored or sent. Input is limited before rolling, and packages are audited. |

| Constraint | Status | How the design complies |
|------------|--------|-------------------------|
| C#, .NET 11, pinned SDK | Pass | `global.json` and `Directory.Build.props` |
| Core runs in a browser | Pass | The build fails if the core uses an API that browsers do not support. |
| Nullable and warnings as errors everywhere | Pass | Set once in `Directory.Build.props`, including for tests |
| Central versions and lock files | Pass | `Directory.Packages.props` and committed `packages.lock.json` files |
| GPL-3.0 compatible licences | Pass | .NET and System.CommandLine are MIT, and xUnit.net is Apache-2.0. |
| Latest stable releases | Pass | Versions checked on NuGet on 2026-12-24 |

## Project Structure

### Documentation (this feature)

```text
specs/001-dice-roller-cli/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   ├── cli.md
│   └── core-api.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
.github/workflows/ci.yml
.editorconfig
.gitattributes               # LF line endings on every platform
.gitignore
Directory.Build.props        # Shared compiler and quality settings
Directory.Packages.props     # All package versions
global.json                  # SDK version and test runner
README.md
RollModel.slnx
src/
├── RollModel.Core/          # All dice rules; no dependencies
└── RollModel.Cli/           # Options, text, and JSON; builds the `dice` executable
tests/
├── RollModel.Tests/
│   ├── Core/                # Rules, validation, and fairness
│   └── Cli/                 # Options, output, and exit codes
└── smoke/
    └── examples.txt         # Documented commands, run in both shells by CI
```

**Structure Decision**: The core and CLI are separate projects because the future UI needs the core
without the CLI. One test project covers both, as splitting it would add nothing yet.

## Design

### Request flow

1. The CLI parses its options and rejects malformed or conflicting ones, such as `--advantage` with
   `--disadvantage`.
2. It passes a `RollRequest`, with dice strings unparsed, to `DiceRoller`.
3. The core parses and validates the whole request, and rejects it before rolling if it is invalid.
4. The core rolls each repetition and returns the results.
5. The CLI prints only once every result is ready, so a failure leaves standard output empty.

### Rolling one repetition

1. Roll the main dice in order. Advantage and disadvantage roll two d20s.
2. Pick the dice to reroll: those at or below the reroll value, lowest first, then earliest, up to
   the cap. The cap is 1 for advantage and disadvantage.
3. Raise any die below the minimum.
4. Keep dice by face and then by roll order. Raising to a minimum never changes the order of two
   faces, so this gives the same result as comparing final values with the specified tie-break.
5. Roll added bonus dice, then subtracted ones.
6. Work out the total and any natural 20 or natural 1.

### Continuous integration

Every pull request runs on `windows-latest` and `ubuntu-latest`: locked restore with vulnerability
audit, format check, Release build, tests, native publish, and the smoke examples in both shells.
The same commands are listed in [quickstart.md](./quickstart.md).

GitHub only blocks a merge on failure once these checks are marked as required in the repository
settings, which the maintainer must do after the first run.

## Complexity Tracking

No constitution violations to justify.
