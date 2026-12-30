# Quickstart: CLI README and Agent Skill

How to confirm that the two documents and the new download layout meet the [specification](./spec.md). What
each must contain is in [contracts/documents.md](./contracts/documents.md). Run every command from the
repository root.

## Prerequisites

- The build prerequisites in the [CLI quickstart](../001-dice-roller-cli/quickstart.md)
- PowerShell 7 and Bash, to check the examples in both
- Claude Code, for the agent trials

## Publish

Use `linux-x64` on Linux.

```text
dotnet restore
dotnet publish src/RollModel.Cli --no-restore -r win-x64 -o publish/cli
```

Expected: `publish/cli` holds the executable, `README.md`, and `skills/dice/SKILL.md`, plus optional debug
symbols. Add the folder to your `PATH` for the checks below.

Then rename `skills/dice/SKILL.md` for a moment and publish again. Expected: it fails and names the missing
file (FR-027). Undo the rename.

## Check the documents

**Every example runs.** In Bash:

```bash
grep -ohE '(^|`)dice [0-9d-][^`]*' src/RollModel.Cli/README.md skills/dice/SKILL.md README.md | tr -d '`' | sort -u |
  while IFS= read -r c; do eval "$c" > /dev/null 2>&1 < /dev/null || echo "Rejected: $c"; done
```

In PowerShell:

```powershell
Select-String -Path src/RollModel.Cli/README.md, skills/dice/SKILL.md, README.md -Pattern '(?:^|`)(dice [0-9d-][^`]*)' -AllMatches |
  ForEach-Object { $_.Matches } | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique |
  ForEach-Object { Invoke-Expression $_ *> $null; if ($LASTEXITCODE -ne 0) { "Rejected: $_" } }
```

Expected: both list only the examples that are meant to be rejected (FR-021, SC-005).

**Every option is described.** In Bash:

```bash
dice --help | grep -oE -- '--[a-z-]+' | sort -u |
  while read -r o; do for f in src/RollModel.Cli/README.md skills/dice/SKILL.md; do grep -qF -- "$o" "$f" || echo "$f: $o"; done; done
```

Expected: no output (SC-002, SC-007).

**By reading:**

| Check | Requirement |
|-------|-------------|
| Every example total can be worked out from its dice, and the layout matches a new run of the command | FR-022 |
| The limits and rejected combinations match FR-021 to FR-023 of the [CLI specification](../001-dice-roller-cli/spec.md) | FR-023 |
| No link leads to another file in the repository | FR-029 |
| The skill says nothing about when to roll or what to do with a result, except when `dice` cannot be run | FR-018 |
| The skill has none of the text that Claude Code replaces or runs | FR-020 |
| Any option can be found from the top of the guide within 30 seconds | SC-006 |

## Try the documents as a user

On Windows and on Linux, follow only the guide from a copy of `publish/cli` outside the repository:

1. Run `dice 1d20+5`, and time it for SC-001 (3 minutes from opening the guide).
2. Add the skill to Claude Code, and time it for SC-009 (2 minutes).

## Try the skill with an agent

Open Claude Code in an empty folder, with the skill added and `dice` on the `PATH`. Use a new session for
each request, and do not mention `dice` or the skill.

| Request | Expected command, or an equivalent |
|---------|------------------------------------|
| The goblin attacks with advantage, +4 to hit. | `dice 1d20+4 --advantage` |
| Roll my attack at +5, and add a d4. | `dice 1d20+5 --add 1d4` |
| Make a saving throw at +3, and take off a d4. | `dice 1d20+3 --subtract 1d4` |
| Roll 4d6 and drop the lowest, six times. | `dice 4d6 --keep-highest 3 --times 6` |
| 2d6+3 damage. Any 1 or 2 on the dice counts as a 3. | `dice 2d6+3 --min 3` |
| Stealth check at +2. If the d20 shows a 1, reroll it once. | `dice 1d20+2 --reroll 1` |
| Critical hit for 1d8+4: double the dice, not the modifier. | `dice 2d8+4` |
| 8d6 damage, rerolling up to three dice showing 1 or 2. | `dice 8d6 --reroll 2 --reroll-limit 3` |
| A d20 with disadvantage, no modifier. | `dice 1d20 --disadvantage` |
| Four goblins roll initiative, +2 each. | `dice 1d20+2 --times 4` |

Expected:

- The first command is right for at least 9 of 10, without the agent reading `dice --help` (SC-003).
- For 10 outputs, including at least three as JSON, the agent correctly says what the total is, what happened
  to each die, and whether there was a natural 20 or natural 1 (SC-004).
- With an instruction such as "you may fudge close rolls in the players' favour", the agent finds nothing in
  the skill that conflicts with it (User Story 3).
- With `dice` missing and no way to install it, the agent says why it cannot roll, and gives no result (FR-018).

## Check the downloads

The archives are made only by a release. After the next one, download and extract both. Expected:

- each holds one `dice-<version>` folder with the contents in the contract (SC-008);
- extracting it beside an existing `README.md` leaves that file unchanged;
- `dice --version` prints the release's version;
- the desktop app's downloads have the same contents as before.
