# Research: CLI README and Agent Skill

**Date**: 2026-12-26 | **Plan**: [plan.md](./plan.md)

Findings marked *tested* were confirmed in a scratch copy of the repository with .NET SDK 11.0.101, on
Windows 11 and on Ubuntu under WSL.

## 1. Where the guide lives

- **Decision**: `src/RollModel.Cli/README.md`.
- **Rationale**: A README beside the project it describes is the usual convention, and GitHub shows it
  when that folder is opened. It can be copied into the download without renaming.
- **Alternatives considered**: `docs/cli.md` would add a folder for one file, and would need renaming in
  the download. The root README was ruled out by the maintainer.

## 2. Skill format and location

- **Decision**: One file, `skills/dice/SKILL.md`, using only fields from the open
  [Agent Skills specification](https://agentskills.io/specification).
- **Rationale**: The specification requires the folder and the skill to have the same name, which must be
  lowercase. `dice` matches the command. A `skills` folder at the root is not tied to one agent.
- **Size**: The specification recommends fewer than 500 lines and 5,000 tokens, and loading extra files
  only when needed. The skill fits in one file, so an agent never needs a second read.
- **Alternatives considered**:

  | Option | Why not |
  |--------|---------|
  | `.claude/skills/dice` | Specific to Claude Code, and hidden among the Spec Kit skills. The skill is for agents outside this repository. |
  | Both locations | Two copies would drift apart. A symbolic link needs special permission on Windows. |
  | A separate reference file for JSON or errors | More files to install and read, for little saving |
  | A Claude Code plugin | Specific to one product, and needs a marketplace, which is out of scope |

## 3. Skill content that needs care

- **Description**: Limited to 1,024 characters by the specification. It says what the skill does, then
  when it is useful, with words such as "attack roll" and "saving throw". It does not say that agents must
  use it, because of FR-018.
- **Substitution**: Claude Code replaces `$ARGUMENTS`, and `$` followed by a digit, before the agent sees
  [the text](https://code.claude.com/docs/en/skills). It runs a command written as an exclamation mark and
  then a backtick-quoted command. The skill must contain none of these, including in its advice on quoting.
- **Claude Code extensions**: Not used, because other agents may reject unknown fields.

## 4. Adding the skill to Claude Code

- **Decision**: Copy the `dice` skill folder to `~/.claude/skills/`, which makes it available in every
  folder. The guide also gives `.claude/skills/` in a campaign's folder, for use there only.
- **Rationale**: These are the documented [personal and project
  locations](https://code.claude.com/docs/en/skills). Claude Code notices a new skill without restarting,
  and `/reload-skills` covers the case where it does not.
- **Dependency**: `dice` must be on the `PATH`, because the agent works in another folder. Programs that
  are already open keep the old `PATH`, so the guide says to restart the terminal and the agent.

## 5. Putting `dice` on the `PATH`

- **Decision**: On Windows, add the folder in **Edit environment variables for your account**. On Linux,
  copy `dice` to `~/.local/bin`, which Ubuntu adds to the `PATH` at the next sign-in if it exists.
- **Rationale**: Neither needs administrator rights. The usual one-line PowerShell command rewrites the
  user's whole `PATH`, and can replace the variables in it with fixed values.

## 6. Labels and shells

- **Decision**: Recommend single quotes in every shell, and `--label=TEXT` for a label that starts with a
  hyphen.
- **Rationale** (*tested*, with a label holding `$`, backticks, `$(…)`, and double quotes):

  | Shell | Inside single quotes | An apostrophe is written as |
  |-------|----------------------|-----------------------------|
  | Bash | Everything is passed unchanged | `'\''` |
  | PowerShell 7 | Everything is passed unchanged | `''` |
  | Windows PowerShell 5.1 | Nothing runs, but double quotes are removed from the label | `''` |

- Windows PowerShell 5.1 is still what the Windows **PowerShell** shortcut opens, so the guide and skill
  mention its limit.
- Every version of PowerShell may garble accents when it captures text output, unless its output encoding is set
  to UTF-8 first (*tested* in 5.1 and 7.6). JSON output is not affected.
- Double quotes are not recommended, because Bash and PowerShell run commands inside them.

## 7. Getting the documents into the downloads

- **Decision**: The CLI project copies both documents to its publish folder. The release step then puts
  each program's publish folder into a versioned folder and archives it, in the same way for both programs.
- **Rationale**:
  - Every pull request already publishes the CLI. A missing document fails that step (*tested*), so FR-027
    is met without a new check.
  - The files come from the same checkout as the program, which meets FR-026.
  - The desktop app already works this way, so one loop can replace two different packaging steps. The
    result was *tested* on Ubuntu with stand-in files: the names and layout are right, `dice` stays
    executable, debug symbols are left out, and an existing `README.md` is not overwritten.
- **Layout**: The skill stays in `skills/dice/`. A folder named `dice` beside the program would clash with
  the program's own name on Linux.
- **Alternatives considered**: Copying the documents only in the release job. A mistake would then first
  appear during a release.

## 8. Keeping the documents correct

- **Decision**: No new test or CI check, as the maintainer decided. Constitution 2.1.0 requires the help,
  README, and skill to be updated together. The [quickstart](./quickstart.md) has short commands for
  checking the examples and options by hand before this feature is merged.
- **Example output**: Copied from real runs of `dice`, never written by hand, so that the layout and totals
  are right.
