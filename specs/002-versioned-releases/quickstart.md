# Quickstart: Versioned Releases and Dependency Updates

How to confirm that releases and dependency updates meet the [specification](./spec.md). Formats are
defined in [contracts/release.md](./contracts/release.md).

## Prerequisites

- The build prerequisites in the [CLI quickstart](../001-dice-roller-cli/quickstart.md)
- Permission to change the settings of the GitHub repository

## Before merging

Run these from the repository root, in PowerShell or Bash. Use `linux-x64` on Linux.

```text
dotnet restore
dotnet run --no-restore --project src/RollModel.Cli -- --version
dotnet publish src/RollModel.Cli --no-restore -c Release -r win-x64 -o publish/cli -p:Version=1.0.0-dev.1
./publish/cli/dice --version
dotnet publish src/RollModel.Cli --no-restore -c Release -r win-x64 -o publish/cli -p:Version=1.0.0 -p:IncludeSourceRevisionInInformationalVersion=false
./publish/cli/dice --version
```

Expected: the restore succeeds. The first version starts with `0.0.0-dev`, the second starts with
`1.0.0-dev.1+`, and the third is exactly `1.0.0`.

The pull request's own checks also build and test the executables on both platforms. Their version is
`1.0.0-dev.<run number>`, with the run number shown in GitHub Actions.

## Repository settings

In the repository's settings on GitHub, turn on:

- release immutability;
- Dependabot alerts, Dependabot security updates, and automatic dependency submission;
- required checks on `main`, if the GitHub plan allows it.

## Check that a release can be refused

Run the CI workflow with the **release** option turned on for each case. Expected: no new release
or tag appears.

| Case | When to try it | Result |
|------|----------------|--------|
| Started from another branch | Once the option is on `main` | The release job is skipped |
| The version already exists | After releasing 1.0.0, by running it again | The version check fails, and nothing is built |

Then run it on `main` with the option left off. Expected: the checks pass and nothing is published.

A failing check on one platform (FR-005) does not need a deliberate failure on `main`. Confirm in
`ci.yml` that the release job needs the build job, which covers both platforms.

## Publish 1.0.0

1. Check that the date of the 1.0.0 entry in `CHANGELOG.md` is right. Correct it through a pull
   request if not.
2. Run the CI workflow on `main` with the **release** option turned on.
3. Open the release. Expected: it is marked immutable, its tag is on the commit that was tested, it
   has one download for each platform, and its notes match the changelog.
4. On a machine without .NET, download and extract each file, then run `dice --version` and
   `dice 1d20+5`. Expected: `1.0.0`, then a roll.

5. Run the CI workflow on `main` with the option left off. Expected: it fails, because 1.0.0 is now
   released.
6. Increase `VERSION` through a pull request. Expected: its checks pass.

Time the hands-on steps for SC-001 (5 minutes), and step 4 for SC-002 (2 minutes).

## Check dependency updates

Dependabot starts once its configuration is on `main`.

1. In the repository's Dependabot page, under **Insights** and then **Dependency graph**, check that
   `nuget`, `dotnet-sdk`, and `github-actions` have each run without errors.
2. On the first .NET update, check that every check ran without further changes or approval.
3. Check that the update's title starts with `build(deps)`, and that nothing merged by itself.
4. In the dependency graph, check that `System.CommandLine` appears with its exact version. If it does
   not, vulnerability alerts are not working, and the fallback in the [plan's
   risks](./plan.md#risks) applies.
