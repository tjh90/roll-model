# Tasks: CLI README and Agent Skill

**Input**: Design documents from `specs/004-cli-readme-agent-skill/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Tests**: No automated tests are added, because `dice` does not change and the maintainer chose a
constitution rule over a new CI check. The checks in quickstart.md are run by hand.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked
on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files from the other tasks in its phase
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md`, `quickstart.md`, and `contracts/` mean
  the files in `specs/004-cli-readme-agent-skill/`, unless another path is given.
- "The guide" is `src/RollModel.Cli/README.md`, and "the skill" is `skills/dice/SKILL.md`.

---

## Phase 1: Setup

**Purpose**: A working `dice` to copy example output from

- [X] T001 Publish the CLI to `publish/cli` with the "Publish" commands in
  `specs/001-dice-roller-cli/quickstart.md`, and add that folder to the `PATH` of the current session

---

## Phase 2: Foundational

No tasks. T001 is the only step that the stories share.

---

## Phase 3: User Story 1 - Make a first roll from the README (Priority: P1) 🎯 MVP

**Goal**: A newcomer can install `dice`, make a simple roll, and understand its output.

**Independent Test**: Give the guide to someone who has not used `dice`. Check that they can install it,
roll 1d20+5, and say which part of the output is the die, the modifier, and the total.

- [X] T002 [US1] Create the guide, `src/RollModel.Cli/README.md`, with the first three sections of the guide
  in contracts/documents.md: introduction and contents, install, and your first roll. Use the `PATH` steps
  in research.md section 5. Follow data-model.md `CLI Guide.Location` and `CLI Guide.Links` (depends on
  T001)
- [X] T003 [P] [US1] In `README.md`, shorten the "Command line" install steps, change them to match the new
  folder in contracts/documents.md, and link to the guide

**Checkpoint**: The guide is enough for simple use.

---

## Phase 4: User Story 2 - Look up any option (Priority: P1)

**Goal**: The guide is a complete reference to `dice`.

**Independent Test**: List the options that `dice --help` shows. Check that the guide has an entry with its
meaning, accepted values, example, and output for each one, and that every command runs.

These tasks all edit `src/RollModel.Cli/README.md`, so they run in order. Every example follows data-model.md
`Documented Example.Command`, `Documented Example.Outcome`, and `Documented Example.Output`.

- [X] T004 [US2] Add the "Dice strings" section to `src/RollModel.Cli/README.md`, with the limits in FR-021
  of `specs/001-dice-roller-cli/spec.md` (depends on T002)
- [X] T005 [US2] Add the "Options" section to `src/RollModel.Cli/README.md`, with entries in the form set by
  contracts/documents.md, following data-model.md `CLI Guide.Option entries` (depends on T004)
- [X] T006 [US2] Add the "How rules combine", "Text output", and "JSON output" sections to
  `src/RollModel.Cli/README.md`, using `specs/001-dice-roller-cli/contracts/cli.md` for the marks and fields.
  Include the notes on accents and on Windows PowerShell 5.1 (depends on T005)
- [X] T007 [US2] Add the "Errors" and "Common D&D rolls" sections to `src/RollModel.Cli/README.md`, covering
  the rejected combinations in FR-022 and FR-023 of `specs/001-dice-roller-cli/spec.md`, and every situation
  in FR-009 of this feature's spec.md (depends on T006)
- [X] T008 [US2] Complete the contents list at the top of `src/RollModel.Cli/README.md`, with a link to every
  section and option, and check that each link works (depends on T007)
- [X] T009 [US2] In `README.md`, remove the table of example commands and the link to the CLI contract, now
  that the guide covers both. Keep one example with its output (depends on T003 and T007)
- [X] T010 [US2] Run the example and option checks in quickstart.md against
  `src/RollModel.Cli/README.md`, in Bash and PowerShell, and fix any problems (depends on T008)

**Checkpoint**: The guide covers every option, and every example runs in both shells.

---

## Phase 5: User Story 3 - An agent runs the tool (Priority: P1)

**Goal**: An agent with only the skill can run `dice` and read the result.

**Independent Test**: Give an agent the skill, a working `dice`, and no other information about it. Ask it to
make common D&D rolls described in plain language, and check each command and its reading of the output.

- [X] T011 [P] [US3] Create the skill, `skills/dice/SKILL.md`, with the fields, sections, and limits in
  contracts/documents.md, and the quoting advice in research.md section 6. Follow data-model.md
  `Agent Skill.Location`, `Agent Skill.Name`, `Agent Skill.Description`, `Agent Skill.Body`,
  `Documented Example.Command`, `Documented Example.Outcome`, and `Documented Example.Output` (depends on
  T001)
- [X] T012 [US3] Run the example and option checks in quickstart.md against `skills/dice/SKILL.md`, in Bash
  and PowerShell. Confirm that it has none of the text that contracts/documents.md rules out, and says
  nothing about when to roll or what to do with a result (depends on T011)
- [X] T013 [US3] Add a link to the skill in `README.md` (depends on T009 and T011)
- [ ] T014 [US3] With the maintainer, follow "Try the skill with an agent" in quickstart.md. If fewer than 9
  of 10 commands are right, improve `skills/dice/SKILL.md` and repeat (depends on T012)

