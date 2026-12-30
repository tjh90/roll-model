# Contract: Standalone Agent Skill

What the skill, the guide, and the release steps say. The [documents
contract](../../004-cli-readme-agent-skill/contracts/documents.md) still covers everything else in both documents, and
is updated to match.

## Skill: `skills/dice/SKILL.md`

This replaces the section "Check that `dice` is available". The wording can be adjusted if the trials in the
[quickstart](../quickstart.md) show that agents misread it.

````markdown
## Check that `dice` is available

Try these in order:

```text
dice --version
~/.local/bin/dice --version
```

Each prints a version number, such as `2.1.0`. Use the first one that works and is 2.1.0 or later. If that is the
second, start every command with `~/.local/bin/dice` instead of `dice`. If you know that `dice` is somewhere else, run
it by its full path. In PowerShell, put `&` before a path in quotes.

If `dice --help` differs from this skill, the help is right for the installed version.

### Install `dice`

If neither command works, or the version is too old, `dice` can be installed on Windows x64 and Linux x64. macOS is not
supported.

To install it, download the `dice` file for the platform from <https://github.com/tjh90/roll-model/releases/latest>. Its
name is `dice-<version>-win-x64.zip` or `dice-<version>-linux-x64.tar.gz`. Extract it, and put the program, `dice.exe` or
`dice`, in `~/.local/bin`. It needs nothing else.

If `dice` still cannot be run, tell the user why. Do not make up a result in its place.
````

The skill also:

- has a `compatibility` field that says that installing `dice` needs network access, and that using it does not;
- names the oldest version in no other place, so that it can be raised in this section alone.

## Guide: "Use with an AI agent"

| Part | Contents |
|------|----------|
| Introduction | What the skill is, and that it works in any folder |
| Add the skill by itself | It is the [`skills/dice`](https://github.com/tjh90/roll-model/tree/main/skills/dice) folder of the repository. Add it with any skill installer, or copy the folder to the place where the agent looks for skills. Only `dice` is needed: the others are for developing this project. No installer is named. The agent can install `dice` itself, and its own settings decide whether it asks first. |
| Add the skill from a download | The existing steps, unchanged |
| Other agents | The existing note |

## Release steps

Step 1 in the root README and in the [release
contract](../../002-versioned-releases/contracts/release.md#making-a-release) also says:

> If the agent skill describes something that the oldest version it accepts does not have, raise that version, in its
> "Check that `dice` is available" section, to the one being released.
