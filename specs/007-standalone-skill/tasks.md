# Tasks: Standalone Agent Skill

**Input**: Design documents from `specs/007-standalone-skill/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Revised 2026-12-31**: T017 to T019 replace the install commands and the instruction to ask, which T003, T005 to T009,
and T014 added. The earlier tasks are kept as a record.

**Tests**: No automated tests are added, because `dice` does not change. The checks in quickstart.md are run by hand.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files from the other tasks in its phase
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md`, `quickstart.md`, and `contracts/` mean the files in
  `specs/007-standalone-skill/`, unless another path is given.
- "The guide" is `src/RollModel.Cli/README.md`, and "the skill" is `skills/dice/SKILL.md`.

---

## Phase 1: Setup

**Purpose**: Let CI run on this branch

- [X] T001 Set `VERSION` to 2.1.1 in `.github/workflows/ci.yml`, because 2.1.0 is already released (research.md
  section 7)

---

## Phase 2: Foundational

**Purpose**: The rule that the rest of the work meets

- [X] T002 In `.specify/memory/constitution.md`, confirm that version 2.3.0 has the rule on installing the skill on its
  own, and remove the temporary Sync Impact Report comment

---

## Phase 3: User Story 1 - Get `dice` when it is missing (Priority: P1) 🎯 MVP

**Goal**: An agent with only the skill can find or install `dice`, then make a roll.

**Independent Test**: On Windows and on Linux, give an agent only the skill, on a machine without `dice`. Ask for a
roll, agree to the download, and check that the roll comes from `dice`.

- [X] T003 [US1] In `skills/dice/SKILL.md`, replace the section "Check that `dice` is available" with the text in
  contracts/standalone-skill.md, and update the `compatibility` field as it describes. Copy the commands exactly. Follow
  data-model.md `Version in the skill.Oldest version`, `Installed dice.Location`, `Installed dice.Contents`, and `Installed dice.Lifetime`
- [X] T004 [P] [US1] In `specs/004-cli-readme-agent-skill/contracts/documents.md`, update the skill's `compatibility`
  field and the row for its first section to match contracts/standalone-skill.md
- [X] T005 [US1] With the maintainer's agreement to the real download, follow "Check the install steps" in quickstart.md
  with the blocks in `skills/dice/SKILL.md`, on Windows and on Ubuntu. If a command has to change, change
  contracts/standalone-skill.md as well (depends on T003)

**Checkpoint**: The steps in the skill install a working `dice` from GitHub on both platforms.

---

## Phase 4: User Story 2 - Stay in control of downloads (Priority: P1, replaced on 2026-12-31)

**Goal**: Nothing is downloaded until the user agrees, and a refusal never leads to a made-up result.

**Independent Test**: Ask for a roll on a machine without `dice`, with an agent that is allowed to run commands. Check
that it asks before it downloads, and refuse.

T003 already adds the wording for this story, because the skill must never have the commands without it.

- [X] T006 [US2] In `skills/dice/SKILL.md`, check that the instruction to ask comes before both blocks of commands, and
  says what is downloaded, from where, and to where. Check that the last paragraph covers a refusal and a failure, and
  that nothing else goes beyond FR-011 (depends on T003)
- [X] T007 [P] [US2] In `specs/004-cli-readme-agent-skill/spec.md`, update FR-018, FR-019, and the edge case for a
  missing `dice`, to allow asking before a download and to require the install steps
- [X] T008 [US2] In `specs/004-cli-readme-agent-skill/contracts/documents.md`, add asking before a download to the
  exceptions in the list of what the skill does not say (depends on T004)
- [X] T009 [US2] With the maintainer, follow "Try the skill with an agent" in quickstart.md. If a trial fails, improve
  the wording of `skills/dice/SKILL.md` and repeat that row (depends on T005 and T006)

**Checkpoint**: An agent that can run any command still asks first, in 5 of 5 trials.

---

## Phase 5: User Story 3 - Add the skill without the download (Priority: P2)

**Goal**: A user adds only this skill, straight from the repository, in whichever way they prefer.

**Independent Test**: In an empty folder, add the skill from the repository with a public installer. Check that `dice`
is the only skill added, and that User Story 1 then works.

- [X] T010 [US3] Update "Use with an AI agent" in `src/RollModel.Cli/README.md`, as described in
  contracts/standalone-skill.md. Name no installer. Keep the steps for a download, and any links to the section
- [X] T011 [US3] Follow "Add the skill by itself" in quickstart.md, with `npx skills`. Check that the installed
  `SKILL.md` is the same as `skills/dice/SKILL.md` (depends on T003 and T006)

**Checkpoint**: The skill can be added without the rest of the repository or a `dice` download.

---

## Phase 6: Polish & Verification

**Purpose**: Keep the versions correct in future, and prove the whole feature

- [X] T012 [P] Add the sentence under "Release steps" in contracts/standalone-skill.md to step 1 in `README.md`
- [X] T013 [P] Add the same sentence to step 1 of "Making a release" in
  `specs/002-versioned-releases/contracts/release.md`
- [X] T014 [P] Under `[Unreleased]` in `CHANGELOG.md`, add the install steps, asking first, and that the skill can be
  added by itself. Merge them with the entries that are already there, so that none contradicts another
- [X] T015 Work through "Check the documents" in quickstart.md for `skills/dice/SKILL.md` and
  `src/RollModel.Cli/README.md`, and fix any problems (depends on T001 to T014)
- [X] T017 In `skills/dice/SKILL.md` and contracts/standalone-skill.md, replace the install commands and the instruction
  to ask with the file, the releases page, and the folder, as research.md section 9 describes
- [X] T018 Bring the other documents that T004 to T014 changed into line with T017 (depends on T017)
- [ ] T019 Follow "Try the skill with an agent" in quickstart.md again, in an ordinary session that is allowed to
  download (research.md section 10), then repeat T015 (depends on T017 and T018)
- [ ] T016 Run the four build and test commands in `specs/001-dice-roller-cli/quickstart.md`. Then, once the maintainer
  agrees, open a pull request and confirm that `.github/workflows/ci.yml` passes on both platforms (depends on T019)

---

## Dependencies & Execution Order

### Phase dependencies

```text
Setup → Foundational → US1 → US2 ─┬→ Polish
                     → US3 ───────┘
```

- **US1** adds the skill's new section, and **US2** checks it and tries it with an agent.
- **US3** changes only the guide. T011 waits for the skill's final wording.

### Parallel opportunities

- **US1**: T004 can run alongside T003.
- **US2**: T007 can run alongside T006.
- **US3**: T010 can run alongside US1 and US2.
- **Polish**: T012 to T014 edit different files.

### Parallel examples

```text
US1:        T003 → T005, with T004
US2:        T006 → T009, with T007 and T008
US3:        T010, alongside US1 and US2, then T011
Polish:     T012, T013, and T014, then T015 → T016
```

---

## Implementation Strategy

### MVP first

Complete Setup, Foundational, and User Stories 1 and 2. The trials of User Story 2 show whether the
instructions of User Story 1 work.

### Incremental delivery

1. Add User Story 3, so that people can add the skill without the download.
2. Finish the release steps and the changelog, then verify everything.

Merge everything in one pull request, with the amendment to the constitution.

Commit after each task or small group of related tasks, using Conventional Commits.
