# Tasks: Reroll and Minimum for Added Dice

**Input**: Design documents from `specs/006-added-dice-rules/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/include-added.md](./contracts/include-added.md),
[quickstart.md](./quickstart.md)

**Tests**: Required by Principle III of the constitution.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files and needs no unfinished task
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md`, `research.md`, `quickstart.md`, and
  `contracts/include-added.md` mean the files in `specs/006-added-dice-rules/`, unless another path is given.
- Other work is changing some of the same files. Keep each edit beside the reroll and minimum code, and do not
  reformat or reorder anything else.

---

## Phase 1: Setup

**Purpose**: Confirm the starting point. No project, package, or folder is needed.

- [X] T001 Run the commands in quickstart.md under "Automated checks" before changing any code, and confirm that
  every test in `tests/RollModel.Tests` passes

---

## Phase 2: Foundational

**Purpose**: Let a request ask for the option, and reject requests where it cannot apply

**No user story can begin until T002 to T005 are complete.** Until T006, the option is accepted but has no
effect.

- [X] T002 In `src/RollModel.Core/RollRequest.cs`, add the setting defined in data-model.md
  `AddedDice.IncludeAdded`. Correct the comments that mention only main dice, on `Reroll` and `Minimum` in that
  file, and in `src/RollModel.Core/Reroll.cs`, including "lowest first"
- [X] T003 In `src/RollModel.Core/RollValidator.cs`, check data-model.md `AddedDice.IncludeAdded`, using the
  messages and order in contracts/include-added.md under "Validation messages". Then check data-model.md
  `Reroll.Value` and data-model.md `RollRequest.Minimum` against the smallest die that they apply to, reusing
  the existing messages (depends on T002)
- [X] T004 Create `tests/RollModel.Tests/Core/IncludeAddedTests.cs` with validation tests, using `ScriptedDice`
  with no faces, so that rolling any die fails the test. Cover (depends on T003):
  - each of the three new messages, with both advantage and disadvantage, and with only subtracted dice
  - the highest accepted and lowest rejected reroll value and minimum, where the smallest die is a main die, and
    where it is in the second added group
  - a subtracted die smaller than the reroll value and minimum, which is accepted
- [X] T005 In `src/RollModel.Cli/DiceCommand.cs`, add the `--include-added` flag after `--min`, with the
  description in contracts/include-added.md under "Command line", and pass it to the request (depends on T002)

**Checkpoint**: Invalid uses of the option are rejected, and everything else works as before.

---

## Phase 3: User Story 1 - Raise every low damage die (Priority: P1) 🎯 MVP

**Goal**: One minimum covers main and added dice of any size.

**Independent Test**: Roll `2d6+3 --add 1d8 --min 3 --include-added` with dice showing 1, 5, and 2. The total is
14, and the 1 and the 2 are marked as raised.

- [X] T006 [US1] In `src/RollModel.Core/DiceRoller.cs`, roll the pool described in plan.md under "Rolling", apply
  reroll and minimum to it, then split it and apply the keep rule to the main dice only. Set the values that
  data-model.md `DieResult.Face`, data-model.md `DieResult.Final`, data-model.md `DieResult.Rerolled`,
  data-model.md `DieResult.Raised`, and data-model.md `DieResult.Dropped` give for added dice. Use one path
  whether the option is on or off, and keep the order of random values in contracts/include-added.md (depends
  on T003)
- [X] T007 [US1] In `tests/RollModel.Tests/Core/IncludeAddedTests.cs`, test (depends on T004 and T006):
  - scenarios 1 to 3 of User Story 1 in spec.md
  - an added die that is both rerolled and raised
  - a keep rule, which can drop a main die but never an added one
  - an added d20, which never changes the natural 20 or natural 1 flag, even when rerolled or raised
  - the order of random values with main, added, and subtracted dice and a reroll
- [X] T008 [P] [US1] Test the CLI in `tests/RollModel.Tests/Cli/RuleOptionTests.cs`: the exact text in
  contracts/include-added.md under "Output", the message for scenario 4 of User Story 1, the option given twice,
  and the option given a value. In `tests/RollModel.Tests/Cli/JsonOutputTests.cs`, test the exact JSON for an
  added die that was rerolled and raised (depends on T005 and T006)

**Checkpoint**: Great Weapon Fighting works with extra damage dice.

---

## Phase 4: User Story 2 - Reroll the best choice of damage dice (Priority: P1)

**Goal**: One reroll limit covers dice of different sizes, and the dice with the most to gain go first.

**Independent Test**: Roll `2d10 --add 4d6 --reroll 2 --reroll-limit 1 --include-added` with dice showing 2 and 9,
then 1, 2, 2, and 5. Only the d10 showing 2 is rerolled.

