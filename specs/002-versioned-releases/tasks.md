# Tasks: Versioned Releases and Dependency Updates

**Input**: Design documents from `specs/002-versioned-releases/`

**Prerequisites**: [plan.md](./plan.md), [spec.md](./spec.md), [research.md](./research.md),
[data-model.md](./data-model.md), [contracts/](./contracts/), [quickstart.md](./quickstart.md)

**Tests**: Required by Principle III of the constitution. Here they are workflow steps that check the
real downloads, because no application code changes.

**Organization**: Tasks are grouped by user story, so that each story can be completed and checked
on its own.

## Format: `[ID] [P?] [Story] Description`

- **[P]**: Can run in parallel, as it touches different files and needs no unfinished task
- **[Story]**: The user story the task belongs to
- Paths are relative to the repository root. `data-model.md`, `quickstart.md`, and `contracts/` mean
  the files in `specs/002-versioned-releases/`, unless another path is given.

---

## Phase 1: Setup

**Purpose**: Remove the lock files, which would otherwise complicate every later step

- [X] T001 Remove `RestorePackagesWithLockFile` from `Directory.Build.props`, delete
  `src/RollModel.Core/packages.lock.json`, `src/RollModel.Cli/packages.lock.json`, and
  `tests/RollModel.Tests/packages.lock.json`, and change `dotnet restore --locked-mode` to
  `dotnet restore` in `.github/workflows/ci.yml`
- [X] T002 [P] Update the restore command in `README.md` and
  `specs/001-dice-roller-cli/quickstart.md`, and remove the quickstart's warning that leaving out
  `--no-restore` would change a lock file
- [X] T003 Run the four build and test commands in `specs/001-dice-roller-cli/quickstart.md`, and
  confirm that they pass and create no `packages.lock.json` (depends on T001 and T002)

---

## Phase 2: Foundational

**Purpose**: The version of local builds, and the changelog that describes each release

**User Stories 1 and 2 cannot begin until this phase is complete.** User Story 3 does not need it.

- [X] T004 [P] Set `Version` to `0.0.0-dev` in `Directory.Build.props`, then confirm that
  `dotnet run --project src/RollModel.Cli -- --version` prints the "Local" output in
  contracts/release.md under "Versions"
- [X] T005 [P] Create `CHANGELOG.md` in the format in contracts/release.md under "Changelog", with an
  empty `[Unreleased]` section and a dated 1.0.0 entry. Under `Added`, describe what the CLI can
  already do, in plain language, using `specs/001-dice-roller-cli/spec.md`

**Checkpoint**: Local builds are labelled as development builds, and the first release has its entry.

---

## Phase 3: User Story 1 - Publish and use a release (Priority: P1) 🎯 MVP

**Goal**: The maintainer runs the pipeline with one option and gets tested downloads for Windows and
Linux.

**Independent Test**: Publish a release, download each executable to a machine without .NET or the
source code, and check that it reports the right version and rolls dice.

- [X] T006 [US1] In `.github/workflows/ci.yml`, add a workflow-level `VERSION` of `1.0.0` and a
  `workflow_dispatch` trigger with a boolean `release` input that defaults to `false`
- [X] T007 [US1] In `.github/workflows/ci.yml`, add a development suffix to `VERSION` unless this is a
  release, following data-model.md `Build Version.Base` and `Build Version.Suffix` (depends on T006)
- [X] T008 [US1] In `.github/workflows/ci.yml`, publish the executable with that version, following
  data-model.md `Build Version.Commit` (depends on T007)
- [X] T009 [US1] In `.github/workflows/ci.yml`, confirm that the smoke examples still run in both shells
  against the published executable (depends on T008)
- [X] T010 [US1] In `.github/workflows/ci.yml`, upload the tested executable with
  `actions/upload-artifact@v7` for a release only (depends on T009)
- [X] T011 [US1] Add a `release` job to `.github/workflows/ci.yml` that runs only for a release from
  `main`, needs the build job, and is the only job with `contents: write`. It packages the executables,
  following data-model.md `Download.Component`, `Download.Version`, `Download.Platform`, and
  `Download.Contents`, and runs `gh release create`, following data-model.md `Release.Version`,
  `Release.Tag`, `Release.Source commit`, and `Release.Downloads` (depends on T010)
- [X] T012 [P] [US1] Add download and run instructions for Windows and Linux to `README.md`, before
  the build instructions, and link to `CHANGELOG.md`

**Checkpoint**: Pull requests test the published executables. The release option is ready to merge.

---

## Phase 4: User Story 2 - See what changed (Priority: P2)

**Goal**: Every release is described accurately, in the changelog and in its notes.

**Independent Test**: Publish two releases with a known set of changes between them, and check that
the changelog alone identifies every user-visible change and any breaking one.

