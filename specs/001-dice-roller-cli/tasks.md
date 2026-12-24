# Tasks: Dice Roller Core and CLI

**Input**: Design documents from `specs/001-dice-roller-cli/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Tests**: Required by Principle III of the constitution. They may be written before or after the
code they cover, but each story's tests must pass before the story is complete.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked
on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files and needs no unfinished task
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md` and `contracts/` mean the files in
  `specs/001-dice-roller-cli/`.

---

## Phase 1: Setup

**Purpose**: An empty solution that builds under every quality gate

- [X] T001 Create the shared configuration described in research.md sections 5 to 7: `global.json`
  (SDK 11.0.101, roll-forward `disable`, Microsoft.Testing.Platform runner), `Directory.Build.props`
  (`net11.0`, nullable, implicit usings, warnings as errors, `latest-recommended` analysis, code
  style in build, lock files), and `Directory.Packages.props` (System.CommandLine 3.0.1, xunit.v3
  4.0.4)
- [X] T002 [P] Create `.editorconfig` (C# conventions, plus a commented exception allowing
  underscores in test names under `tests/`), `.gitattributes` (LF line endings everywhere), and
  `.gitignore` (.NET build output and `publish/`)
- [X] T003 Create `src/RollModel.Core/RollModel.Core.csproj` with `IsAotCompatible` and `browser` as
  a `SupportedPlatform`, and with no package references
- [X] T004 Create `src/RollModel.Cli/RollModel.Cli.csproj` with assembly name `dice`, `PublishAot`,
  `InvariantGlobalization`, runtime identifiers `win-x64` and `linux-x64`, internals visible to
  `RollModel.Tests`, and references to the core and System.CommandLine
- [X] T005 Create `tests/RollModel.Tests/RollModel.Tests.csproj` with references to both projects
  and xunit.v3
- [X] T006 Create `RollModel.slnx` with all three projects, restore to generate each project's
  `packages.lock.json`, and confirm that the build and test commands in quickstart.md run without
  errors or warnings, apart from there being no tests yet
- [X] T007 Create `.github/workflows/ci.yml`: on pull requests and pushes to `main`, with read-only
  permissions, on `windows-latest` and `ubuntu-latest`, install the SDK from `global.json` and run
  the four build and test commands in quickstart.md

---

## Phase 2: Foundational

**Purpose**: Types and test support that every story needs

**No user story work can begin until this phase is complete.**

- [X] T008 [P] Create the `DieResult` record in `src/RollModel.Core/DieResult.cs`, following
  data-model.md `DieResult.Sides`, `DieResult.Original`, `DieResult.Face`, `DieResult.Final`,
  `DieResult.Rerolled`, `DieResult.Raised`, and `DieResult.Dropped`
- [X] T009 [P] Create the `Natural` enum in `src/RollModel.Core/Natural.cs`, following data-model.md
  `RollResult.Natural`
- [X] T010 Create the `RollResult` record in `src/RollModel.Core/RollResult.cs`, following
  data-model.md `RollResult.Label`, `RollResult.Total`, `RollResult.Modifier`, `RollResult.Natural`,
  `RollResult.Main`, `RollResult.Added`, and `RollResult.Subtracted` (depends on T008 and T009)
- [X] T011 [P] Create `InvalidRollException` in `src/RollModel.Core/InvalidRollException.cs`, as
  defined in contracts/core-api.md
- [X] T012 [P] Create a scripted dice helper in `tests/RollModel.Tests/ScriptedDice.cs` that returns
  listed faces in order, checks each face fits the die requested, and fails if faces run out or are
  left over

**Checkpoint**: The solution builds, and stories can begin.

---

## Phase 3: User Story 1 - Make a basic roll (Priority: P1) 🎯 MVP

**Goal**: `dice 1d20+5` prints every die, the modifier, and the total.

**Independent Test**: Run `dice 1d20+5` and `dice 8d6`, and check that each total equals the dice
shown plus the modifier. Run `dice 0d6`, and check for an error with exit code 2.

### Implementation for User Story 1

- [X] T013 [P] [US1] Create the `RollRequest` record in `src/RollModel.Core/RollRequest.cs` with
  only data-model.md `RollRequest.Dice`; later stories add the other fields
- [X] T014 [P] [US1] Implement dice string parsing in `src/RollModel.Core/DiceString.cs`, following
  data-model.md `RollRequest.Dice` and its "Dice strings" rules, with the malformed main dice,
  count, sides, and modifier messages from contracts/core-api.md
- [X] T015 [US1] Implement `DiceRoller` in `src/RollModel.Core/DiceRoller.cs` as defined in
  contracts/core-api.md: both constructors, secure rolling by default, the total, and data-model.md
  `RollResult.Natural` (depends on T013 and T014)
- [X] T016 [P] [US1] Implement text output in `src/RollModel.Cli/TextOutput.cs`, following
  contracts/cli.md for the total, natural flag, main dice, and modifier
