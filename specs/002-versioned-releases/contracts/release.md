# Contract: Releases

What people and scripts can rely on in every release, and what the pipeline expects.

## Downloads

| Platform | File | Contents |
|----------|------|----------|
| Windows x64 | `dice-<version>-win-x64.zip` | `dice.exe` |
| Linux x64 | `dice-<version>-linux-x64.tar.gz` | `dice`, marked as executable |

- `<version>` has no `v` prefix, for example `dice-1.0.0-win-x64.zip`.
- The executable is at the top level of the archive.
- Other components follow the same pattern: `<component>-<version>-<platform>`.

## Versions

- Releases follow [Semantic Versioning 2.0.0](https://semver.org/spec/v2.0.0.html), and tags are `v<version>`.
- The public interface is the CLI's options, exit codes, and JSON output, as defined in the [CLI
  contract](../../001-dice-roller-cli/contracts/cli.md). Text output and message wording can change
  in any release.

| Change | Version to increase |
|--------|---------------------|
| Breaking | Major |
| New option or JSON field | Minor |
| Fix, or other change | Patch |

`dice --version` prints one line:

| Build | Output |
|-------|--------|
| Release | The version alone, such as `1.0.0` |
| Any other CI build | `<VERSION>-dev.<run number>+<commit>`, such as `1.2.0-dev.57+<commit>` |
| Local | `0.0.0-dev`, followed by `+<commit>` when built from a Git checkout |

`VERSION` is set in `ci.yml`. Every CI run fails if it has already been released.

Development builds are tested and then discarded, never published.

## Changelog

`CHANGELOG.md` follows [Keep a Changelog 2.0.0](https://keepachangelog.com/en/2.0.0/):

```markdown
# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/2.0.0/), and this project
adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

- `--explode` rolls another die when a die shows its highest face.

## [1.0.0] - 2026-12-24

### Added

- Roll dice from the command line with `dice`.

[Unreleased]: https://github.com/tjh90/roll-model/compare/v1.0.0...HEAD
[1.0.0]: https://github.com/tjh90/roll-model/releases/tag/v1.0.0
```

- Change types are `Added`, `Changed`, `Deprecated`, `Removed`, `Fixed`, and `Security`.
- A breaking change stays under its type, starts with `**Breaking:**`, and says what the user must
  do.
- Internal changes and routine dependency updates are left out. A dependency update that affects
  users is described by its effect.

## Making a release

1. In a pull request, check that `VERSION` in `.github/workflows/ci.yml` suits the changes. In
   `CHANGELOG.md`, rename `[Unreleased]` to that version with the date, add a new empty `[Unreleased]`
   section above it, and update the links at the bottom.
2. Merge it, then run the CI workflow on `main` with the **release** option turned on.
3. In a new pull request, increase `VERSION`. Every other CI run fails until this is merged.

The release notes are the changelog entry, without the links at the bottom of the file.

Nothing is published, and no tag is created, if:

- the changelog has no dated entry for `VERSION`;
- any check fails on either platform;
- that version has already been released;
- the run was started from a branch other than `main`. Its checks run, but the release job is skipped.