- [X] T013 [US2] Add a `version` job to `.github/workflows/ci.yml` that the build job needs. It fails if a
  tag exists for `VERSION`. For a release, it also fails unless `CHANGELOG.md` has a dated heading for
  `VERSION`, following data-model.md `Changelog Entry.Version` and `Changelog Entry.Date` (depends on
  T011)
- [X] T014 [US2] In the `release` job of `.github/workflows/ci.yml`, use that entry's
  `Changelog Entry.Changes` in data-model.md as the notes, without its heading or the links at the end
  of the file, following data-model.md `Release.Notes` (depends on T013)
- [X] T015 [US2] Run the version, changelog, and release commands from `.github/workflows/ci.yml` locally,
  using a temporary Git remote and a stand-in for `gh`. Confirm the notes, and that
  a missing changelog entry and a released version are refused (depends on T014)
- [X] T016 [US2] Add a "Releasing" section to `README.md` that covers when to add a changelog entry,
  how to choose the version, and what to do if a release fails. Link to contracts/release.md for the
  steps and formats (depends on T012)

**Checkpoint**: A release cannot be published without an accurate entry, and the process is
documented.

---

## Phase 5: User Story 3 - Keep dependencies current (Priority: P2)

**Goal**: The maintainer receives tested pull requests for new dependency versions.

**Independent Test**: With an outdated dependency on `main`, check that a pull request to update it
appears and that every required check runs on it.

- [X] T017 [P] [US3] Create `.github/dependabot.yml` with weekly checks of `/` for `nuget`,
  `dotnet-sdk`, and `github-actions`. Give each one group for minor and patch updates, and the commit
  prefix `build` with the scope included. Keep the default cooldown (depends on T001)

**Checkpoint**: Dependabot starts once this reaches `main`. T024 checks the result.

---

## Phase 6: User Story 4 - Release the UI alongside the CLI (Priority: P3)

**Goal**: Adding the UI later will not change how existing downloads are named or versioned.

**Independent Test**: Review the release process to confirm that adding a component does not change
existing names or versions. A full test must wait for the UI.

- [X] T018 [US4] Review `.github/workflows/ci.yml` against "Adding the UI later" in plan.md. Confirm that the version is shared and
  that packaging happens in one place, and simplify it if not. Do not add UI steps or placeholders
  (depends on T014)

---

## Phase 7: Polish & Verification

**Purpose**: Prove the feature on GitHub. Tasks from T021 onwards happen after the pull request
passes, because GitHub offers the release option and starts Dependabot only once they are on `main`.

- [X] T019 Run "Before merging" in quickstart.md on Windows, and fix any failures
- [ ] T020 Open a pull request and confirm that `.github/workflows/ci.yml` passes on both platforms. Check in the
  log that the published version ends in `-dev.<run number>` (depends on T001 to T019)
- [ ] T021 Ask the maintainer to merge the pull request and change the settings listed in
  quickstart.md under "Repository settings" (depends on T020)
- [ ] T022 With the maintainer, try the first case in quickstart.md under "Check that a release can be
  refused", and a run with the option left off (depends on T021)
- [ ] T023 With the maintainer, follow "Publish 1.0.0" in quickstart.md, including the timings for
  SC-001 and SC-002, and then try the remaining refusal case (depends on T022)
- [ ] T024 Follow "Check dependency updates" in quickstart.md after Dependabot's first run. If
  vulnerability alerts do not work, record that in the "Risks" section of
  `specs/002-versioned-releases/plan.md` (depends on T021)

---

## Dependencies & Execution Order

### Phase dependencies

```text
Setup → Foundational → US1 → US2 → US4 → Polish
Setup → US3 ───────────────────────────→ Polish
```

- **US1** needs the local version default.
- **US2** adds the notes and the changelog check to US1's pipeline. Do not publish 1.0.0
  until it is complete.
- **US3** needs only T001, so that .NET updates do not fail on lock files.
- **US4** reviews the finished pipeline.

### Parallel opportunities

- **Setup**: T002 can run alongside T001.
- **Foundational**: T004 and T005 can run together.
- **US1**: T012 can run alongside T006 to T011, which all edit `ci.yml` and so run in order.
- **US3**: T017 can run at any time after T001.

### Parallel example: User Story 1

```text
Together:   T006 → T007 → T008 → T009 → T010 → T011 in ci.yml, and T012 in README.md
```

---

## Implementation Strategy

### MVP first

Complete Setup, Foundational, and User Story 1. This gives tested executables on every pull request
and an option that can publish them, but without release notes.

### Incremental delivery

1. Add User Story 2, so that releases describe themselves.
2. Add User Story 3, which is one file.
3. Review for User Story 4.
4. Merge everything in one pull request, then finish the checks on GitHub and publish 1.0.0.

Commit after each task or small group of related tasks, using Conventional Commits. Before each
commit, run the four build and test commands in `specs/001-dice-roller-cli/quickstart.md`.
