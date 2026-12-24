# Implementation Plan: Versioned Releases and Dependency Updates

**Branch**: `claude/cli-release-strategy-c3bd9c` | **Date**: 2026-12-24 | **Spec**:
[spec.md](./spec.md)

## Summary

The maintainer describes changes in `CHANGELOG.md` as they are made. To release, they set the new
version in `ci.yml` and the changelog through a pull request, then run the normal pipeline on `main`
with its **release** option turned on. After every check passes on Windows and Linux, the pipeline
tags that commit and publishes the tested downloads with the changelog entry as the notes. Dependabot
proposes updates weekly. The NuGet lock files are removed, because they add upkeep without changing
which packages are used. See [research.md](./research.md) for the reasoning.

## Technical Context

**Language/Version**: One GitHub Actions workflow, with short PowerShell and Bash steps; C# on .NET 11
(SDK 11.0.101) is unchanged

**Primary Dependencies**: GitHub CLI (preinstalled on GitHub's runners), Dependabot, and the official
`actions/upload-artifact` v7 and `actions/download-artifact` v8. Nothing new is shipped to users.

**Storage**: GitHub Releases

**Testing**: The existing checks, including the smoke examples on the published executable

**Target Platform**: Windows x64 and Linux x64

**Project Type**: Release automation for an existing command-line program

**Performance Goals**: At most 5 minutes of hands-on time per release (SC-001)

**Constraints**: Private repository; no stored credentials; nothing is published unless every check
passes on both platforms

**Scale/Scope**: One maintainer and one component now, with a second component when the UI ships

## Constitution Check

*Checked before research and again after design, against version 1.2.0. All gates pass.*

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | No dice logic changes. |
| II. Windows and Linux Parity | Pass | Both platforms are built and tested the same way, and one failing stops the release. |
| III. Tests Ship with Behaviour | Pass | The published executables run the smoke examples on every pull request. |
| IV. Automated Quality Gates | Pass | Releases and pull requests run the same pipeline, so they cannot drift apart. |
| V. Simplicity and Existing Tooling First | Pass | Uses the GitHub CLI and Dependabot, and removes the lock files. |
| VI. Privacy and Security by Default | Pass | No stored secrets. Write access is limited to the jobs that need it. |

| Constraint | Status | How the design complies |
|------------|--------|-------------------------|
| Pinned SDK and central versions | Pass | Unchanged. Dependabot updates them through pull requests. |
| Changes reach `main` through a pull request | Pass | This includes changelog entries and dependency updates. |
| Semantic version and changelog entry per release | Pass | The pipeline refuses to release without both. |
| GPL-3.0 compatible licences | Pass | No new dependency is distributed. |

## Project Structure

### Documentation (this feature)

```text
specs/002-versioned-releases/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── release.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
.github/
├── dependabot.yml               # New: weekly checks for NuGet, the SDK, and actions
└── workflows/
    └── ci.yml                   # Changed: version number, packaging, and optional release
CHANGELOG.md                     # New
Directory.Build.props            # Changed: local version of 0.0.0-dev; no lock files
README.md                        # Changed: download, run, release, and restore instructions
specs/001-dice-roller-cli/
└── quickstart.md                # Changed: restore instructions
src/*/packages.lock.json         # Removed
tests/*/packages.lock.json       # Removed
```

**Structure Decision**: Everything uses GitHub's standard locations. No project is added.

## Design

The formats and rules are in [contracts/release.md](./contracts/release.md).

### Versioning

The release version is set once, as `VERSION` at the top of `ci.yml`. The tag, release name, and file
names of a release all come from it. A release run fails if the changelog has no entry for it.

Other CI builds add a suffix, `<VERSION>-dev.<run number>`, which ranks before the release. Every run
fails if `VERSION` has already been released, so it must be increased after each release. Development
versions therefore always rank after the last release.

Local builds do not read `ci.yml`. `Directory.Build.props` sets them to `0.0.0-dev`, which never needs
updating.

### Pipeline (`ci.yml`)

It still runs for pull requests and pushes to `main`. It can now also be started by hand, with a
**release** option that is off by default.

1. **Version**: check that `VERSION` is not already released. For a release, also check that the
   changelog has an entry for it. If either check fails, nothing else runs.
2. **Build and test**, on each platform: after the existing build and tests, publish the executable with
   its version and run the smoke examples. For a release, keep the executable.
3. **Release**, for a release from `main` only: package the tested executables, then run
   `gh release create` with the changelog entry as the notes.

The release job is the only one that can write to the repository. `gh release create` uploads to a
draft, then publishes it and creates the tag on the commit that was tested. It refuses a version that
is already released. A failed run therefore leaves neither a tag nor a release.

Packaging happens only in a release run, so a packaging fault would first appear there, before anything
is published.

### Dependency updates

- `dependabot.yml` covers `nuget`, `dotnet-sdk`, and `github-actions` weekly. Each has one group for
  minor and patch updates, so major updates stay separate. Commits use the `build` prefix with a
  scope.
- Each update changes one file: `Directory.Packages.props`, `global.json`, or a workflow. The normal
  checks run on it without any extra automation.

### Adding the UI later

The UI is built in the same job and packaged in the same release step. Names already include the
component, and the version is shared, so nothing else changes.

### Repository settings

The maintainer must change these by hand:

| Setting | Needed for |
|---------|------------|
| Release immutability | FR-006 |
| Dependabot alerts and security updates | FR-027 |
| Automatic dependency submission | FR-027 |
| Required checks on `main`, if the GitHub plan allows it | FR-025 |

GitHub offers rulesets for private repositories only on paid plans. Without one, not merging a
failing pull request relies on the maintainer.

## Risks

- **Vulnerability alerts may not work yet (FR-027)**: GitHub documents automatic dependency
  submission for .NET 8 to 10, not .NET 11. If alerts do not work, a fix is still proposed by the
  weekly check, and CI still fails on known vulnerabilities whenever it runs. The quickstart includes
  a check for this.
- **Dependabot cannot be tested before merging**: it reads its configuration only from `main`. The
  quickstart covers what to check after the first run.

## Complexity Tracking

No constitution violations to justify.