- [X] T009 [US2] In `src/RollModel.Core/DiceRoller.cs`, choose the dice to reroll by the whole-number comparison in
  research.md under "Comparing expected gains", with a stable sort. Update the comment that says "lowest first"
  (depends on T006)
- [X] T010 [US2] In `tests/RollModel.Tests/Core/IncludeAddedTests.cs`, test (depends on T007 and T009):
  - scenarios 1 to 4 of User Story 2 in spec.md, checking which die takes each new face
  - equal gains in two added groups, which go in the order given
  - a limit larger than the number of qualifying dice
  - a qualifying die above its average, which is rerolled last but still rerolled if the limit allows
  - a limited reroll together with a minimum, which does not change the choice of dice
  - a limited reroll with a keep rule, where a die that is later dropped uses up part of the limit
  - two repetitions, each with its own limit

**Checkpoint**: Empowered Spell works on Ice Storm. The rules are complete in the core and the CLI.

---

## Phase 5: User Story 3 - Leave added dice alone by default (Priority: P1)

**Goal**: Every command that is valid today gives the same result as before.

**Independent Test**: Run every test that existed before this feature, without editing it.

- [X] T011 [US3] In `tests/RollModel.Tests/Core/IncludeAddedTests.cs`, test scenarios 1 and 2 of User Story 3 in
  spec.md, with the option off (depends on T010)
- [X] T012 [US3] Run `dotnet test --project tests/RollModel.Tests`. Then use `git diff main -- tests` to confirm
  that no existing test in `tests/RollModel.Tests` was changed or removed, only added to (depends on T008 and
  T011)

**Checkpoint**: Existing rolls are proven unchanged.

---

## Phase 6: User Story 4 - Use the option in the desktop app (Priority: P2)

**Goal**: The desktop app offers the option, with the same results and messages as the CLI.

**Independent Test**: In the app, roll 2d6+3 with an added 1d8, a minimum of 3, and the option on. Dice showing 1,
5, and 2 total 14.

- [X] T013 [US4] In `src/RollModel.Desktop/ViewModels/RollForm.cs`, add the fields defined in data-model.md
  `RollForm.IncludeAdded` and data-model.md `RollForm.CanIncludeAdded`. Announce changes to `CanIncludeAdded`
  when reroll or minimum is turned on or off, when a bonus dice row is added or removed, and when a row changes
  between Add and Subtract (depends on T002)
- [X] T014 [P] [US4] In `src/RollModel.Desktop/ViewModels/RollDescription.cs`, add the words in
  contracts/include-added.md under "Desktop app", after the minimum and before the repetitions (depends on
  T002)
- [X] T015 [US4] In `src/RollModel.Desktop/Views/RollFormView.axaml`, add the checkbox and its explanation below
  `Add bonus dice`, with the name and wording in contracts/include-added.md under "Desktop app". Show both only
  when the option can apply (depends on T013)
- [X] T016 [P] [US4] In `tests/RollModel.Tests/Desktop/RollFormTests.cs`, test the request and summary with the
  option on, each condition that makes it available, its value after being hidden and shown again, and the change
  announcements listed in T013 (depends on T013 and T014)
- [X] T017 [P] [US4] In `tests/RollModel.Tests/Desktop/RollSessionTests.cs`, test that Roll again keeps the option,
  that Reset choices turns it off, and that advantage with the option on shows the core's message (depends on
  T006, T013, and T014)
- [X] T018 [P] [US4] In `tests/RollModel.Tests/Desktop/RuleScreenTests.cs`, test scenarios 1, 2, and 5 of User
  Story 4 in spec.md on screen, and that the checkbox appears and disappears as its conditions change (depends
  on T006, T014, and T015)

**Checkpoint**: The app and the CLI offer the same rolls.

---

## Phase 7: User Story 5 - Find out about the option (Priority: P2)

**Goal**: The help, guide, and skill explain when to use the option.

**Independent Test**: Give an agent only the skill, and check its commands for the requests in quickstart.md.

- [X] T019 [US5] In `src/RollModel.Cli/DiceCommand.cs`, change the help's second paragraph and the `--reroll-limit`
  description, and add the two examples, as in contracts/include-added.md under "Command line" (depends on
  T005)
- [X] T020 [US5] Add the two examples to `tests/smoke/examples.txt`, the app's choices for each to
  `tests/RollModel.Tests/Desktop/ParityTests.cs`, and both to the table in
  `specs/001-dice-roller-cli/quickstart.md`. `HelpTests` and `ParityTests` read `examples.txt`, so commit this
  with T019 (depends on T009, T013, and T019)
- [X] T021 [P] [US5] Update the guide, `src/RollModel.Cli/README.md`, with every change that
  contracts/include-added.md lists for it under "Documents". Take the example output from a real run (depends on
  T009 and T019)
- [X] T022 [P] [US5] Update `skills/dice/SKILL.md` with every change that contracts/include-added.md lists for it
  under "Documents". State only how the option works and which D&D rules need it (depends on T019)
