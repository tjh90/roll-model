# Implementation Plan: Standalone Agent Skill

**Branch**: `claude/agensi-hosting-inquiry-8da95f` | **Date**: 2026-12-30 | **Spec**: [spec.md](./spec.md)

## Summary

Say in the agent skill how to install `dice`, so that it works without the rest of the download. The agent downloads the
latest release to `~/.local/bin`, without being told to ask first. The guide says where the skill is, so that people can
add it by itself with an installer of their choice. No program code changes. See [research.md](./research.md) for the
reasoning, including what changed on 2026-12-31.

## Technical Context

**Language/Version**: Markdown. C# on .NET 11 (SDK 11.0.101) is unchanged.

**Primary Dependencies**: None added. `npx skills` is used by hand, for testing only.

**Storage**: One program file in the user's `~/.local/bin`

**Testing**: The existing CI checks. Adding the skill and agent trials are checked by hand with the
[quickstart](./quickstart.md).

**Target Platform**: Windows x64 (Windows PowerShell 5.1 and PowerShell 7) and Linux x64 (Bash). The skill is tested
with Claude Code.

**Project Type**: Documentation for an existing command-line program

**Performance Goals**: A roll within 2 minutes (SC-001), and the skill added within 2 minutes (SC-005)

**Constraints**: The skill has fewer than 500 lines and 5,000 tokens. Installing needs no administrator
rights and leaves the `PATH` alone.

**Scale/Scope**: One section of the skill, one section of the guide, and small updates to seven other files

## Constitution Check

*Checked before research and again after design, against version 2.3.0. All gates pass.*

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | No dice logic changes. |
| II. Windows and Linux Parity | Pass | The skill names the file for each platform, and one place for both. |
| III. Tests Ship with Behaviour | Pass | `dice` does not change. The skill's text is tried with agents. |
| IV. Automated Quality Gates | Pass | The existing gates are unchanged and still apply. |
| V. Simplicity and Existing Tooling First | Pass | The agent uses tools that each system already has. The skill suits existing public installers. |
| VI. Privacy and Security by Default | Pass | The download is an official release over a secure connection, and the program does not use the network. The agent's own settings decide whether the user is asked. |

| Constraint | Status | How the design complies |
|------------|--------|-------------------------|
| Skill usable on its own | Pass | This feature meets the rule added in 2.3.0. |
| Spec Kit sequence and Conventional Commits | Pass | Followed. |
| Documentation updated with user-visible changes | Pass | The guide, the changelog, and earlier contracts are updated together. |
| General tabletop wording | Pass | The new text names no game. |
| Changelog entry and version | Pass | Added under `[Unreleased]`, for 2.1.1. |
| GPL-3.0 compatible licences | Pass | No dependency is added. |

## Project Structure

### Documentation (this feature)

```text
specs/007-standalone-skill/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── standalone-skill.md
├── checklists/
│   └── requirements.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
.github/workflows/ci.yml                     # Changed: VERSION is 2.1.1
.specify/memory/constitution.md              # Changed: version 2.3.0
CHANGELOG.md                                 # Changed: entries under [Unreleased]
README.md                                    # Changed: release step 1
skills/dice/SKILL.md                         # Changed: finding and installing dice
src/RollModel.Cli/README.md                  # Changed: "Use with an AI agent"
specs/002-versioned-releases/
└── contracts/release.md                     # Changed: release step 1
specs/004-cli-readme-agent-skill/
├── spec.md                                  # Changed: FR-018, FR-019, and the edge case for a missing dice
└── contracts/documents.md                   # Changed: the skill's fields and first section
```

**Structure Decision**: No file is added outside the specification. The instructions stay in `SKILL.md`, so that the skill
is still one file.

## Design

The exact text is in [contracts/standalone-skill.md](./contracts/standalone-skill.md), and the states that it covers are
in [data-model.md](./data-model.md).

- **Finding `dice`**: The agent tries the `PATH`, then the place where the skill puts it. The version decides whether it
  can be used.
- **Installing**: The skill names the file, the releases page, and the folder. The agent works out the commands.
- **Adding the skill**: The guide gives the location and the name of the skill, and names no installer.
- **Upkeep**: The oldest version is in one section of the skill. The release steps say when to raise it.

## Risks

- **An agent may ask first anyway, or be stopped by its settings**: the skill does not control that.
- **An agent may choose poor commands**: the skill gives none, so results can differ between agents. The version check
  shows whether `dice` works.
- **A later release may not suit the skill**: the skill says that `dice --help` is right for the installed version.
- **Older Linux systems cannot run `dice`**: version 2.1.0 needs glibc 2.34 or later, which Ubuntu has had since 22.04.
  On anything older, `dice` does not start, and the agent says why. This is already true of the download.
- **Another program called `dice`**: the check for a version number should reveal it.
- **CI fails until `VERSION` is raised**: 2.1.0 is already released, so this pull request raises it.

## Complexity Tracking

No constitution violations to justify.
