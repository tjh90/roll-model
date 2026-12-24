# Research: Versioned Releases and Dependency Updates

**Date**: 2026-12-24 | **Plan**: [plan.md](./plan.md)

Findings marked *tested* were confirmed on Windows with .NET SDK 11.0.101, in a copy of the
repository. The workflows have not been run yet.

## 1. Release process

- **Decision**: A changelog written by hand, and one pipeline that publishes with the GitHub CLI when
  it is started by hand with its release option turned on.
- **Rationale**: Releases go through exactly the same checks as every other change. Nothing, not even
  a tag, is created until they pass. It needs no third-party action or stored credential, and gives
  the best control over wording (FR-018, FR-019).
- **Consequences**: Someone must write each entry. This belongs in the pull request that makes the
  change, where the constitution already requires documentation updates.
- **Alternatives considered**:
  - A separate release workflow that calls the checks adds a second file for no benefit.
  - Starting from a pushed tag means the tag exists before the checks run, so a failure leaves a tag
    with no release.
  - [Release Please](https://github.com/googleapis/release-please-action) writes the changelog from
    commit messages, in a pull request that it keeps up to date. It is well supported and chooses the
    version number. However, commit messages are written for developers, and it needs a personal
    access token or an approval for checks to run on its pull request. It is worth reconsidering if
    releases become frequent.

## 2. Version numbers

- **Decision**: Set the release version in `ci.yml`. Other CI builds use `<VERSION>-dev.<run number>`.
  Every run fails once `VERSION` has been released. Local builds default to `0.0.0-dev` in
  `Directory.Build.props`.
- **Rationale**:
  - `dice --version` currently prints `1.0.0+<commit>`, which looks like a release (*tested*). With
    this change it printed `1.0.0` for a release build and `1.0.0-dev.58+<commit>` for a development
    build (*tested*).
  - A pre-release of the next version is the usual convention, and it shows where a build sits between
    releases. Failing once `VERSION` is released keeps that order correct without any calculation.
  - `git ls-remote --exit-code` finds out whether a tag exists without downloading the Git
    history (*tested* with a local remote).
  - The run number is short, sorts correctly, and leads to the run in GitHub Actions.
- **Consequences**:
  - The number also appears in the changelog, which must name each version. A release run fails if
    it is missing there.
  - After a release, every build fails until `VERSION` is increased, including Dependabot's. Pull
    requests that are already open must then be updated from `main`.
  - If GitHub cannot be asked about the tag, the check passes. `gh release create` still refuses a
    version that is already released.
  - Running a build again keeps its version. The run number restarts if the workflow is replaced by
    one with another file name.
  - On a pull request, the commit shown is GitHub's temporary merge commit, so the run number is the
    better way to find the build.
- **Alternatives considered**:
  - Reading the version from the changelog would remove that repetition, but the maintainer prefers
    to see the number in the pipeline.
  - Moving development builds to the next patch version automatically would avoid the failures after a
    release, but the maintainer prefers to be made to choose the next version.
  - Using the run number as the patch version would leave gaps, and would not restart at 0 for a new
    minor version.
  - A timestamp instead of the run number is longer, does not lead to the run, and changes when the
    same build is run again.
  - MinVer and Nerdbank.GitVersioning work out the version from Git history, which adds a dependency
    and takes the number out of the pipeline.

## 3. Packaging

- **Decision**: A `.zip` for Windows and a `.tar.gz` for Linux, each holding one executable.
- **Rationale**: A `.tar.gz` keeps the Linux executable permission, which a direct download loses.
  The file inside can be called `dice` while the download's name shows its version and platform.
- **Consequences**: Debug symbols are left out. A Linux Native AOT executable needs a system C
  library at least as new as the one it was built with, so very old distributions will not work.
- **Alternatives considered**: Publishing bare executables would need renaming and, on Linux,
  `chmod` after every download.

## 4. Preventing changes to releases

- **Decision**: Turn on GitHub's [immutable
  releases](https://docs.github.com/en/code-security/concepts/supply-chain-security/immutable-releases).
- **Rationale**: Once published, files and tags are locked, and a tag cannot be reused even if the
  release is deleted. GitHub recommends attaching files to a draft before publishing, which
  `gh release create` does itself.
- **Consequences**: The title and notes can still be edited, so typos can be fixed.

## 5. Lock files

- **Decision**: Remove the `packages.lock.json` files and restore normally. The constitution is
  amended to match.
- **Rationale**: They add upkeep without changing which packages this project uses.
  - `Directory.Packages.props` sets the version of each direct package. NuGet picks the lowest
    version that satisfies every requirement for the rest, so results do not drift when newer
    versions appear. The exact SDK version in `global.json` sets the compiler packages.
  - Restoring without the lock files gave identical versions for every package in all three projects,
    and every test passed (*tested*).
  - Dependabot does not reliably update them. Its [SDK
    updater](https://github.com/dependabot/dependabot-core/blob/main/dotnet_sdk/lib/dependabot/dotnet_sdk/file_updater.rb)
    changes only `global.json`, and its NuGet updater can [miss projects that use a package through a
    project reference](https://github.com/dependabot/dependabot-core/pull/16636). Either makes a
    locked restore fail with NU1004 (*tested* by simulating an older compiler version).
- **Consequences**:
  - A pull request no longer shows changes to indirect packages.
  - Restore no longer compares each package with a recorded hash. NuGet still checks package
    signatures, and nuget.org does not allow a published version to be replaced.
  - The vulnerability audit still fails the restore for a vulnerable indirect package (*tested*).
  - This replaces the lock file decision in the [first feature's
    research](../001-dice-roller-cli/research.md#7-reproducible-builds). The exact SDK pin stays.
- **When to reconsider**: If the project uses a package source other than nuget.org, or floating
  versions.
- **Alternatives considered**: Keeping the files would need an extra workflow to repair Dependabot's
  pull requests, and the maintainer's approval each time it did.

## 6. Dependabot timing

- **Decision**: Check weekly and keep Dependabot's default 3-day wait after a version is released.
- **Rationale**: The wait gives time for a malicious or broken version to be withdrawn, in line with
  Principle VI. It [does not apply to security
  updates](https://docs.github.com/en/code-security/reference/supply-chain-security/dependabot-options-reference).
- **Consequences**: An update can take up to 10 days to appear, so SC-006 allows 11 days.

## 7. Vulnerability alerts

- **Decision**: Turn on Dependabot security updates and automatic dependency submission, and verify
  that they work.
- **Rationale**: Without submission, GitHub [cannot tell which versions this project
  uses](https://github.com/dependabot/dependabot-core/issues/16053), because they are in
  `Directory.Packages.props`. A `.slnx` solution does not start submission either, but declaring
  `nuget` in `dependabot.yml` does.
- **Remaining uncertainty**: [GitHub's
  documentation](https://docs.github.com/en/code-security/reference/supply-chain-security/automatic-dependency-submission)
  lists .NET 8 to 10 only. It may not work for .NET 11 yet.
- **Alternatives considered**: A daily scheduled audit would detect vulnerabilities but not propose
  fixes. It can be added if the alerts turn out not to work.
