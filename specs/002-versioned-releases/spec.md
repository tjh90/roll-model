# Feature Specification: Versioned Releases and Dependency Updates

**Feature Branch**: `claude/cli-release-strategy-c3bd9c`

**Created**: 2026-12-24

**Status**: Draft

**Input**: User description: "Now that we have an MVP for the CLI, I'd like to consider how to release
this. What are the best practises here? Should we maintain a CHANGELOG.txt? If so, should that be in
the constitution? The CLI exe and any future UI exe should both be included in the
release." Added later: "I'd also like to add dependabot CI at the same time"

## User Scenarios & Testing *(mandatory)*

For now the maintainer is the only person who publishes and downloads releases.

### User Story 1 - Publish and use a release (Priority: P1)

The maintainer decides that `main` is ready, chooses to release it, and gets a numbered release with
a ready-to-run `dice` executable for Windows and for Linux. They download the one they need and use
it without building anything.

**Why this priority**: Today the only way to get `dice` is to build it from source with a full
toolchain. This story alone delivers a usable release.

**Independent Test**: Publish a release, download each executable to a machine without .NET or the
source code, and check that it reports the right version and rolls dice.

**Acceptance Scenarios**:

1. **Given** `main` has passed all its checks, **When** the maintainer releases version 1.0.0,
   **Then** a release named for 1.0.0 is published with one CLI download for Windows and one for
   Linux.
2. **Given** a published release, **When** the maintainer downloads the executable for their platform
   and runs `dice 1d20+5`, **Then** it rolls without anything else being installed.
3. **Given** the executable from release 1.0.0, **When** the maintainer runs `dice --version`,
   **Then** it prints `1.0.0`.
4. **Given** a change that works on Windows but fails its checks on Linux, **When** the maintainer
   tries to release it, **Then** nothing is published for either platform and the failure is shown.
5. **Given** a change is merged to `main`, **When** the maintainer has not chosen to release,
   **Then** no release is published.

---

### User Story 2 - See what changed (Priority: P2)

Before updating, the maintainer reads the changelog to see what is new, what is fixed, and whether
anything will break the scripts or AI agents that call `dice`.

**Why this priority**: A release is usable without it, but updating safely depends on it.

**Independent Test**: Publish two releases with a known set of changes between them, and check that
the changelog alone identifies every user-visible change and any breaking one.

**Acceptance Scenarios**:

1. **Given** a new option was added since the last release, **When** the next one is published,
   **Then** the changelog entry for that version describes the option.
2. **Given** a field in the JSON output was renamed, **When** the next release is published, **Then**
   its entry marks the change as breaking and says what to do about it.
3. **Given** a published release, **When** the maintainer opens it, **Then** its notes match that
   version's changelog entry.
4. **Given** only internal changes such as refactoring, **When** the changelog is updated, **Then**
   they are not listed as user-visible changes.

---

### User Story 3 - Keep dependencies current (Priority: P2)

When a newer version of something the project depends on is available, the maintainer receives a pull
request that updates it. The usual checks show whether it is safe, and the maintainer decides whether
to merge it.

**Why this priority**: The constitution requires supported, vulnerability-free dependencies. CI
already fails when one is known to be vulnerable, but nothing proposes the fix. This story does not
depend on the others.

**Independent Test**: With an outdated dependency on `main`, check that a pull request to update it
appears and that every required check runs on it.

**Acceptance Scenarios**:

1. **Given** a newer stable version of a package, the .NET SDK, or a CI action, **When** the next
   scheduled check runs, **Then** a pull request proposes the update.
2. **Given** an update pull request, **When** it is opened, **Then** it runs the same required checks
   as any other pull request, without manual changes to it first.
3. **Given** an update that breaks a test, **When** its checks finish, **Then** the pull request
   shows the failure and `main` is unaffected.
4. **Given** an update whose checks all pass, **When** the maintainer has not merged it, **Then** it
   stays open.

---

### User Story 4 - Release the UI alongside the CLI (Priority: P3)

Once the UI exists, the maintainer publishes it in the same release as the CLI, under the same
version number, so that both are known to use the same dice rules.

**Why this priority**: There is no UI yet. Agreeing the rule now avoids renumbering or restructuring
releases later.

**Independent Test**: This can only be tested in full when the UI is built. Until then, review the
release process to confirm that adding a component does not change how existing downloads are named
or versioned.

**Acceptance Scenarios**:

1. **Given** the UI has been built and is ready to ship, **When** a release is published, **Then** it
   contains both the CLI and the UI for Windows and Linux, all with the same version.
2. **Given** only the CLI changed since the last release, **When** a release is published, **Then**
   the UI is still included, with the new version number.
3. **Given** the UI fails its checks, **When** the maintainer tries to release, **Then** neither the
   UI nor the CLI is published.

### Edge Cases

- **The version already exists**: the release is refused and the existing one is left unchanged.
- **A published release is faulty**: it is not altered. The fix is published under a new version.
- **Publishing fails part-way**: no incomplete release is presented as published, and the maintainer
  can try again with the same version.
- **There is nothing user-visible to release**: the maintainer can still release, for example to
  update a vulnerable dependency, and the changelog entry says why.
- **Several updates are available at once**: minor and patch updates of the same kind are combined, so
  that the maintainer is not flooded with pull requests.
- **An executable is built outside the release process**: its version makes clear that it is not an
  official release.

## Requirements *(mandatory)*

