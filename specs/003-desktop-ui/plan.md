# Implementation Plan: Desktop UI

**Branch**: `claude/speckit-cli-ui-78ada4` | **Date**: 2026-12-25 | **Spec**: [spec.md](./spec.md)

## Summary

Build a native desktop app named `roll-model` with Avalonia, using the existing dice core. The same code
runs on Windows and Ubuntu, without a browser or JavaScript. It ships as a portable download in the same
release as the CLI. The maintainer chose Avalonia over Blazor after both were prototyped on both
platforms. See [research.md](./research.md) for the evidence.

## Technical Context

**Language/Version**: C# on .NET 11 (SDK 11.0.101)

**Primary Dependencies**: Avalonia 12.2.2, SkiaSharp 4.159.0, and CommunityToolkit.Mvvm 8.4.2 (all MIT)

**Storage**: None. Results are held in memory until the app closes.

**Testing**: xUnit.net v3 with Avalonia.Headless 12.2.2 on both platforms; FlaUI 5.0.0 on
Windows; a keyboard-driven script on a virtual display on Linux

**Target Platform**: Windows 11 x64 and Ubuntu 26.04 LTS desktop x64

**Project Type**: Desktop app

**Performance Goals**: Ready within 5 seconds (SC-005), and results within half a second for up to 20
dice (SC-004)

**Constraints**: Works offline, opens no ports, writes no rolls to disk, and needs no installer

**Scale/Scope**: One window, up to 100 listed rolls, and up to 110,000 dice in one roll

## Constitution Check

*Checked before research and again after design, against version 2.0.0. All gates pass.*

Version 1.2.0 required Blazor for the UI. The amendment to 2.0.0 is part of this change, and needs the
maintainer's approval in the same pull request. No migration is needed, because no UI code existed.

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | The core validates and rolls. The UI checks only that number fields are filled in. The text and JSON formats move to the core so that both front ends share them. |
| II. Windows and Linux Parity | Pass | One codebase. CI tests the screens and opens the published app on both. |
| III. Tests Ship with Behaviour | Pass | Headless tests cover the acceptance scenarios with scripted dice. |
| IV. Automated Quality Gates | Pass | The new projects inherit the shared settings, and every check can be run locally. |
| V. Simplicity and Existing Tooling First | Pass | One app project, using standard controls. The extra test project is justified below. |
| VI. Privacy and Security by Default | Pass | Nothing is stored or sent. Avalonia's build telemetry is turned off for every build, in three independent ways. |

