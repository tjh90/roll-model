# Implementation Plan: CLI README and Agent Skill

**Branch**: `claude/cli-readme-agent-skill-bb7704` | **Date**: 2026-12-26 | **Spec**:
[spec.md](./spec.md)

## Summary

Write two documents: a full guide to `dice` for people, and one skill file that tells any agent how to run
it. Both are added to the CLI's downloads, which now hold a `dice-<version>` folder like the desktop app's.
The root README keeps a short introduction and links to the guide. No program code changes. See
[research.md](./research.md) for the reasoning.

## Technical Context

**Language/Version**: Markdown; one change each to an MSBuild project file and a GitHub Actions workflow.
C# on .NET 11 (SDK 11.0.101) is unchanged.

**Primary Dependencies**: None added. The skill follows the open Agent Skills format.

**Storage**: N/A

**Testing**: The existing CI checks, which also fail if a document is missing from the published CLI.
Examples, links, and agent trials are checked by hand with the [quickstart](./quickstart.md).

**Target Platform**: Windows x64 and Linux x64, in PowerShell and Bash. The skill is tested with Claude
Code.

**Project Type**: Documentation and release packaging for an existing command-line program

**Performance Goals**: First roll within 3 minutes (SC-001), and skill added within 2 minutes (SC-009)

**Constraints**: The skill has fewer than 500 lines and 5,000 tokens. Both documents work without the rest of the
repository. The skill describes only how `dice` works, not how an agent should behave.

**Scale/Scope**: Two new documents covering 14 options, and small updates to eight existing files

## Constitution Check

*Checked before research and again after design, against version 2.1.0. All gates pass.*

| Principle | Status | How the design complies |
|-----------|--------|-------------------------|
| I. One Core, Thin Front Ends | Pass | No dice logic changes. |
| II. Windows and Linux Parity | Pass | Examples are run in both shells. Steps that differ are given separately. Both downloads have the same layout. |
| III. Tests Ship with Behaviour | Pass | `dice` does not change. Every pull request runs the changed publish step. |
| IV. Automated Quality Gates | Pass | The existing gates are unchanged and still apply. |
| V. Simplicity and Existing Tooling First | Pass | One file per document, an open format, and one packaging loop instead of two separate steps. |
| VI. Privacy and Security by Default | Pass | Labels are shown in a form that a shell cannot run. Nothing is collected or sent. |

| Constraint | Status | How the design complies |
|------------|--------|-------------------------|
| Spec Kit sequence and Conventional Commits | Pass | Followed. |
| Documentation updated with user-visible changes | Pass | The new layout is described in every document that mentions the old one. |
| `dice` help, README, and skill updated together | Pass | `dice` does not change. This feature creates the two documents that the rule names. |
| Changelog entry | Pass | Added under `[Unreleased]`. |
| GPL-3.0 compatible licences | Pass | No dependency is added. |

## Project Structure

### Documentation (this feature)

```text
specs/004-cli-readme-agent-skill/
├── spec.md
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── documents.md
├── checklists/
│   └── requirements.md
└── tasks.md             # Created later by /speckit-tasks
```

### Source Code (repository root)

```text
.github/workflows/ci.yml                     # Changed: packages both programs in the same way
.specify/memory/constitution.md              # Changed: version 2.1.0
CHANGELOG.md                                 # Changed: new entries under [Unreleased]
README.md                                    # Changed: shorter CLI section, new install steps, link to the guide
skills/
└── dice/
    └── SKILL.md                             # New: the agent skill
src/RollModel.Cli/
├── README.md                                # New: the guide
└── RollModel.Cli.csproj                     # Changed: publishes both documents
specs/001-dice-roller-cli/quickstart.md      # Changed: contents of publish/cli
specs/002-versioned-releases/
├── contracts/release.md                     # Changed: contents and layout of the CLI downloads
└── data-model.md                            # Changed: contents of a download
```

**Structure Decision**: The guide sits beside the program that it describes. The skill sits at the root,
because it is for agents outside this repository. No project is added.

## Design

What each document must contain, and the layout of the downloads, are in
[contracts/documents.md](./contracts/documents.md).

### Guide

It goes from simple to detailed: install, first roll, dice strings, options, how rules combine, output,
errors, common rolls, then use with an AI agent. A contents list at the top links to every option, which
meets SC-006. Each option has the same parts in the same order, so that readers can scan it.

Commands and their output are in separate code blocks, so that a command can be copied without its result.

### Skill

It is written for quick reading by an agent: tables for options, limits, and D&D situations, with one
example of each output format. It states facts about `dice`, and gives no advice on when to roll or what to
do with a result.

It repeats some of the guide on purpose, because each must work alone (FR-014 and FR-029). The constitution
rule covers keeping them in step.

### Packaging

The CLI project copies both documents to its publish folder. The release job then puts `cli` and `desktop`
into their versioned folders, removes debug symbols, and archives both with the same commands. The names of
the downloads do not change.

### Root README

The CLI install steps move to the guide, apart from a minimal version with the new folder. The table of
example commands also moves. One example with output stays, with links to the guide and the skill.

## Risks

- **Scripts that extract the old layout will need a change**: `dice` moves into a folder. The changelog says
  so. The only release so far is 1.0.0, and only the maintainer uses it.
- **The final archives are made only during a release**: this is already the case. The layout was tested
  with stand-in files, and the release fails before publishing if a step fails.
- **The documents could still drift**: nothing automatic compares them with `dice`. The maintainer accepted
  this in favour of the constitution rule.
- **An agent may not choose the skill by itself**: this depends on the agent. The quickstart tests it with
  Claude Code, and the description can be adjusted if it fails.

## Complexity Tracking

No constitution violations to justify.
