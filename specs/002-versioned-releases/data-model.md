# Data Model: Versioned Releases and Dependency Updates

Nothing is stored in a database. These entities exist as files in the repository or on GitHub. Exact
formats are in [contracts/release.md](./contracts/release.md).

## Changelog Entry

One section of `CHANGELOG.md`.

| Field | Rule |
|-------|------|
| Version | A semantic version without a pre-release suffix, or `Unreleased` |
| Date | `YYYY-MM-DD`; required once there is a version |
| Changes | At least one, grouped by type |

- `Unreleased` is always first.
- **States**: *Unreleased* → *Ready* (a pull request adds the version and date) → *Released* (the
  release run succeeds).
- Only the latest version can be released.

## Release

| Field | Rule |
|-------|------|
| Version | Set in `ci.yml`, has a dated changelog entry, and is never reused |
| Tag | `v` followed by the version; created only when the release is published |
| Source commit | A commit on `main` that passed every check in the same run |
| Notes | The matching changelog entry |
| Downloads | One for each component and platform |

- **States**: *Checking* → *Published*, or *Checking* → *Failed*.
- *Failed* leaves no tag or release, so the same version can be tried again.
- *Published* is final. A fault is fixed by a new release.

## Build Version

The version that a build reports. Only a release's is published.

| Field | Rule |
|-------|------|
| Base | The version in `ci.yml`, which must not be released already |
| Suffix | None for a release; `-dev.<run number>` for any other CI build |
| Commit | Left out for a release; `+<commit>` for any other build from a Git checkout |

- Local builds use `0.0.0-dev` instead of a base and suffix.

## Download

| Field | Rule |
|-------|------|
| Component | `dice` now; the UI adds a second |
| Version | The same as its release |
| Platform | `win-x64` or `linux-x64` |
| Contents | One folder, holding an executable that reports the same version and the files that go with it |
