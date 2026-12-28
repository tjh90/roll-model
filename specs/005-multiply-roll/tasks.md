# Tasks: Multiply a Roll

**Input**: Design documents from `specs/005-multiply-roll/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Tests**: Required by Principle III of the constitution. New tests go in new files where possible.

**Wording**: All public text follows FR-018 in spec.md, and names no game or its mechanics.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files and needs no unfinished task beyond those it names
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md`, `research.md`, `quickstart.md`, and
  `contracts/multiplier.md` mean the files in `specs/005-multiply-roll/`, unless another path is given.
- "The guide" is `src/RollModel.Cli/README.md`, and "the skill" is `skills/dice/SKILL.md`.

---

## Phase 1: Setup

No tasks. The projects exist, no packages are added, and the build and tests pass before any change.

---

## Phase 2: Foundational

**Purpose**: The multiplier in the shared core, which every story needs

- [X] T001 Add the multiplier to the core in one step, because the new result field changes the JSON at once:
  - Add the fields to `src/RollModel.Core/RollRequest.cs` and `src/RollModel.Core/RollResult.cs`, following
    data-model.md `RollRequest.Multiplier` and `RollResult.Multiplier`
  - Calculate the total in `src/RollModel.Core/DiceRoller.cs`, following data-model.md `RollResult.Total`. Update the
    comment on `Total` in `src/RollModel.Core/RollResult.cs` to match
  - Add `"multiplier":1` after `modifier` in the expected output in
    `tests/RollModel.Tests/Cli/JsonOutputTests.cs`, and change nothing else there

**Checkpoint**: All existing tests pass. Only JSON output has changed.

---

## Phase 3: User Story 1 - Multiply a roll (Priority: P1) 🎯 MVP, with User Story 2

**Goal**: `dice 6d6 --multiply 10` gives a multiplied total, as text and JSON.

**Independent Test**: Make each roll in the story's scenarios against known dice values, and check the total in both
text and JSON.

**Do not merge this story without User Story 2.** Until then, a roll with a modifier gives the plausible wrong total
that the specification rules out.

- [X] T002 [P] [US1] Create `tests/RollModel.Tests/Core/MultiplierTests.cs`, using `ScriptedDice`. Cover:
  - scenarios 1 to 3 of the story, with the exact dice and totals in spec.md
  - a subtotal of -4 that becomes -40
  - natural 20 and natural 1 still flagged, and advantage multiplying only the kept die
  - each die being the same with and without a multiplier
  - a multiplier of 1 on the result when none is used
  - added dice that follow the reroll and minimum through `AddedDice.IncludeAdded`, from feature 006
  - the largest total in spec.md under "Edge Cases", with every die showing its highest face

  (depends on T001)
- [X] T003 [P] [US1] Add the `Multiplier` line to `src/RollModel.Core/TextOutput.cs`, as in contracts/multiplier.md
  under "Text output" (depends on T001)
- [X] T004 [P] [US1] Add `--multiply` to `src/RollModel.Cli/DiceCommand.cs` with the `WholeNumber` helper, between
  `--subtract` and `--times`, and pass it to the request. In its one-line description, give the accepted values and
  say that it needs dice without a modifier. T018 changes the rest of the help (depends on T001)
- [X] T005 [US1] Create `tests/RollModel.Tests/Cli/MultiplyOptionTests.cs`. Compare the exact text and JSON in
  contracts/multiplier.md, and the text of a repeated and multiplied roll. Check that a missing, malformed, or
  repeated value gives the messages in that contract, including the same value given twice (depends on T003 and T004)
- [X] T006 [P] [US1] Describe the option, text line, and JSON field in
  `specs/001-dice-roller-cli/contracts/cli.md`, including its JSON example and the sentence that says where options
  are listed. Add the new fields and the formula for the total to `specs/001-dice-roller-cli/data-model.md`

**Checkpoint**: The CLI multiplies rolls. Existing tests of text output pass without being edited.

---

## Phase 4: User Story 2 - Be refused when the order is unclear (Priority: P1)

**Goal**: A multiplier with a modifier, or out of range, is rejected before rolling, with a message that says why.

