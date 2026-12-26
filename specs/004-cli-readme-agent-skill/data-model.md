# Data Model: CLI README and Agent Skill

Nothing is stored in a database. These entities are files, or parts of them. What each must contain is in
[contracts/documents.md](./contracts/documents.md).

## CLI Guide

| Field | Rule |
|-------|------|
| Location | `src/RollModel.Cli/README.md`, and `README.md` in a CLI download |
| Option entries | Exactly one for each option in `dice --help` |
| Links | To its own headings, or full web addresses |

## Agent Skill

| Field | Rule |
|-------|------|
| Location | `skills/dice/SKILL.md`, in the repository and in a CLI download |
| Name | `dice`, the same as its folder |
| Description | 1 to 1,024 characters; says what the skill does and when it is useful |
| Body | Fewer than 500 lines and 5,000 tokens; covers only how `dice` works |

## Documented Example

Belongs to the guide or the skill.

| Field | Rule |
|-------|------|
| Command | One line that runs unchanged in PowerShell and Bash |
| Outcome | Accepted, or rejected on purpose to show an error |
| Output | Optional in the skill and in tables. If given, copied from a real run of the command. |

## CLI Download

Extends the Download entity in the [releases data model](../002-versioned-releases/data-model.md).

| Field | Rule |
|-------|------|
| Folder | One, named `dice-<version>` |
| Contents | One executable, one guide, and one skill, all from the release's source commit |
