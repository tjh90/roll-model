# Tasks: Desktop UI

**Input**: Design documents from `specs/003-desktop-ui/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Tests**: Required by Principle III of the constitution.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked on its
own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files and needs no unfinished task
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md`, `research.md`, `quickstart.md`, and
  `contracts/ui.md` mean the files in `specs/003-desktop-ui/`, unless another path is given.

---

## Phase 1: Setup

**Purpose**: Turn off Avalonia's build telemetry, then add the app project

**No project may refer to an Avalonia package until T002 is complete.**

- [X] T001 In the workflow-level `env` of `.github/workflows/ci.yml`, change `VERSION` to `2.0.0`, because
  1.0.0 is already released and every run fails until it changes. Add `AVALONIA_TELEMETRY_OPTOUT: "1"`
  with a comment saying why
- [X] T002 [P] Create `Directory.Build.targets` from the snippet in research.md under "Build telemetry",
  with a comment on each target saying what it does and why. Confirm that `dotnet build` still passes
- [X] T003 [P] Add a "Build telemetry" section to `README.md`, after the build commands and before
  "Releasing". In plain language, say:
  - Avalonia's packages report anonymous details of each build by default, what they include, and that
    Avalonia says apps built with it send nothing. Link to
    [Avalonia.BuildServices](https://www.nuget.org/packages/Avalonia.BuildServices)
  - This repository turns that off with no setup, in the three ways listed in research.md under "Build
    telemetry", and why there are three
  - Only the variable is documented by Avalonia. Setting it from the build, and replacing the
    `AvaloniaStats` target, are our own workarounds, and an Avalonia update could break the second
  - `dotnet build -mt` fails unless the variable is already set, with separate commands to set it in
    PowerShell and Bash
  - Installing a free Avalonia Community licence removes the right to opt out
  - How to check that it is off, by linking to quickstart.md
- [X] T004 Add `Avalonia`, `Avalonia.Desktop`, `Avalonia.Themes.Fluent`, and `Avalonia.Headless` 12.2.2,
  `CommunityToolkit.Mvvm` 8.4.2, and `FlaUI.UIA3` 5.0.0 to `Directory.Packages.props` (depends on T002)
- [X] T005 Create `src/RollModel.Desktop/RollModel.Desktop.csproj` and add it to `RollModel.slnx`. Follow
  `src/RollModel.Cli/RollModel.Cli.csproj` for Native AOT, runtime identifiers, invariant globalization, and
  test access. Use the assembly name `roll-model`, an output type of `WinExe` so that Windows shows no
  console, and compiled bindings by default. Add `Program.cs`, `App.axaml` with the Fluent theme following
  the system's light or dark setting and the accent colours described in `specs/003-desktop-ui/plan.md` under
  "Appearance", and `Views/MainWindow.axaml` titled `Roll Model`. For now the window
  needs only a labelled `Number of dice` text field, a focused `Roll` button that rolls 1d20 with the core,
  and the total in a live region (depends on T004)
- [X] T006 Add a Bash step to `.github/workflows/ci.yml` that builds `src/RollModel.Desktop` as in
  quickstart.md under "Check that build telemetry is off". Remove `AVALONIA_TELEMETRY_OPTOUT` for this step
  only, using `env -u`, so that both build targets are tested on each platform. Fail unless the output has
  `Overriding target "AvaloniaStats"` and `Task "OptOutOfAvaloniaTelemetry"`, and fail if it has
  `Task "AvaloniaStatsTask"`. Use `if grep` for the last check, because `! grep` does not stop a Bash step.
  Run the same commands locally (depends on T001 and T005). The maintainer later chose to remove this step, so
  the check is now run by hand

**Checkpoint**: The app builds and opens, and no build sends telemetry.

---

## Phase 2: Foundational

**Purpose**: Prove the untested parts of the plan with this small app, before building on them

**No user story can begin until T007 to T012 are complete.** T013 can wait until User Story 3.

- [X] T007 Change plain `dotnet test` to `dotnet test --project tests/RollModel.Tests` in
  `.github/workflows/ci.yml`, `README.md`, and `specs/001-dice-roller-cli/quickstart.md`, keeping the other
  options (depends on T003 and T006)
- [X] T008 [P] Refer to `src/RollModel.Desktop` and `Avalonia.Headless` in
  `tests/RollModel.Tests/RollModel.Tests.csproj`. Create `tests/RollModel.Tests/Desktop/HeadlessApp.cs`,
  which runs a test in a `HeadlessUnitTestSession` with a window whose `DiceRoller` the test supplies. Add
  `tests/RollModel.Tests/Desktop/WindowTests.cs`, with a test that Enter rolls as soon as the window opens.
  Do not use `Avalonia.Headless.XUnit`, for the reason in research.md under "Testing" (depends on T005)
- [X] T009 Publish the app into `publish/desktop` in `.github/workflows/ci.yml`, after the CLI, with the
  same version properties. If Native AOT fails on Linux, use the fallback in research.md under "Packaging"
  there, and record it in that file and in `specs/003-desktop-ui/plan.md` (depends on T007)
- [X] T010 [P] Create `tests/RollModel.Desktop.Tests/RollModel.Desktop.Tests.csproj` for Windows and add it to
  `RollModel.slnx`, making sure that the solution still restores and builds on Linux. In
  `PublishedAppTests.cs`, start `publish/desktop/roll-model.exe`, wait for its window, and roll with FlaUI.
  (depends on T005)
- [X] T011 [P] Create `tests/smoke/desktop.sh`, which opens `publish/desktop/roll-model` on a virtual display
  with `xvfb-run`, waits for the window titled `Roll Model`, and presses Enter with `xdotool`. Fail if the app
  exits, writes to standard error, or does not close cleanly. T046 adds a check of the copied roll (depends on
  T005)
- [X] T012 Run T010's project on Windows and T011's script on Linux in `.github/workflows/ci.yml`, after the
  app is published, installing `xvfb`, `xdotool`, and `xclip` on Linux (depends on T009, T010, and T011)
- [X] T013 With the maintainer, build and publish the app on a full Ubuntu 26.04 desktop and open it from the
  Files app. Record in research.md under "Packaging" which way of opening it works (depends on T009). The
  maintainer decided to skip this, because no full Ubuntu desktop is available. WSL was tested instead

**Checkpoint**: Both published apps open and roll in CI.

---

## Phase 3: User Story 1 - Make a basic roll (Priority: P1) 🎯 MVP

**Goal**: Choose dice and a modifier with labelled controls, roll, and see a list of results.

**Independent Test**: Open the app, roll 1d20+5 and 8d6 without typing dice notation, and check that each
total equals the sum of the dice shown plus the modifier.

- [X] T014 [P] [US1] Create `src/RollModel.Desktop/ViewModels/RollForm.cs` with these fields, each following
  its definition in data-model.md: data-model.md `RollForm.Count`, data-model.md `RollForm.Sides`,
  data-model.md `RollForm.IsOtherDie`, and
  data-model.md `RollForm.Modifier`. Keep the text as typed and work out the number from it. Binding a text
  field straight to a number would silently keep the old value when the text is invalid. Build the
  `RollRequest`, or report the first empty field with the message in contracts/ui.md under "Errors"
- [X] T015 [P] [US1] Create `src/RollModel.Desktop/ViewModels/RollDescription.cs`, which describes a
  `RollRequest` in the words that contracts/ui.md gives for `Your roll`. The form and every result use it
- [X] T016 [US1] Create `src/RollModel.Desktop/ViewModels/DisplayedResult.cs`, following data-model.md
  `DisplayedResult.Number`, data-model.md `DisplayedResult.Request`, and data-model.md
  `DisplayedResult.Results` (depends on T015)
- [X] T017 [US1] Create `src/RollModel.Desktop/ViewModels/RollSession.cs`, following data-model.md
  `RollSession.Form`, data-model.md `RollSession.Results`, and data-model.md `RollSession.Error`. Add the
  Roll, Roll again, and Clear results actions from the table in data-model.md under "RollSession". Take the
  `DiceRoller` as a constructor argument (depends on T014 and T016)
- [X] T018 [P] [US1] Test the form and descriptions in `tests/RollModel.Tests/Desktop/RollFormTests.cs`,
  including empty, malformed, and out-of-range numbers, and notation with positive, negative, and zero
  modifiers (depends on T014 and T015)
- [X] T019 [P] [US1] Test each action in `tests/RollModel.Tests/Desktop/RollSessionTests.cs` with
  `ScriptedDice`, including the 101st result, numbering after clearing, a failed roll after a good one, and an
  unexpected failure (depends on T017)
- [X] T020 [US1] Create `src/RollModel.Desktop/Views/RollFormView.axaml` with the standard dice, other sides,
  count, modifier, summary, and Roll controls in contracts/ui.md under "Choose a roll". Give each control
  that name. Keep the error, summary, and Roll visible at the bottom while the rest scrolls. Make Enter roll
  from every field (depends on T017)
- [X] T021 [US1] Create `src/RollModel.Desktop/Views/ResultsView.axaml`, following contracts/ui.md under
  "Results" for single rolls. Cover the headings, `Latest`, totals, naturals, modifier, `Roll again`, `Clear
  results`, and the empty message. Show dice as tiles for the latest result and as text for earlier ones
  (depends on T017)
- [X] T022 [US1] Replace the temporary content of `src/RollModel.Desktop/Views/MainWindow.axaml` with both
  views, arranged as in contracts/ui.md under "Layout", with focus on Roll. Add the `Dark mode` switch, following contracts/ui.md under "Layout". Use
  only theme resources for colours in every view (depends on T020 and T021)
- [X] T023 [US1] In `tests/RollModel.Tests/Desktop/BasicRollScreenTests.cs`, test every User Story 1
  acceptance scenario in `specs/003-desktop-ui/spec.md` through the real window, using the keyboard where
  possible. Also test the control names, that the app opens in the system's theme, and that nothing needs
  sideways scrolling in a narrow window (depends on T022)
- [X] T024 [US1] Update `tests/RollModel.Desktop.Tests/PublishedAppTests.cs` and `tests/smoke/desktop.sh` for
  the real window (depends on T012 and T022)

**Checkpoint**: The app makes basic rolls on both platforms.

---

## Phase 4: User Story 2 - Apply common D&D mechanics (Priority: P1)

**Goal**: Use every rolling rule from labelled controls, and see its effect on each die.

**Independent Test**: Make each roll in the acceptance scenarios against known dice values. Check that every
die and total matches the equivalent CLI command.

- [X] T025 [P] [US2] Create `src/RollModel.Desktop/ViewModels/BonusDiceForm.cs`, following data-model.md
  `BonusDiceForm.IsSubtracted`, data-model.md `BonusDiceForm.Count`, and data-model.md
  `BonusDiceForm.Sides`. Keep the text as typed, as in T014
- [X] T026 [US2] Add these fields to `src/RollModel.Desktop/ViewModels/RollForm.cs`, each following its
  definition in data-model.md: data-model.md `RollForm.Mode`, data-model.md `RollForm.KeepRule`,
  data-model.md `RollForm.KeepCount`, data-model.md `RollForm.IsRerolling`, data-model.md
  `RollForm.RerollValue`, data-model.md `RollForm.HasRerollLimit`, data-model.md `RollForm.RerollLimit`,
  data-model.md `RollForm.HasMinimum`, data-model.md `RollForm.Minimum`, and data-model.md
  `RollForm.BonusDice`. Apply the rules in data-model.md under "Rules", and copy the bonus dice into the
  request (depends on T025)
- [X] T027 [P] [US2] Describe every rule in `src/RollModel.Desktop/ViewModels/RollDescription.cs` (depends on
  T015)
- [X] T028 [US2] Add Reset from data-model.md under "RollSession" to
  `src/RollModel.Desktop/ViewModels/RollSession.cs` (depends on T026)
- [X] T029 [US2] Extend `tests/RollModel.Tests/Desktop/RollFormTests.cs` and `RollSessionTests.cs` in the same
  folder. Cover each rule on and off, reset, and changing bonus dice after a roll. Check that every invalid
  value in `specs/001-dice-roller-cli/contracts/core-api.md` under "Validation messages" that the form can
  express gives that message and rolls nothing (depends on T027 and T028)
- [X] T030 [US2] Add the advantage and Reset controls, and the extra rule buttons and controls for bonus dice,
  keep, reroll, and minimum, to `src/RollModel.Desktop/Views/RollFormView.axaml`. Follow contracts/ui.md under
  "Choose a roll", including the sentences of explanation and where focus goes when a row is removed (depends
  on T028)
- [X] T031 [P] [US2] Show added, subtracted, rerolled, raised, and dropped dice in
  `src/RollModel.Desktop/Views/ResultsView.axaml`, in the words in contracts/ui.md under "Results" (depends
  on T021)
- [X] T032 [US2] In `tests/RollModel.Tests/Desktop/RuleScreenTests.cs`, test every User Story 2 acceptance
  scenario in `specs/003-desktop-ui/spec.md` through the real window. Also test the most and fewest bonus
  dice, focus after removing a row, and that turning a rule off removes it from the roll (depends on T030 and T031)

**Checkpoint**: Every rolling rule works. With User Story 3, this is enough for a first release.

---

## Phase 5: User Story 3 - Get and start the app (Priority: P1)

**Goal**: Download, extract, and open the app like any other, with clear help if it cannot start.

**Independent Test**: On Windows and Ubuntu machines without developer tooling, download the app, disconnect
from the network, open it from the file manager, and make a roll.

- [X] T033 [US3] In `src/RollModel.Desktop/Program.cs`, catch a failure to open the window and report it as in
  contracts/ui.md under "Starting". Name the innermost cause, and pass text to `zenity` as separate
  arguments with markup off. Check it in `tests/RollModel.Desktop.Tests/PublishedAppTests.cs` and
  `tests/smoke/desktop.sh` by running the executable alone in an empty folder, using a stand-in for `zenity`
  on Linux (depends on T024)
- [X] T034 [US3] Show the version at the bottom of `src/RollModel.Desktop/Views/MainWindow.axaml`, following
  contracts/ui.md under "Version". Check in `tests/RollModel.Desktop.Tests/PublishedAppTests.cs` that it
  matches the published CLI's `dice --version` (depends on T033)
- [X] T035 [P] [US3] Confirm the licence of every package and native library in `publish/desktop`, including
  ANGLE, and that each is compatible with GPL-3.0. Record them in
  `src/RollModel.Desktop/THIRD-PARTY-NOTICES.txt` with the notices they require. Include that file and
  `LICENSE` when publishing `src/RollModel.Desktop/RollModel.Desktop.csproj` (depends on T009)
- [X] T036 [US3] Package the app in the `release` job of `.github/workflows/ci.yml`, following contracts/ui.md
  under "Downloads". Use a separate working folder for each platform, because the folder inside each archive
  has the same name. List the new archives by extension when creating the release, so that those folders
  are not matched. Leave the CLI's packaging as it is. Run the commands locally with a stand-in for `gh`, and
  check the contents of all four archives (depends on T012 and T035)
- [X] T037 [P] [US3] Update `README.md` with how to download and open the app on each platform, Windows's
  warning about unsigned downloads, keeping the extracted files together, and anything Ubuntu needs. Say
  that opening it from Ubuntu's Files app is untested. Replace the sentence saying that the app is planned. Add the app's publish command under
  "Build" (depends on T007)
- [X] T038 [P] [US3] Add the app under `[Unreleased]` in `CHANGELOG.md`. In
  `specs/002-versioned-releases/contracts/release.md`, add its downloads. Say that a new feature in the app
  increases the minor version, and that the maintainer can also choose a major version for a large addition. In
  the changelog, say that nothing in the CLI has changed in a breaking way

**Checkpoint**: A release would include the app. The CLI's downloads are unchanged.

---

## Phase 6: User Story 4 - Repeat and label rolls (Priority: P2)

**Goal**: Make the same roll many times at once, under a label.

**Independent Test**: Roll 4d6 keeping the highest 3, six times, labelled "Ability scores". Check for six
separate results under that label.

- [X] T039 [US4] Add data-model.md `RollForm.IsRepeating`, data-model.md `RollForm.Times`, data-model.md
  `RollForm.HasLabel`, and data-model.md `RollForm.Label` to `src/RollModel.Desktop/ViewModels/RollForm.cs`,
  each following its definition there. Describe repetitions
  in `src/RollModel.Desktop/ViewModels/RollDescription.cs`. Extend
  `tests/RollModel.Tests/Desktop/RollFormTests.cs` for both, including the messages for invalid labels and
  repetitions (depends on T029)
- [X] T040 [US4] Add the `Repeat` and `Label` extra rules to `src/RollModel.Desktop/Views/RollFormView.axaml`, following
  contracts/ui.md under "Choose a roll" (depends on T030 and T039)
- [X] T041 [US4] Show labels and numbered repetitions in `src/RollModel.Desktop/Views/ResultsView.axaml`,
  following contracts/ui.md under "Results". Over 1,000 dice, put each repetition's dice behind `Show dice`
  and create them only when it is opened (depends on T031)
- [X] T042 [US4] Test every User Story 4 acceptance scenario in
  `tests/RollModel.Tests/Desktop/RepeatScreenTests.cs` through the real window. Also test that the largest
  roll shows every total but creates no dice until asked (depends on T040 and T041)

**Checkpoint**: The app can make every roll that the CLI can.

---

## Phase 7: User Story 5 - Copy a result (Priority: P3)

**Goal**: Copy any result as the CLI's text or JSON.

**Independent Test**: Make a roll, copy it in each format, and check that the pasted content matches the CLI's
format and the result on screen.

- [X] T043 [US5] Move `TextOutput.cs` and `JsonOutput.cs` from `src/RollModel.Cli/` to `src/RollModel.Core/`,
  and make both classes public. Update the CLI and `tests/RollModel.Tests/Cli/JsonOutputTests.cs` as needed,
  without changing any expected output
- [X] T044 [US5] Add `Copy as text` and `Copy as JSON` to `src/RollModel.Desktop/Views/ResultsView.axaml` and
  `src/RollModel.Desktop/ViewModels/RollSession.cs`, following contracts/ui.md under "Copying" and "Errors".
  Pass the clipboard in as a function, so that the view model needs no Avalonia types and tests can make it
  fail (depends on T041 and T043)
- [X] T045 [US5] Test every User Story 5 acceptance scenario in `tests/RollModel.Tests/Desktop/CopyTests.cs`
  through the real window (depends on T044)
- [X] T046 [US5] In `tests/RollModel.Desktop.Tests/PublishedAppTests.cs` and `tests/smoke/desktop.sh`, copy a roll,
  using the keyboard on Linux. Check that the clipboard text has the CLI's layout and a total equal to its dice and
  modifier (depends on T024 and T044)

**Checkpoint**: The app can do everything that the CLI can, and both published apps are checked from end to
end.

---

## Phase 8: Polish & Verification

**Purpose**: Prove parity and the success criteria. T050 onwards need the maintainer.

- [X] T047 In `tests/RollModel.Tests/Desktop/ParityTests.cs`, make every line of `tests/smoke/examples.txt` in both
  the app and the CLI with the same scripted dice. Check that the copied text and JSON equal the CLI's
  output, and fail if a line has no matching test (depends on T042 and T046)
- [X] T048 Run every automated command in quickstart.md on Windows, and on Ubuntu in CI. Then do the
  "Check by hand" table, and time opening the app (SC-005) and a 20-dice roll (SC-004). Fix any failures
  (depends on T001 to T047, except T013 and T037)
- [X] T049 Check `specs/003-desktop-ui/plan.md`, `README.md`, and the other design documents against what was
  built, and correct any differences (depends on T037 and T048)
- [ ] T050 Open a pull request that states why the constitution changed and its effect on existing work, as
  its "Governance" section requires. Confirm that `.github/workflows/ci.yml` passes on both platforms, and ask
  the maintainer to approve the amendment (depends on T049)
- [X] T051 With the maintainer, complete "Check before the first release" in quickstart.md, and fix or record
  any problems there (depends on T050). On 2026-12-25, these passed on Windows: missing files, privacy, working
  offline, no network use, and keyboard at the normal display scale, after fixing two buttons that lost the
  keyboard. Privacy and network use also passed on Ubuntu under WSL. The maintainer decided to skip a 200% scale,
  first use, and a full Ubuntu desktop
- [ ] T052 After merging, with the maintainer, follow "Releasing" in `README.md` to publish 2.0.0. Time SC-006
  from its release page (depends on T051)

---

## Dependencies & Execution Order

### Phase dependencies

```text
Setup → Foundational → US1 → US2 → US4 → US5 → Polish
                        └──→ US3 ─────────────→ Polish
```

- **US1** builds the form, the list, and the window that every other story extends.
- **US2** needs only US1.
- **US3** needs US1, but a release is worth making only once US2 is also complete.
- **US4** and **US5** need only US1 in principle, but follow US2 in order because they edit the same views.

### Parallel opportunities

- **Setup**: T001, T002, and T003 touch different files.
- **Foundational**: T008, T010, and T011 can run together once T005 is complete.
- **US1**: T014 and T015 can run together, then T018 and T019.
- **US2**: T025 can run alongside T027 and T031.
- **US3**: T035, T037, and T038 can run alongside T033 and T034.
- **Between stories**: US3 can run alongside US2, apart from `MainWindow.axaml` and the published-app tests.

### Parallel example: User Story 1

```text
Together:   T014 RollForm.cs, and T015 RollDescription.cs
Then:       T016 → T017
Together:   T018 RollFormTests.cs, T019 RollSessionTests.cs, T020 RollFormView.axaml, and
            T021 ResultsView.axaml
Then:       T022 → T023 → T024
```

---

## Implementation Strategy

### MVP first

Complete Setup, Foundational, and User Story 1. This gives a tested app that makes basic rolls on both
platforms.

### Incremental delivery

1. Add User Story 2, so that the app is useful in play.
2. Add User Story 3, so that others can download it.
3. Add User Stories 4 and 5, for parity with the CLI.
4. Finish the checks, merge everything in one pull request, and release 2.0.0.

Commit after each task or small group of related tasks, using Conventional Commits. Before each commit, run
the commands in quickstart.md under "Build, test, and run", except the last.