**Independent Test**: Run each invalid command in the story's scenarios. Check that no dice are rolled, and that the
message explains the problem.

- [X] T007 [US2] Record whether a modifier was written in `src/RollModel.Core/DiceString.cs`, following
  data-model.md `DiceString.HasModifier` and research.md section 1
- [X] T008 [US2] Reject invalid multipliers at the end of `Validate` in `src/RollModel.Core/RollValidator.cs`,
  following data-model.md `RollRequest.Multiplier`. Use the messages and order in contracts/multiplier.md under
  "Core" (depends on T001 and T007)
- [X] T009 [US2] Add validation tests, with no scripted faces so that any roll fails the test (depends on T005 and
  T008):
  - In `tests/RollModel.Tests/Core/MultiplierTests.cs`: 2 and 1000 accepted; -2, 0, 1, and 1001 rejected; `+500`,
    `-1`, `+0`, and `-0` rejected with a multiplier; and `6d6+0` accepted without one
  - In `tests/RollModel.Tests/Cli/MultiplyOptionTests.cs`: `1d10+500 --multiply 25` and a number too large to store,
    each with its exact message on standard error, nothing on standard output, and exit code 2
- [X] T010 [P] [US2] Add the two messages to the end of the table in
  `specs/001-dice-roller-cli/contracts/core-api.md`

**Checkpoint**: The CLI is safe to use. Stories 1 and 2 together are the smallest useful release.

---

## Phase 5: User Story 3 - Multiply a roll in the desktop app (Priority: P2)

**Goal**: The app offers the multiplier as an extra rule, with the same results and messages as the CLI.

**Independent Test**: Make the rolls from Stories 1 and 2 in the app with the same dice values. Check that every total,
message, and copied result matches the CLI.

- [X] T011 [US3] Add the rule to `src/RollModel.Desktop/ViewModels/RollForm.cs`, following data-model.md
  `RollForm.HasMultiplier` and `RollForm.Multiplier`, and pass it to the request. Describe it in
  `src/RollModel.Desktop/ViewModels/RollDescription.cs`, as in contracts/multiplier.md under "Desktop app" (depends
  on T008)
- [X] T012 [P] [US3] Add the multiplier to `src/RollModel.Desktop/ViewModels/DisplayedRepetition.cs`, following
  data-model.md `DisplayedRepetition.Multiplier` (depends on T001)
- [X] T013 [US3] Add the `Multiply` button and the `Multiply by` field to
  `src/RollModel.Desktop/Views/RollFormView.axaml`, with the names, place, and explanation in contracts/multiplier.md.
  Follow the markup of `Repeat` (depends on T011)
- [X] T014 [US3] Show the multiplier after the modifier in both the latest and earlier results in
  `src/RollModel.Desktop/Views/ResultsView.axaml`, hidden when there is none (depends on T012)
- [X] T015 [US3] Add the rule to the existing tests that list every rule or message, all in
  `tests/RollModel.Tests/Desktop/` (depends on T013):
  - `RollFormTests.cs`: the test of every choice, the rules that are off with fields that are not valid, and the
    message for an empty field
  - `RollSessionTests.cs`: both new core messages
  - `RuleScreenTests.cs`: `ToggleEveryRule`, the number of fields, and the summary after a reset
  - `WindowTests.cs`: `FillWindow`
- [X] T016 [US3] Create `tests/RollModel.Tests/Desktop/MultiplierScreenTests.cs` with the story's five scenarios. For
  copying, compare with what `CliApp` prints for the same dice, as text and JSON, as `CopyTests.cs` does. Also check
  that `x10` appears in both the latest and an earlier result, that neither mentions a multiplier for a roll without
  one, and that a modifier of 0 can be multiplied (depends on T013 and T014)
- [X] T017 [P] [US3] Add the extra rule, its controls, and the multiplier in results to
  `specs/003-desktop-ui/contracts/ui.md`. Add the form's fields to `specs/003-desktop-ui/data-model.md`

**Checkpoint**: The app and the CLI accept, reject, and show the same multiplied rolls.

---

## Phase 6: User Story 4 - Learn when to use the option (Priority: P2)