**Checkpoint**: An agent can find and use the skill.

---

## Phase 6: User Story 4 - Get the documents with the download (Priority: P2)

**Goal**: Every CLI download holds `dice`, the guide, and the skill in one folder.

**Independent Test**: Build the release downloads and extract each one on a machine without the repository.
Check that both documents are there, then follow the guide to add the skill to an agent in an unrelated
folder, and ask that agent for a roll.

- [X] T015 [US4] In `src/RollModel.Cli/RollModel.Cli.csproj`, copy the guide and the skill to the publish
  folder, naming each file rather than using a wildcard, so that a missing one fails the build. Follow
  data-model.md `CLI Download.Contents` (depends on T002 and T011)
- [X] T016 [US4] In the `release` job of `.github/workflows/ci.yml`, package the CLI and the desktop app in
  the same way, as described in plan.md under "Packaging". Follow data-model.md `CLI Download.Folder`. Keep
  the names of all four downloads, and the contents of the desktop app's (depends on T015)
- [X] T017 [US4] Follow "Publish" in quickstart.md, including the missing file. Then run the packaging
  commands from `.github/workflows/ci.yml` on Linux, with stand-in files. Confirm the layout in
  contracts/documents.md, that `dice` is executable, and that extracting beside an existing `README.md`
  leaves that file unchanged (depends on T016)
- [X] T018 [P] [US4] Add the "Use with an AI agent" section to `src/RollModel.Cli/README.md`, with the steps in
  research.md section 4 for PowerShell and Bash, and its link in the contents list (depends on T010 and T011)
- [X] T019 [P] [US4] Update the contents and layout of the CLI downloads in
  `specs/002-versioned-releases/contracts/release.md` and `specs/002-versioned-releases/data-model.md`
- [X] T020 [P] [US4] Update the expected contents of `publish/cli` in
  `specs/001-dice-roller-cli/quickstart.md`
- [X] T021 [P] [US4] Under `[Unreleased]` in `CHANGELOG.md`, add the guide and the skill, and say that `dice`
  is now inside a `dice-<version>` folder in its download

**Checkpoint**: Pull requests publish both documents with `dice`, and the release job packages them.

---

## Phase 7: User Story 5 - Keep the documents correct (Priority: P3)

**Goal**: The constitution says which documents to update when `dice` changes.

**Independent Test**: Read the constitution, and check that it names the documents to update when `dice`
changes.

- [X] T022 [US5] In `.specify/memory/constitution.md`, confirm that version 2.1.0 has the rule required by
  FR-024, and remove the temporary Sync Impact Report comment

---

## Phase 8: Polish & Verification

**Purpose**: Prove the whole feature. T026 needs a published release.

- [X] T023 Work through "Check the documents" in quickstart.md for `src/RollModel.Cli/README.md`,
  `skills/dice/SKILL.md`, and `README.md`, including the checks made by reading, and fix any problems
  (depends on T001 to T022)
- [ ] T024 Run the four build and test commands in `specs/001-dice-roller-cli/quickstart.md`. Then, once the
  maintainer agrees, open a pull request and confirm that `.github/workflows/ci.yml` passes on both
  platforms (depends on T023)
- [ ] T025 With the maintainer, follow "Try the documents as a user" in quickstart.md on Windows and Linux,
  using `src/RollModel.Cli/README.md` as published,
  including the timings for SC-001 and SC-009 (depends on T017 and T018)
- [ ] T026 After the next release, follow "Check the downloads" in quickstart.md, against the layout in
  `specs/002-versioned-releases/contracts/release.md` (depends on T024)

---

## Dependencies & Execution Order

### Phase dependencies

```text
Setup → US1 → US2 ─┬→ US4 → Polish
Setup → US3 ───────┘
US5 ─────────────────────→ Polish
```

- **US1** starts the guide, and **US2** completes it.
- **US3** needs only T001, except for T013, which edits `README.md` after US2.
- **US4** needs both documents to exist.
- **US5** needs nothing else.

### Parallel opportunities

- **US1**: T003 can run alongside T002.
- **US3**: T011 and T012 can run alongside all of US1 and US2.
- **US4**: T018 to T021 edit different files, and can run alongside T015 to T017.
- **US5**: T022 can run at any time.

### Parallel examples

```text
US1:        T002 in the guide, and T003 in README.md
US2 + US3:  T004 → T005 → T006 → T007 → T008 → T010 in the guide, and T011 → T012 in the skill
US4:        T015 → T016 → T017, with T018, T019, T020, and T021
```

---

## Implementation Strategy

### MVP first

Complete Setup and User Story 1. This gives newcomers a guide that is enough for simple rolls.

### Incremental delivery

1. Add User Story 2, so that every option is documented.
2. Add User Story 3, so that agents can use `dice`.
3. Add User Story 4, so that both documents reach people without the repository.
4. Finish User Story 5, then verify everything.

Merge everything in one pull request, because the new install steps are right only once the download has
its new layout. T026 waits for the next release.

Commit after each task or small group of related tasks, using Conventional Commits.
