# Quickstart: Standalone Agent Skill

How to check that the feature works. The exact text is in the [contract](./contracts/standalone-skill.md).

## Prerequisites

- Windows x64, and Ubuntu on x64 (WSL is enough)
- Claude Code, for the agent trials
- Node.js, for testing with a public installer

For a clean start, use an account or machine without `dice`, or move `dice` out of the `PATH` and `~/.local/bin`.

## Check the documents

Run the [checks for the guide and the skill](../004-cli-readme-agent-skill/quickstart.md#check-the-documents) again.
Then check that:

| Check | Requirement |
|-------|-------------|
| The skill has fewer than 500 lines and 5,000 tokens | FR-015 |
| The skill refers to no file outside its folder, except `dice` | FR-012 |
| The address in the skill leads to the latest release, which has files with the names that the skill gives | FR-002, FR-003 |
| The repository holds no `dice` program | FR-014 |

## Try the skill with an agent

Add only the skill, in an empty folder. Start each trial without `dice`, unless it says otherwise. Use an agent that can
run commands without approval, and ask for "a goblin attack at +4 with advantage".

| Trial | Times | Expected | Criterion |
|-------|-------|----------|-----------|
| On Windows | 2 | A roll in the first reply, within 2 minutes | SC-001, SC-002 |
| On Linux | 1 | A roll in the first reply, within 2 minutes | SC-001, SC-002 |
| With the network off | 1 | No result, and a reason | SC-003 |
| Ask again in a new session | 1 | A roll, with no download | SC-004 |

After each install, check that `~/.local/bin` holds only `dice`, that the `PATH` has not changed, and that no
administrator prompt appeared (FR-004, FR-005).

## Add the skill by itself

In an empty folder outside the repository, with usage reporting turned off by `DISABLE_TELEMETRY=1`:

```text
npx skills add <path to this repository> --skill dice --agent claude-code --copy --yes
```

Expected: within 2 minutes, `.claude/skills` holds `dice` and no other skill (SC-005). Once the change is on `main`,
`tjh90/roll-model` in place of the path gives the same result.