**Goal**: The help, the guide, and the skill explain when to multiply a roll and when not to.

**Independent Test**: Give an agent only the skill, then only the help. Ask each time for the rolls in the story's
scenarios.

- [X] T018 [P] [US4] Complete the help text in `src/RollModel.Cli/DiceCommand.cs`, as in contracts/multiplier.md under
  "Help". Leave the paragraph about reroll, minimum, and keep as it is (depends on T004)
- [X] T019 [US4] Add `dice 6d6 --multiply 10` to `tests/smoke/examples.txt`, the app's choices for it to
  `tests/RollModel.Tests/Desktop/ParityTests.cs`, and a row for it to "Validate the examples" in
  `specs/001-dice-roller-cli/quickstart.md` (depends on T011 and T018)
- [X] T020 [P] [US4] Update the guide, `src/RollModel.Cli/README.md`, as listed in plan.md under "Documents". Include
  an example with possible output and a correct total, and a distance of 6d6 x 10 feet under "Common rolls". Say that
  the multiplier applies after reroll, minimum, keep, and bonus dice (depends on T008)
- [X] T021 [P] [US4] Update the skill, `skills/dice/SKILL.md`, as listed in plan.md under "Documents". Describe only
  how the option works, not when an agent should roll (depends on T008)
- [X] T022 [US4] Run every `--multiply` command in the guide and the skill in Bash and PowerShell. Check that
  `src/RollModel.Cli/README.md`, `skills/dice/SKILL.md`, and `dice --help` agree on the option, its accepted values, the
  reason for refusing a modifier, critical hits, and the JSON field (depends on T018, T020, and T021)
- [ ] T023 [US4] With the maintainer, run the agent trial (SC-006) in quickstart.md under "Documents and agents". If
  either agent chooses a wrong command, improve `skills/dice/SKILL.md` or `src/RollModel.Cli/DiceCommand.cs` and repeat
  with a fresh agent (depends on T022)

**Checkpoint**: An agent can find the option, and does not use it for a critical hit.

---

## Phase 7: Polish & Verification

**Purpose**: Prove the whole feature

- [X] T024 [P] Under `[Unreleased]` in `CHANGELOG.md`, add an `Added` section with the option in both programs and the
  new JSON field
- [X] T025 Run "Build and test" and "Command line" in quickstart.md with the published CLI, and every line of
  `tests/smoke/examples.txt` (depends on T001 to T022 and T024)
- [ ] T026 Follow "Desktop app" in quickstart.md with `src/RollModel.Desktop`, including once with the keyboard alone
  (depends on T025)
- [ ] T027 Once the maintainer agrees, open a pull request and confirm that `.github/workflows/ci.yml` passes on both
  platforms (depends on T025 and T026)

---

## Dependencies & Execution Order

### Phase dependencies

```text
Foundational → US1 → US2 ─┬→ US3 ─┬→ Polish
                          └→ US4 ─┘
```

- **US1** and **US2** must be merged together.
- **US3** needs the core from US2, but nothing from the CLI except to compare output in tests.
- **US4** needs US2 to describe finished behaviour. Only T019 waits for US3.

### Parallel opportunities

- **US1**: T002, T003, T004, and T006 edit different files.
- **US2**: T010 can run alongside T007 to T009.
- **US3**: T012 and T017 can run alongside T011.
- **US4**: T018, T020, and T021 edit different files, and can run alongside all of US3.

### Parallel examples

```text
US1:        T002, T003, T004, and T006, then T005
US2:        T007 → T008 → T009, with T010
US3:        T011 → T013, with T012 → T014 and T017, then T015 and T016
US4:        T018, T020, and T021, then T019 and T022 → T023
```

---

## Implementation Strategy

### MVP first

Complete Foundational, User Story 1, and User Story 2. AI agents, the main users, can then multiply rolls safely.

### Incremental delivery

1. Add User Story 3, so that the app keeps up with the CLI.
2. Add User Story 4, so that agents and people can find the option.
3. Verify everything.

Merge everything in one pull request, because the constitution requires the help, guide, and skill to change with the
option, and the app must offer every roll that the CLI accepts.

Commit after each task or small group of related tasks, using Conventional Commits.