- [X] T017 [US1] Implement `CliApp.Run(args, roller, output, error)` in
  `src/RollModel.Cli/CliApp.cs`: parse with the fixes in research.md section 1, map to a
  `RollRequest`, and follow the exit code, stream, and parsing rules in contracts/cli.md; write to
  standard output only after every result is ready (depends on T015 and T016)
- [X] T018 [US1] Create `src/RollModel.Cli/Program.cs`, which sets UTF-8 output and calls
  `CliApp.Run` with the default `DiceRoller` (depends on T017)

### Tests for User Story 1

- [X] T019 [P] [US1] Test dice strings in `tests/RollModel.Tests/Core/DiceStringTests.cs`: valid
  forms, both ends of every limit, numbers too large to store, spaces, line breaks, and the exact
  messages
- [X] T020 [P] [US1] Test basic rolls in `tests/RollModel.Tests/Core/BasicRollTests.cs`: totals,
  negative totals, modifiers, natural 20 and natural 1, no flag for `2d20` or other dice, no dice
  rolled for an invalid request, and default dice staying within range
- [X] T021 [P] [US1] Test the CLI in `tests/RollModel.Tests/Cli/BasicCliTests.cs`: exact text
  output, help, missing dice, unknown options, extra arguments, and a failing random source,
  checking exit code and both streams each time

**Checkpoint**: The story's independent test passes. This is the MVP.

---

## Phase 4: User Story 2 - Apply common D&D mechanics (Priority: P1)

**Goal**: Advantage, disadvantage, bonus dice, keep, reroll, and minimum work by name.

**Independent Test**: Every User Story 2 acceptance scenario gives the stated dice and total when
run with scripted faces.

### Implementation for User Story 2

- [X] T022 [P] [US2] Create the `RollMode` enum in `src/RollModel.Core/RollMode.cs`, following
  data-model.md `RollRequest.Mode`
- [X] T023 [P] [US2] Create the `Keep` record and `KeepWhich` enum in `src/RollModel.Core/Keep.cs`,
  following data-model.md `Keep.Which` and `Keep.Count`
- [X] T024 [P] [US2] Create the `Reroll` record in `src/RollModel.Core/Reroll.cs`, following
  data-model.md `Reroll.Value` and `Reroll.Limit`
- [X] T025 [US2] Add data-model.md `RollRequest.Mode`, `RollRequest.Keep`, `RollRequest.Reroll`,
  `RollRequest.Minimum`, `RollRequest.Add`, and `RollRequest.Subtract` to
  `src/RollModel.Core/RollRequest.cs` (depends on T022 to T024)
- [X] T026 [US2] Implement whole-request validation in `src/RollModel.Core/RollValidator.cs`, in the
  order and with the messages in contracts/core-api.md, enforcing data-model.md `RollRequest.Mode`,
  `Keep.Count`, `Reroll.Value`, `Reroll.Limit`, `RollRequest.Minimum`, `RollRequest.Add`, and
  `RollRequest.Subtract` (depends on T025)
- [X] T027 [US2] Extend `src/RollModel.Core/DiceRoller.cs` to follow all six steps of "Rolling one
  repetition" in plan.md, using random values in the order in contracts/core-api.md (depends on
  T026)
- [X] T028 [P] [US2] Extend `src/RollModel.Cli/TextOutput.cs` with rerolled, raised, and dropped
  dice, and with added and subtracted dice, following contracts/cli.md
- [X] T029 [US2] Add `--advantage`, `--disadvantage`, `--keep-highest`, `--keep-lowest`, `--reroll`,
  `--reroll-limit`, `--min`, `--add`, and `--subtract` to `src/RollModel.Cli/DiceCommand.cs`,
  including repeated flags and the "Conflicting options" table in contracts/cli.md (depends on T027
  and T028)

### Tests for User Story 2

- [X] T030 [P] [US2] Test the rules in `tests/RollModel.Tests/Core/RollRuleTests.cs`: every User
  Story 2 acceptance scenario, every related edge case in spec.md, reroll order and cap, tied dice,
  and bonus dice staying unaffected
- [X] T031 [P] [US2] Test validation in `tests/RollModel.Tests/Core/ValidationTests.cs`: both ends
  of every limit, every invalid combination the core can receive, exact messages, and no dice rolled
- [X] T032 [P] [US2] Test the options in `tests/RollModel.Tests/Cli/RuleOptionTests.cs`: each
  option's effect, exact text output, repeated and conflicting options, malformed numbers, and flags
  given a value

**Checkpoint**: Stories 1 and 2 cover ordinary play.

---

## Phase 5: User Story 3 - Repeat and label rolls (Priority: P2)

**Goal**: `--times` repeats a roll, and `--label` names it.

**Independent Test**: `dice 4d6 --keep-highest 3 --times 6 --label "Ability scores"` prints the
label once, followed by six separate results.

### Implementation for User Story 3

- [X] T033 [US3] Add data-model.md `RollRequest.Times` and `RollRequest.Label` to
  `src/RollModel.Core/RollRequest.cs`, and enforce both in `src/RollModel.Core/RollValidator.cs`
  with the messages in contracts/core-api.md