### Functional Requirements

**Publishing**

- **FR-001**: A release MUST be published only when the maintainer deliberately chooses to, and never
  as a side effect of merging a change.
- **FR-002**: A release MUST be made only from a commit on `main` for which every required check has
  passed.
- **FR-003**: Once started, building, checking, and publishing a release MUST need no manual steps
  other than the maintainer's approval.
- **FR-004**: The executables MUST be tested on their own platform before publication, using the
  documented examples. The executables tested MUST be the ones published.
- **FR-005**: A release MUST be all or nothing. If any component fails on any platform, nothing is
  published.
- **FR-006**: A published version MUST NOT be changed, replaced, or reused.
- **FR-007**: Each release MUST identify the exact source commit it was built from.

**Contents**

- **FR-008**: Every release MUST contain the CLI for Windows x64 and Linux x64.
- **FR-009**: From the first release in which the UI ships, every release MUST contain both the CLI
  and the UI for each supported platform.
- **FR-010**: Each executable MUST run without the user installing .NET or any other developer
  tooling.
- **FR-011**: Each download's name MUST show its component, version, and platform.

**Versioning**

- **FR-012**: Releases MUST use [Semantic Versioning](https://semver.org/), starting at 1.0.0.
- **FR-013**: All components in a release MUST share one version number.
- **FR-014**: For versioning purposes, the CLI's public interface MUST be its options, exit codes,
  and JSON output. The wording and layout of text output and error messages MUST NOT count.
- **FR-015**: A breaking change MUST increase the major version.
- **FR-016**: `dice --version` MUST print exactly the version of the release it came from. A build
  made outside the release process MUST NOT report a plain release version.

**Changelog**

- **FR-017**: The repository MUST hold one changelog, `CHANGELOG.md`, with an entry for every
  release, newest first, giving its version and date.
- **FR-018**: The changelog MUST follow [Keep a Changelog
  2.0.0](https://keepachangelog.com/en/2.0.0/). Each entry MUST describe the user-visible changes in
  plain language, grouped by type, such as added, changed, and fixed. Breaking changes MUST be
  marked and say what the user must do.
- **FR-019**: The maintainer MUST be able to review and edit an entry before it is published.
- **FR-020**: A release MUST NOT be published without a changelog entry for its version, and its
  release notes MUST match that entry.

**Documentation**

- **FR-021**: The README MUST explain how to download and run a release, and link to the changelog.
- **FR-022**: The repository MUST document how to publish a release.

**Dependency updates**

- **FR-023**: Dependabot MUST check for updates at least weekly, covering the project's packages, the
  pinned .NET SDK, and the actions used in CI.
- **FR-024**: Each available update MUST be proposed as a pull request that needs no further changes
  to the repository, and follows the project's commit message rules.
- **FR-025**: Update pull requests MUST pass the same required checks as any other change, and MUST
  NOT be merged without the maintainer's approval.
- **FR-026**: Minor and patch updates of the same kind MUST be combined into one pull request. Major
  updates MUST be proposed separately.
- **FR-027**: A fix for a known vulnerability MUST be proposed when it becomes available, without
  waiting for the scheduled check.
- **FR-028**: Dependency updates MUST NOT appear in the changelog unless they affect users, such as by
  fixing a vulnerability in a released executable.

### Key Entities

- **Release**: a published version of Roll Model, with its version, date, source commit, notes, and
  downloads.
- **Component**: a part of Roll Model that users run. The CLI is the only one today; the UI will be
  the second.
- **Download**: one component built for one platform. It belongs to exactly one release.
- **Changelog Entry**: the user-visible changes in one release, grouped by type.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: The maintainer spends no more than 5 minutes of hands-on time on a release, excluding
  time spent waiting for checks.
- **SC-002**: Starting from the release page, a user makes their first roll within 2 minutes on a
  machine with no developer tooling.
- **SC-003**: Every published release contains every shipped component for every supported platform,
  and every executable reports the version of its release.
- **SC-004**: Every published release has a changelog entry, and every breaking change is marked in
  one.
- **SC-005**: A failure in any check on either platform results in no release being published.
- **SC-006**: Every new stable version of a dependency is proposed within 11 days of its release,
  with no action from the maintainer.

## Assumptions

- The repository stays private, and only the maintainer downloads releases, using their existing
  access to it.
- Releases are published on the project's existing GitHub repository.
- The first version is 1.0.0, as chosen by the maintainer.
- The changelog is a Markdown file rather than `CHANGELOG.txt`, because that is the common convention
  and GitHub displays it with formatting and links.
- Changelog entries are written by hand, in the pull request that makes the change.
- The rule that releases are versioned and have a changelog entry is in the constitution from version
  1.2.0. The details stay in this specification.
- GitHub's vulnerability alerts and automatic security updates are repository settings that the
  maintainer must turn on. FR-027 depends on them, and on GitHub supporting .NET 11 for them.
- The form of the UI, such as a local browser app or a desktop window, will be decided in its own
  specification. That specification must meet FR-009, FR-010, and FR-013.

### Out of Scope

- Building the UI
- Sharing releases with other people. Before that happens, decide on repository access,
  licence notices in each download, and code signing to avoid Windows warnings.
- Installers, automatic updates, and package managers such as winget or apt
- Merging dependency updates automatically
- Platforms other than Windows x64 and Linux x64
- Publishing the core as a reusable library
- Pre-release channels and maintaining more than one version at a time
