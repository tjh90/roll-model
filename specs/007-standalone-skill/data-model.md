# Data Model: Standalone Agent Skill

Nothing is stored in a database. These are values in the skill, and the states of a user's machine.

## Version in the skill

| Value | Rule |
|-------|------|
| Oldest version | The first version with every option that the skill describes. Now 2.1.0. |

It is raised only in the pull request that prepares a release that needs it. The version that is installed is the latest
release, so the skill does not name it.

## Installed `dice`

| Field | Rule |
|-------|------|
| Location | `~/.local/bin/dice.exe` on Windows, and `~/.local/bin/dice` on Linux |
| Contents | The program only, without the guide or the skill |
| Lifetime | Until the user deletes it. It does not depend on the skill. |

## States of a user's machine

| State | How the agent can tell | What the skill says |
|-------|------------------------|---------------------|
| Ready on the `PATH` | `dice --version` prints the oldest version or later | Use `dice` |
| Ready in the fixed place | `~/.local/bin/dice --version` does | Use `~/.local/bin/dice` |
| Too old | Only older versions are found | Install the latest release |
| Missing | Neither command works | Install the latest release |
| Cannot run | The platform is not supported, the user does not want it installed, or installing fails | Tell the user why, and do not make up a result |
