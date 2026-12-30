# Roll Model Constitution

Roll Model is a dice-rolling tool for tabletop play. It has three components: a shared core, a CLI,
and a graphical UI.

## Core Principles

### I. One Core, Thin Front Ends

- All dice logic (parsing, validation, rolling, and result calculation) MUST live in the shared
  core.
- The CLI and UI MUST obtain results from the core and MUST NOT reimplement its logic.
- The core MUST NOT depend on the CLI, the UI, or any presentation framework.
- Front ends MUST contain only input handling, presentation, and platform integration.

Rationale: the same roll must mean the same thing wherever it is made.

### II. Windows and Linux Parity

- Every component MUST build, run, and pass its tests on both Windows and Linux.
- The CLI MUST work from both PowerShell (`pwsh`) and Bash. Documented examples MUST be valid in
  both shells, or be given separately for each.
- Developer tooling and scripts MUST be runnable on both platforms.
- Platform-specific code MUST be isolated and MUST NOT change user-visible roll behaviour.

Rationale: parity is cheap to maintain from the start and expensive to retrofit.

### III. Tests Ship with Behaviour

- Every behaviour change MUST include automated tests in the same pull request.
- Every bug fix MUST include a regression test that fails without the fix.
- The core MUST accept a controllable source of randomness, so that tests of roll logic are
  deterministic.
- Tests MUST NOT be skipped or weakened to make a build pass.
- Tests MAY be written before or after the implementation.

Rationale: random output hides defects, so correctness must be shown by repeatable tests. Tests
should not be left to chance.

### IV. Automated Quality Gates

- CI MUST check formatting and run static analysis on all first-party code for every pull request.
- Formatting MUST be checked with `dotnet format`, and static analysis MUST use the built-in .NET
  analysers.
- Compiler warnings, formatting violations, and static analysis findings MUST fail the build.
- Every CI check MUST be runnable locally with the same configuration.
- Suppressions MUST be as narrow as possible and MUST state a reason in the code.

Rationale: machines should settle style and catch common defects, leaving reviewers to assess
design.

### V. Simplicity and Existing Tooling First

- Code MUST serve a requirement in the current specification. Speculative features, abstractions,
  and configuration MUST NOT be added.
- Well-supported, publicly available tooling MUST be preferred to a bespoke solution. A bespoke
  solution MUST have its justification recorded in the implementation plan.
- Any complexity beyond the simplest workable design MUST be justified in the implementation plan,
  including the simpler alternative that was rejected.

Rationale: every line and abstraction has a maintenance cost.

### VI. Privacy and Security by Default

- Personal data MUST NOT be collected, stored, or transmitted unless a specification requires it
  and states its purpose and retention.
- Secrets MUST NOT be committed to the repository or written to logs.
- All external input, including dice expressions, MUST be validated and subject to resource limits
  before evaluation. Input MUST NOT be executed as code.
- Dependencies, including indirect ones, MUST be scanned in CI, and known vulnerabilities MUST fail
  the build.
- Defaults MUST be the most secure and private option that still meets the specification.

Rationale: rolling dice needs little data and few privileges, so the software should ask for
neither.

## Technology & Licensing Constraints

- First-party code MUST be written in C# and target .NET 11. The project MUST move to a newer .NET
  release before support for its current one ends.
- The desktop UI MUST be built with Avalonia's own controls, not an embedded browser.
- Any web UI MUST use JavaScript only where C#, HTML, and CSS cannot meet a requirement, with the
  reason recorded in the implementation plan.
- The core, including its dependencies, MUST be able to run in a browser through WebAssembly.
- Nullable reference types and warnings as errors MUST be enabled for every project, including
  tests, through shared repository-level settings.
- The .NET SDK version MUST be pinned in the repository.
- New dependencies and toolchains MUST use a currently supported stable release, preferring the
  latest. An older release MUST have a recorded reason.
- Dependency versions MUST be managed in one central file.
- The project is licensed under GPL-3.0. Dependencies that are distributed or linked with it MUST
  have compatible licences.

## Development Workflow & Quality Gates

- Features MUST follow the Spec Kit sequence: specification, plan, tasks, then implementation.
- Each implementation plan MUST include a Constitution Check covering every Core Principle.
- Commit messages MUST follow the
  [Conventional Commits 1.0.0](https://www.conventionalcommits.org/en/v1.0.0/) specification.
- Changes MUST reach `main` through a pull request.
- A pull request MUST NOT be merged until all of these pass:
  - build and automated tests on Windows and Linux;
  - formatting checks and static analysis;
  - dependency vulnerability scanning.
- User-visible changes MUST update the relevant documentation in the same pull request.
- A change to the options, accepted values, output, or exit codes of `dice` MUST update its `--help`
  text, README, and agent skill in the same pull request, wherever they describe what changed.
- `CHANGELOG.md`, every README, the agent skill, the `dice` help text, and the text in the desktop app
  MUST describe rolls in general tabletop terms, by what a rule does. They MUST NOT name individual
  games, or the spells, features, or mechanics of one game, and the skill MUST NOT rely on the reader
  knowing any game's rules.
- The agent skill MUST be usable when installed on its own, without the repository or the rest of the
  `dice` download. It MUST state what it needs to run, and MUST give steps for getting `dice` from an
  official release on each supported platform.
- Every release MUST have a [semantic version](https://semver.org/spec/v2.0.0.html) and an entry in
  `CHANGELOG.md` describing its user-visible changes. The changelog MUST follow
  [Keep a Changelog 2.0.0](https://keepachangelog.com/en/2.0.0/).

## Governance

- **Authority**: This constitution takes precedence over other project practices. Conflicting
  specifications, plans, or code MUST be changed, or the constitution amended first.
- **Amendments**: Amendments MUST be made by pull request, state their rationale and effect on
  existing work, and be approved by the project maintainer. Breaking amendments MUST include a
  migration plan.
- **Versioning**: The constitution uses semantic versioning. MAJOR covers incompatible removals or
  redefinitions, MINOR covers new or materially expanded guidance, and PATCH covers clarifications.
- **Compliance**: Every plan and pull request MUST be checked against this constitution. An
  exception MUST be documented in the plan with its justification and approved by the maintainer.

**Version**: 2.3.0 | **Ratified**: 2026-12-24 | **Last Amended**: 2026-12-30