- [X] T023 [P] [US5] Add one entry to `CHANGELOG.md` under `[Unreleased]`, in a new `### Added` section above
  `### Changed`, covering `dice` and the desktop app

**Checkpoint**: Users and agents can find and use the option.

---

## Phase 8: Polish

**Purpose**: Bring the reference documents up to date, and check everything together

- [X] T024 [P] Apply contracts/include-added.md to `specs/001-dice-roller-cli/contracts/core-api.md` and
  `specs/001-dice-roller-cli/contracts/cli.md`, and data-model.md to `specs/001-dice-roller-cli/data-model.md`. In
  `cli.md`, say where the option is specified, because FR-025 there does not list it. Leave
  `specs/001-dice-roller-cli/spec.md` unchanged
- [X] T025 [P] Apply contracts/include-added.md to `specs/003-desktop-ui/contracts/ui.md`, and data-model.md to
  `specs/003-desktop-ui/data-model.md`
- [X] T026 Search `src/`, `skills/`, `README.md`, and the contracts for statements that reroll and minimum affect
  only main dice, or that a limited reroll takes the lowest first. Correct any that are left (depends on T021,
  T022, T024, and T025)
- [X] T027 Run the commands in quickstart.md under "Automated checks", then follow "Try the command line" and "Try
  the desktop app" there. Fix any failures (depends on T012, T016, T017, T018, T020, and T026)
- [X] T028 Follow "Check the documents" in quickstart.md, including the trial with an agent that has only
  `skills/dice/SKILL.md`. Improve the skill if any command is wrong, and repeat the trial (depends on T027)
- [ ] T029 Compare the result with `specs/006-added-dice-rules/plan.md` and correct any differences. Then, once the
  maintainer agrees, open a pull request that says which earlier rule this replaces, and that `VERSION` in
  `.github/workflows/ci.yml` is now 2.1.0 (depends on T028)

### Changes after review

- [X] T030 Move the added groups and `IncludeAdded` into a new record in `src/RollModel.Core/AddedDice.cs`, following
  data-model.md `AddedDice.Add` and data-model.md `AddedDice.IncludeAdded`, and update every use in `src/` and
  `tests/`
- [X] T031 Remove references to D&D from `CHANGELOG.md`, `README.md`, and `src/RollModel.Cli/README.md`, as FR-023 in
  spec.md describes
- [X] T032 Remove references to D&D from `skills/dice/SKILL.md`, as FR-020 and FR-023 in spec.md describe. Update
  `specs/004-cli-readme-agent-skill/` and the constitution to match, and repeat the agent trials in both
  quickstart.md files
- [X] T033 Remove references to D&D from the help text in `src/RollModel.Cli/DiceCommand.cs` and the explanations in
  `src/RollModel.Desktop/Views/RollFormView.axaml`, as FR-023 in spec.md describes, and update the examples in
  `tests/smoke/examples.txt` to match

---

## Dependencies & Execution Order

### Phase dependencies

```text
Setup → Foundational → US1 ─┬→ US2 → US3 ─┬→ Polish
                            └→ US4 → US5 ─┘
```

- **US1** builds the pool of dice that US2 needs.
- **US2** changes only how the dice in the pool are chosen.
- **US3** adds tests after US1 and US2, because those are the changes that could affect existing rolls.
- **US4** can start after Foundational, but its roll tests need US1.
- **US5** needs US2 for example output, and US4 for the tests that compare the app with the CLI.

### Parallel opportunities

- **Foundational**: T005 can run alongside T003 and T004.
- **US1**: T007 and T008 can run together.
- **US4**: T013 and T014 can run together, and then T016, T017, and T018. All of it can run alongside US2 and US3.
- **US5**: T021, T022, and T023 can run together.
- **Polish**: T024 and T025 can run together, and at any time after Foundational.

### Parallel example: User Story 4

```text
Together:   T013 RollForm.cs, and T014 RollDescription.cs
Then:       T015 RollFormView.axaml
Together:   T016 RollFormTests.cs, T017 RollSessionTests.cs, and T018 RuleScreenTests.cs
```

---

## Implementation Strategy

### MVP first

Complete Setup, Foundational, and User Story 1. Great Weapon Fighting then works from the CLI and can be tried.
Do not release at this point: a limited reroll with the option on would still choose the lowest number instead of
the greatest gain.

### Incremental delivery

1. Add User Stories 2 and 3, to complete the rules and prove that existing rolls are unchanged.
2. Add User Story 4, so that the app matches the CLI.
3. Add User Story 5 and the polish tasks, then merge everything in one pull request. The constitution requires the
   help, guide, and skill to change with the option.

Commit after each task or small group of related tasks, using Conventional Commits. Before each commit, run the
commands in quickstart.md under "Automated checks".