- [X] T034 [US3] Return one independent result per repetition from
  `src/RollModel.Core/DiceRoller.cs`, each carrying data-model.md `RollResult.Label` (depends on
  T033)
- [X] T035 [P] [US3] Add the label line, `Roll X of N` headings, and blank lines to
  `src/RollModel.Cli/TextOutput.cs`, following contracts/cli.md
- [X] T036 [US3] Add `--times` and `--label` to `src/RollModel.Cli/DiceCommand.cs` (depends on T034
  and T035)

### Tests for User Story 3

- [X] T037 [P] [US3] Test repetition and label rules in `tests/RollModel.Tests/Core/RepeatTests.cs`:
  independent dice, separate natural flags, limits, and labels with line breaks or control
  characters
- [X] T038 [P] [US3] Test the options in `tests/RollModel.Tests/Cli/RepeatOptionTests.cs`: exact
  text for one and several results, and labels starting with `@` or `--` or containing accents

**Checkpoint**: Stories 1 to 3 work.

---

## Phase 6: User Story 4 - Consume results programmatically (Priority: P2)

**Goal**: `--json` prints results that an agent can parse.

**Independent Test**: Every command in the quickstart.md examples table, run with `--json`, prints
one array that parses and matches the fields in contracts/cli.md.

### Implementation for User Story 4

- [X] T039 [US4] Implement JSON output in `src/RollModel.Cli/JsonOutput.cs`, using a
  source-generated serializer context with camel case names and the format in contracts/cli.md
- [X] T040 [US4] Add `--json` to `src/RollModel.Cli/DiceCommand.cs` (depends on T039)

### Tests for User Story 4

- [X] T041 [P] [US4] Test JSON in `tests/RollModel.Tests/Cli/JsonOutputTests.cs`: exact output for
  scripted dice, one and several results, both natural values, null fields, accented labels parsing
  back unchanged, and plain text errors with empty standard output

**Checkpoint**: All stories work.

---

## Phase 7: Polish & Cross-Cutting Concerns

**Purpose**: Complete the documentation, and prove the remaining success criteria

- [ ] T042 [P] Add the two fairness tests described in research.md section 5 to
  `tests/RollModel.Tests/Core/FairnessTests.cs`: one with the loose limit for CI, and one explicit
  test at the 99.9% level
- [ ] T043 Complete the `--help` text in `src/RollModel.Cli/DiceCommand.cs` as described in
  contracts/cli.md under "Help", and check in `tests/RollModel.Tests/Cli/HelpTests.cs` that it
  includes every option and example
- [ ] T044 [P] Create `tests/smoke/examples.txt`, with one command per line from the examples table
  in quickstart.md
- [ ] T045 Extend `.github/workflows/ci.yml` to publish the native executable for each platform,
  installing `clang` and `zlib1g-dev` on Ubuntu, and run every line of `tests/smoke/examples.txt` in
  both PowerShell and Bash, failing on any non-zero exit code (depends on T044)
- [ ] T046 [P] Create `README.md` with the purpose, examples, build and publish steps, and licence,
  linking to quickstart.md for full validation
- [ ] T047 Run everything in `specs/001-dice-roller-cli/quickstart.md` on Windows, including speed,
  explicit fairness, and help for agents, and fix any failures
- [ ] T048 Confirm that `.github/workflows/ci.yml` passes on Windows and Linux in a pull request,
  then ask the maintainer to mark its checks as required for `main`

---

## Dependencies & Execution Order

### Phase dependencies

```text
Setup → Foundational → US1 → US2 → US3 → US4 → Polish
```

- **US1** needs only the foundational phase.
- **US2 to US4** each extend the roller and CLI created in US1.
- **US3 and US4** do not depend on US2's rules. They could come first, except that
  `RollValidator.cs` would then be created by T033, and tests using keep options would need to wait
  for US2.
- **US4** needs US3 only for tests that use `--times` or `--label`.
- Stories edit some of the same files, so do them one at a time.

### Parallel opportunities

- **Setup**: T002 can run alongside T001.
- **Foundational**: T008, T009, T011, and T012 can run together.
- **Within a story**: tasks marked [P] can run together once the tasks they build on are finished.
  Each story's tests can be written together.
- **Polish**: T042, T044, and T046 can run together.

### Parallel example: User Story 2

```text
First, together:   T022 RollMode.cs, T023 Keep.cs, T024 Reroll.cs, T028 TextOutput.cs
Then, in order:    T025 → T026 → T027 → T029
Last, together:    T030 RollRuleTests.cs, T031 ValidationTests.cs, T032 RuleOptionTests.cs
```

---

## Implementation Strategy

### MVP first

Complete Setup, Foundational, and User Story 1, then stop and run that story's independent test. The
result is a working dice roller without D&D rules.

### Incremental delivery

1. Add User Story 2, for ordinary play.
2. Add User Story 3, for ability scores and labels.
3. Add User Story 4, for agents.
4. Finish with Polish, which completes the checks on both platforms.

Commit after each task or small group of related tasks, using Conventional Commits. Before each
commit, run the four build and test commands in quickstart.md.
