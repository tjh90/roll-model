# Research: Dice Roller Core and CLI

**Date**: 2026-12-24 | **Plan**: [plan.md](./plan.md)

Findings marked *tested* were confirmed in a throwaway project on Windows with .NET SDK 11.0.101.
Nothing has been tested on Linux yet; CI will be the first check.

## 1. Command-line parsing

- **Decision**: System.CommandLine 3.0.1 (MIT), with its error handling replaced.
- **Rationale**: It is Microsoft's own parser, works with Native AOT, and generates the help text.
  Its defaults conflict with the specification in the ways below, and each has a small fix
  (*tested*).

  | Default behaviour | Requirement | Fix |
  |-------------------|-------------|-----|
  | Prints help to standard output after an error | FR-027 | Write `ParseResult.Errors` to standard error and exit before invoking |
  | Accepts a flag given twice | FR-026 | Reject any flag whose `IdentifierTokenCount` exceeds 1 |
  | Accepts `--json false` | FR-026 | Give flags an arity of zero |
  | Treats `@name` as a file to read, even in a label | FR-026 | Set `ResponseFileTokenReplacer` to null |
  | Names .NET types when a number is malformed | FR-019 | Use a custom parser for whole numbers |

- **Alternatives considered**: Spectre.Console.Cli adds rich terminal output that is not needed.
  Hand-written parsing would go against Principle V.

## 2. Randomness

- **Decision**: `RandomNumberGenerator.GetInt32(1, sides + 1)`.
- **Rationale**: It meets FR-013 and FR-014, has no seed to misuse, avoids modulo bias, and is
  documented as [supported in browser
  WebAssembly](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.randomnumbergenerator?view=net-11.0).
- **Alternatives considered**: `System.Random` is fair, but later rolls can in principle be worked
  out from earlier ones, which FR-014 forbids.

## 3. Repeatable tests

- **Decision**: `DiceRoller` takes an optional `Func<int, int>` that returns a face for a number of
  sides. Tests pass scripted faces. The CLI always uses the secure default.
- **Rationale**: This is the smallest way to satisfy Principle III. No option or environment
  variable reaches it, so FR-015 holds.
- **Alternatives considered**: An interface adds a type for a single method. A seeded generator
  makes tests repeatable, but hides which faces are being tested.

## 4. Packaging

- **Decision**: One Native AOT executable per platform (`win-x64` and `linux-x64`).
- **Rationale**: It is the smallest and fastest option, and users need nothing else installed.
  Average of 10 starts (*tested* on Windows):

  | Build | Size | Time per run |
  |-------|------|--------------|
  | Native AOT | 2.9 MB | 67 ms |
  | Self-contained single file | 80 MB | 194 ms |
  | Self-contained and trimmed | 14 MB | 615 ms, which misses SC-003 |

- **Consequences**: Each platform's executable must be built on that platform, with a C++ toolchain
  installed. JSON output must use source generation rather than reflection.
- **Alternatives considered**: A .NET tool package would require users to install the .NET SDK.

## 5. Testing

- **Decision**: xUnit.net v3 4.0.4 (Apache-2.0) on Microsoft.Testing.Platform, enabled in
  `global.json`. *Tested* with the .NET 11 SDK.
- **Rationale**: It is widely used and supports explicit tests, which run only on request.
- **Fairness (SC-004)**: A chi-squared test uses 100,000 rolls of each standard die. At the 99.9%
  level, seven fair dice would fail about once in 140 runs. CI therefore uses a much looser limit,
  with a false failure less than once in a million runs. An explicit test applies the 99.9% limit.
- **Alternatives considered**: MSTest and TUnit would also work, with no advantage here.

## 6. Quality gates

- **Decision**: Set nullable reference types, warnings as errors, the `latest-recommended`
  analysers, and code style checks in `Directory.Build.props`. CI also runs `dotnet format
  --verify-no-changes`.
- **Browser support**: Declaring `browser` as a supported platform in the core project makes the
  build fail when the core calls an API that does not work there (*tested* with `Console.ReadKey`).
- **Vulnerabilities**: NuGet audits direct and indirect packages during restore. With warnings as
  errors, a known vulnerability fails the build.

## 7. Reproducible builds

- **Decision**: Pin SDK 11.0.101 in `global.json` with roll-forward disabled, keep package versions
  in `Directory.Packages.props`, commit lock files, and restore in locked mode in CI.
- **Rationale**: The SDK adds its own AOT packages to the lock file. A different SDK patch would
  change them and [break a locked
  restore](https://learn.microsoft.com/en-us/dotnet/core/install/upgrade).
- **Consequences**: Everyone who builds the project needs that exact SDK. Updating it is a
  deliberate change that regenerates the lock files and fixes any new warnings.
- **Alternatives considered**: `latestFeature` and `latestPatch` would let builds use a newer SDK
  with no change to the repository. That can break the locked restore. A new feature band can also
  add analyser warnings, which fail the build.

## 8. Output encoding

- **Decision**: Set the console output encoding to UTF-8 at startup.
- **Rationale**: Without it, an accented label was corrupted when output was captured on Windows
  (*tested*), which breaks User Story 3. All other text output is plain ASCII.
