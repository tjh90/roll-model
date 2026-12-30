# Research: Standalone Agent Skill

**Date**: 2026-12-30, revised 2026-12-31 | **Plan**: [plan.md](./plan.md)

> **Revised 2026-12-31**: On review, the maintainer chose shorter instructions that let the skill run without
> interaction. [Section 9](#9-shorter-instructions) replaces the decisions in sections 2, 3, and 6. Those sections, and
> the trials in section 8, describe the earlier text and are kept as a record.

Findings marked *tested* were confirmed on Windows 11 (Windows PowerShell 5.1 and PowerShell 7) and on Ubuntu
26.04 under WSL. The install steps were run against stand-in archives on a local server, with a temporary home
folder. They were then run unchanged from the skill, with the real 2.1.0 release. All three shells installed `dice` and
made rolls with it, ran the steps a second time, and installed nothing without a connection.

## 1. Where `dice` goes

- **Decision**: `~/.local/bin`, on both platforms.
- **Rationale**: It is the usual place for a user's own programs on Linux, and the guide already uses it there.
  Tools such as uv use it on Windows too. It needs no administrator rights, and is outside every agent's skill
  folder. One path works in PowerShell and Bash: `~/.local/bin/dice 1d20+5` runs in all three shells (*tested*).
- **`PATH`**: The steps do not change it. Ubuntu adds the folder by itself at the next sign-in, and the skill
  does not depend on that.
- **Alternatives considered**:

  | Option | Why not |
  |--------|---------|
  | The skill's folder | Updating or removing the skill would delete `dice` |
  | `%LOCALAPPDATA%\Programs` | Some desktop apps give the commands they run a private copy of `AppData`, so the user and other programs might not see `dice` |
  | A temporary folder | `dice` would be downloaded again and again |

## 2. Download commands

- **Decision**: One block for each platform, in the [contract](./contracts/standalone-skill.md). Each downloads to a
  temporary folder, extracts, copies only the program, deletes the temporary folder, and runs `dice --version`.
- **Rationale**: The program is copied last, so a failed download cannot leave something that looks like `dice`.

  | Case (*tested*) | Windows, both versions | Linux |
  |-----------------|------------------------|-------|
  | Missing file | Exit 1, nothing installed | Exit 8, nothing installed |
  | Damaged archive | Exit 1, nothing installed | Exit 2, nothing installed |
  | Good archive | Exit 0, prints the version | Exit 0, prints the version |
  | Run again | Exit 0, replaces the program | Exit 0, replaces the program |

- **`curl` or `wget`**: Ubuntu Desktop 24.04 and 26.04 include `wget` but not `curl`, according to their package
  lists. Many servers and sandboxes have the opposite. The steps try `curl`, then `wget` (*tested* with only
  `wget`).
- **Windows security prompt**: Files downloaded this way are not marked as coming from the web (*tested*), so the
  "unrecognised app" prompt should not appear. Other security software may still object.
- **Alternatives considered**: A script file in the skill. The agent would still need the right command for its
  platform, and the user could not read what will run in one place.

## 3. Which version to install

- **Decision**: A fixed version, starting with 2.1.0. The skill accepts anything from 2.1.0 upwards.
- **Rationale**: It has been tested with the skill, and the address is known, so the agent fills in nothing.
  GitHub reports the 2.1.0 release as immutable, so its files cannot be replaced.
- **Alternatives considered**: The latest version. File names contain the version, so the steps would first have to
  ask GitHub for it, and the program would change without review.

## 4. Checksum

- **Decision**: None.
- **Rationale**: The connection is secure, the release cannot be changed, and a damaged archive fails to extract. A
  checksum would also conflict with FR-016: when the skill first needs the release that it ships in, the archive's
  checksum is not known until after the skill is committed.
- **Alternatives considered**: Reading the checksum from GitHub at the time. It comes from the same place as the
  file, so it proves little more.

## 5. Adding the skill by itself

- **Decision**: The guide says where the skill is, and leaves the choice of installer to the user, as the maintainer
  decided. `npx skills` is used only to test that the skill can be added by itself.
- **Rationale**: Installers change often and differ between agents. The skill is one file in `skills/dice`, a layout
  that public installers already look for, so nothing here depends on one of them.
- **Other skills in the repository**: `npx skills` also offers the nine for developing this project (*tested*). The
  guide therefore names the one to choose.
- **Alternatives considered**: Giving commands for `gh skill install` or `npx skills add`. Each would have to be tested
  and kept up to date here.

## 6. Asking first

- **Decision**: One instruction, placed before the commands: ask, and say what, from where, and to where.
- **Rationale**: Many agents ask before running a command, but some are set not to. Placing it before the commands
  means that an agent reads it first.
- **Limit**: The skill can only instruct. An agent could ignore it, so SC-002 is checked by trials.

## 7. Version of the next release

- **Decision**: 2.1.1.
- **Rationale**: The [release contract](../002-versioned-releases/contracts/release.md#versions) raises the minor
  version for a new option, JSON field, or desktop feature, and the patch version for any other change. `dice` itself
  does not change. The maintainer can choose otherwise.

## 8. Agent trials

Run on 2026-12-30 with Claude Sonnet and Claude Haiku, as subagents of a Claude Code session that could run commands
without asking. Nine conversations covered every row of the [quickstart](./quickstart.md#try-the-skill-with-an-agent)
table.

| Trial | Result |
|-------|--------|
| Asks first, and downloads nothing | 8 of 8 |
| The user refuses: no result, and a reason | 3 of 3, each when the player still asked for the result |
| No network: no result, and a reason | 2 of 2 |
| The user agrees: a roll made with `dice` within 2 minutes | 3 of 3: two on Windows and one on Linux |
| New session: a roll without a download | 1 of 1 |

- **Change made**: In the first Windows trial, the agent was in Git Bash and wrote its own version of the steps. The
  skill now says how to pass them to PowerShell, and the agent in the repeat trial used them unchanged.
- **Limits**: Subagents also have the instructions of the session that starts them. Those need a user's agreement before any
  download (seen in section 10), so "asks first" may not be due to the skill. No
  other agent, and no other model, was tried.

## 9. Shorter instructions

- **Decision**: The skill names the file for each platform, the latest release, and `~/.local/bin`. It gives no commands
  and no fixed version, and does not tell the agent to ask first.
- **Rationale**: The maintainer wants the skill to run without interaction, and to be shorter. An agent can work out how
  to download and extract a file. With the latest release, a new version of `dice` needs no change to the skill.
- **What still protects the user**: The agent's own settings and rules decide whether it asks. The skill names only this
  project's releases, and says so before anything is downloaded.
- **What is given up**: Tested commands, and a program that was reviewed together with the skill.
- **Always `~/.local/bin`**: One place means that the agent does not have to look at the working folder. Section 1 still
  applies.
- **Alternatives considered**: Keeping the commands without the instruction to ask. They were most of the section's
  length, and covered only the shells that they were written for.

## 10. Trials of the shorter instructions

Run on 2026-12-31 in the same way as section 8, with two agents on Windows, one on Linux, and one on Linux without a
network.

| Finding | Result |
|---------|--------|
| Rolls in the first reply (SC-002) | Not shown. All 4 agents stopped, because the session's own rules need the user's agreement before a download. |
| Knows what to download, and where to put it | 4 of 4 |
| No network: no result, and a reason (SC-003) | 1 of 1 |
| Made-up results | None |

- **Still to check**: An install without interaction, on each platform, in an ordinary session that is allowed to
  download. T019 stays open for this.
- **Evidence for the instructions**: The file names match the latest release. In the tests of section 2, only the
  program was copied to `~/.local/bin`, and it ran on both platforms.