| Constraint | Status | How the design complies |
|------------|--------|-------------------------|
| Desktop UI built with Avalonia's own controls | Pass | No embedded browser |
| Core runs in a browser | Pass | The moved formatters use no unsupported APIs, and the build checks this. |
| Pinned and central versions | Pass | New packages go in `Directory.Packages.props`. |
| Latest stable releases | Pass | Versions checked on NuGet on 2026-12-25 |
| GPL-3.0 compatible licences | Pass | Every package is MIT, or BSD 3-Clause for ANGLE. The app uses SkiaSharp 4, because version 3 includes Adobe code whose compatibility is unclear. See [research.md](research.md#10-licences). |

## Project Structure

### Documentation (this feature)

```text
specs/003-desktop-ui/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── ui.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
.github/workflows/ci.yml          # Changed: publish, test, and release the app; telemetry opt-out
.specify/memory/constitution.md   # Changed: version 2.0.0
CHANGELOG.md                      # Changed
Directory.Build.targets           # New: turns off Avalonia's build telemetry
Directory.Packages.props          # Changed: new packages
README.md                         # Changed: download, open, and test the app; build telemetry
RollModel.slnx                    # Changed: new projects
specs/002-versioned-releases/
└── contracts/release.md          # Changed: new downloads
src/
├── RollModel.Core/               # Changed: gains TextOutput and JsonOutput
├── RollModel.Cli/                # Changed: uses them from the core
└── RollModel.Desktop/            # New: builds `roll-model`, with third-party licence notices
    ├── ViewModels/               # The form, the session, and each result
    └── Views/                    # The window and its parts, in XAML
tests/
├── RollModel.Tests/
│   └── Desktop/                  # New: view model and headless screen tests
├── RollModel.Desktop.Tests/      # New: tests of the published app on Windows
└── smoke/
    └── desktop.sh                # New: test of the published app on Linux
```

**Structure Decision**: One project holds the whole app. Its view models do not use Avalonia types, but
nothing else needs them yet, so they are not split out.

## Design

The controls and their behaviour are in [contracts/ui.md](./contracts/ui.md), and the state behind them
in [data-model.md](./data-model.md).

### Appearance

The maintainer chose the "Dice first" layout from three working mock-ups. It uses standard Avalonia controls
with the Fluent theme:

- The accent colour is set once for the light theme and once for the dark theme, in `App.axaml`, as the
  Fluent theme's `Accent`. Views refer to theme resources and never name a colour, so changing the accent
  means editing that one place. Natural 20, natural 1, and error colours are named there too.
- The accent is blue: `#1f5fbf` in the light theme and `#628fd2` in the dark theme. Text on the accent, such as
  on the Roll button, is white in the light theme and `#141416` in the dark theme, so that it stays readable.
- The `Dark mode` switch sets the window's `RequestedThemeVariant`. It is not saved, so the app writes no
  files.

### Rolling

1. The form checks that every needed number is filled in, then builds a `RollRequest`.
2. The core validates and rolls. Its message is shown unchanged if it rejects the request.
3. The result joins the top of the list, together with its request.
4. **Roll again** passes a listed request straight to step 2.

Rolling happens in one step on the UI thread, so quick presses are handled in order and cannot mix.

### Starting

If the window cannot open, `Program` catches the failure and says what is missing, as described in the UI
contract. The likeliest cause is moving the executable away from the libraries beside it.

### Large results

In results of over 1,000 dice, each repetition's dice are created only when the user opens them. Totals
are always visible.

### Build telemetry

`Directory.Build.targets` sets Avalonia's documented opt-out variable at the start of each project's build,
and replaces its telemetry target with an empty one. CI also sets the variable directly. This must be in
place before any project refers to Avalonia. See [research.md](./research.md#2-build-telemetry).

The README tells anyone building the project what Avalonia sends by default and how this repository stops
it. It says which parts are our own workarounds, what their limits are, and how to check them.

### Continuous integration and releases

The existing build job gains these steps on each platform:

1. Publish the app with the same version as the CLI.
2. Open the published app and test it: `RollModel.Desktop.Tests` on Windows, and `desktop.sh` on Linux.
3. For a release, keep the app and package it beside the CLI, with the licences it must carry.

The app ships in version 2.0.0. The maintainer chose a major version to mark the addition of a second
component, although nothing in the CLI breaks, and the changelog says so. `VERSION` in `ci.yml` must rise from
1.0.0, which is already released, before any CI run can pass.

The tests of the published app are in the solution, so formatting and analysis cover them. A plain
`dotnet test` would also run them and fail without a published app, so CI and the README change to name
the main test project.

## Risks

- **Opening the app from Ubuntu's Files app is untested**. CI opens it on Ubuntu from a command. The README says
  so and gives both ways, and the quickstart has a manual check.
- **Avalonia 12 is built for SkiaSharp 3**, but the app uses version 4. An update to either could stop them
  working together. CI opens the published app on both platforms, so it should notice.
- **An Avalonia update could undo part of the telemetry opt-out** by renaming its build target. The
  documented variable would still apply. The quickstart has a check to run after updating Avalonia. CI does not
  run it, because telemetry would return only if the variable also stopped working.
- **Memory**: 100 of the largest possible rolls could use around 500 MB. Ordinary rolls use very little,
  so no extra limit is added.

## Complexity Tracking

No principle is violated. These additions go beyond the simplest design, so Principle V requires a
reason:

| Addition | Why Needed | Simpler Alternative Rejected Because |
|----------|------------|--------------------------------------|
| Separate `RollModel.Desktop.Tests` project | These tests need Windows and a published app | In the main test project, they would stop it building for Linux and fail without publishing first |
| Different published-app tests for each platform | FlaUI works only on Windows | Testing the published app only on Windows would break Principle II |
