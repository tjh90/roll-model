# Feature Specification: CLI README and Agent Skill

**Feature Branch**: `claude/cli-readme-agent-skill-bb7704`

**Created**: 2026-12-26

**Status**: Draft

**Input**: User description: "Create a comprehensive README for the CLI tool that details simple
operation, as well as every option that the CLI tool supports, with examples of how to use it and
example outputs. Create an agent skill in the same repo that will give agents all the info they need
to be able to run the CLI tool themselves."

**Decisions made while writing**: the CLI gets a README of its own, which the root README links to. The
skill is for agents working in any folder. Both are included in the CLI's release downloads.

## Clarifications

### Session 2026-12-26

- Q: Should CI check that the guide and the skill match `dice`? → A: No. A rule in the constitution is
  enough.
- Q: Should the skill tell agents how to behave, such as never changing a result? → A: No. It covers only
  how to run `dice`. How an agent uses the results, including fudging a roll, is up to the agent and its
  own instructions.
- Q: How should the README and skill sit beside the `dice` program in the CLI download? → A: Everything goes
  in one `dice-<version>` folder, as in the desktop app's download.
- Q: Which agents should the README give setup steps for, and the skill be tested with? → A: Claude Code.
  One line, not tested, says that other agents that support the Agent Skills format can use it too.

### Session 2026-12-28

- Q: Should the guide and the skill name D&D rules, spells, and features? → A: No. They describe what a rule
  does to the dice. Whoever uses the skill turns a game's own terms into dice and options. The skill must be
  complete in itself, and must not rely on knowledge of any game.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Make a first roll from the README (Priority: P1)

As someone new to `dice`, I read the start of the guide, make a simple roll, and understand what the
output means, without reading about any advanced option.

**Why this priority**: Every reader needs this, and most rolls at the table need nothing more.

**Independent Test**: Give the guide to someone who has not used `dice`. Check that they can install
it, roll 1d20+5, and say which part of the output is the die, the modifier, and the total.

**Acceptance Scenarios**:

1. **Given** a reader without `dice`, **When** they follow the guide on Windows or Linux, **Then**
   they can install it and make a roll.
2. **Given** a reader who has made a first roll, **When** they compare its output with the guide,
   **Then** the guide explains every line that they see.
3. **Given** a reader who wants only a simple roll, **When** they open the guide, **Then** simple use
   comes before the description of the options.

---

### User Story 2 - Look up any option (Priority: P1)

As a `dice` user, I look up an option and find what it does, what values it accepts, a command I can
copy, and an example of its output.

**Why this priority**: This is the comprehensive reference that was asked for. Today the README shows
six examples, and only one has its output.

**Independent Test**: List the options that `dice --help` shows. Check that the guide has an entry
with all four of those parts for each one, and that every command runs.

**Acceptance Scenarios**:

1. **Given** any option listed by `dice --help`, **When** the user looks for it in the guide,
   **Then** they find its meaning, accepted values, an example command, and example output.
2. **Given** any example command in the guide, **When** the user copies it into PowerShell or Bash,
   **Then** it runs unchanged and its output has the layout shown.
3. **Given** a user combining reroll, minimum, and keep, **When** they read the guide, **Then** they
   can tell the order in which the rules apply, and can work out the example total by hand.
4. **Given** a command that `dice` rejected, **When** the user reads the guide, **Then** they find the
   limit or conflict that caused it.
5. **Given** a script author, **When** they read the guide, **Then** they find the meaning of every
   JSON field and exit code without opening another document.

---

### User Story 3 - An agent runs the tool (Priority: P1)

As an AI agent, such as one acting as Dungeon Master, I need a dice roll. The skill tells me which
command makes it and how to read the output.

**Why this priority**: Agents are the main users of `dice`. Without the skill, an agent may not know
that the tool exists or how to call it.

**Independent Test**: Give an agent the skill, a working `dice`, and no other information about it.
Ask it to make common rolls, described by what their rules do to the dice, and check each command and its reading of the
output.

**Acceptance Scenarios**:

1. **Given** the skill is available, **When** an agent needs a roll for "the goblin attacks with
   advantage, +4 to hit", **Then** it can find the skill without being told its name, and the skill leads
   it to `dice 1d20+4 --advantage` or an equivalent.
2. **Given** a roll that needs several rules at once, such as an attack with advantage and a bonus d4,
   **When** the agent follows the skill, **Then** it can make the roll with one command.
3. **Given** output as text or JSON, **When** the agent follows the skill, **Then** it can identify the
   total, what happened to each die, and any natural 20 or natural 1.
4. **Given** a command that `dice` rejects, **When** the agent follows the skill, **Then** it can
   recognise the failure and correct the command.
5. **Given** an agent whose own instructions allow it to fudge a roll, **When** it loads the skill,
   **Then** nothing in the skill conflicts with those instructions.

---

### User Story 4 - Get the documents with the download (Priority: P2)

As someone who downloads `dice` from a release, I get the guide and the skill with it, and can give the
skill to my agent without having a copy of the repository.

**Why this priority**: Agents run a campaign from its own folder, not from this repository. The documents
are still useful in the repository without this.

**Independent Test**: Build the release downloads and extract each one on a machine without the
repository. Check that both documents are there, then follow the guide to add the skill to an agent in an
unrelated folder, and ask that agent for a roll.

**Acceptance Scenarios**:

1. **Given** a CLI download for Windows or Linux, **When** the user extracts it, **Then** they have
   one `dice-<version>` folder that holds `dice`, the guide, and the skill.
2. **Given** an extracted download, **When** the user follows the guide's steps for adding the skill,
   **Then** Claude Code can use it in an unrelated folder.
3. **Given** the guide from a download, **When** the user follows any link in it, **Then** the link does
   not depend on other files from the repository.
4. **Given** a folder that already holds a `README.md`, **When** the user extracts the download there,
   **Then** that file is not overwritten.

---

### User Story 5 - Keep the documents correct (Priority: P3)

As the maintainer, I have a clear rule that a change to `dice` must also update its help, guide, and
skill, so that they do not drift apart.

**Why this priority**: It matters only when `dice` next changes. The documents are useful without it.

**Independent Test**: Read the constitution, and check that it names the documents to update when `dice`
changes.

**Acceptance Scenarios**:

1. **Given** a pull request that adds an option, **When** it is checked against the constitution,
   **Then** it is clear that the help, the guide, and the skill must all describe the option before it is
   merged.

### Edge Cases

- **Random output**: a reader's numbers will differ from the examples. The guide says so once, near
  the first example.
- **Installed but not on the `PATH`**: the guide and the skill both explain how to run `dice` from its
  own folder.
- **A label containing quotes, `$`, or other characters that a shell interprets**: the skill explains
  how to pass it as plain text, so that text from a user or a story can never run as a command.
- **Accented labels garbled in PowerShell**: the guide and the skill both give the fix, and say that JSON
  is not affected.
- **`dice` is missing**: the skill explains how to check for it, and says how to install it. If `dice` still cannot be run, the skill says to tell the user why, and not to make up a
  result.
- **An older `dice` that lacks a documented option**: the skill says that
  `dice --help` is correct for the installed version.
- **Advantage together with disadvantage**: `dice` rejects this, so both documents say to make a plain
  roll instead.
- **A critical hit**: there is no option for this, so both documents show how to double the dice.

## Requirements *(mandatory)*

### Functional Requirements

**CLI guide**

- **FR-001**: The repository MUST have a complete guide to `dice` for people, in a README of its own.
- **FR-002**: The guide MUST start with simple use: installing `dice` on Windows and Linux, making a
  basic roll, and reading its output.
- **FR-003**: The guide MUST explain the dice string: the count, sides, and modifier, which parts can
  be left out, and the accepted values.
- **FR-004**: The guide MUST describe every option listed by `dice --help`, including `--help` and
  `--version`. Each entry MUST give the option's meaning, accepted values, whether it can be repeated,
  any options it needs or conflicts with, at least one example command, and example output. For
  `--help`, a short extract is enough.
- **FR-005**: The guide MUST state the order in which rules apply, that they never affect bonus dice,
  and when a natural 20 or natural 1 is flagged. It MUST include a worked example that combines
  several rules.
- **FR-006**: The guide MUST explain every part of the text output, including the marks for rerolled,
  raised, and dropped dice.
- **FR-007**: The guide MUST describe every JSON field, with an example, and say that the output is
  always a list, even for one roll.
- **FR-008**: The guide MUST list the exit codes and say where errors are printed. It MUST show at
  least one rejected command with its message.
- **FR-009**: The guide MUST show the command for common rolls, in terms that do not depend on one game.
  These MUST include a d20 with a modifier, advantage and disadvantage, a bonus die, a penalty die, a
  reroll, a minimum, damage, critical hits, and keeping the best dice.
- **FR-010**: The root README MUST keep a short introduction to `dice` with an example, and link to the
  guide. It MUST NOT repeat the option reference. Its instructions for the desktop app, building, and
  releasing MUST remain.

**Agent skill**

- **FR-011**: The repository MUST contain one agent skill for `dice`, in the open
  [Agent Skills](https://agentskills.io) format, so that it is not tied to one agent product.
- **FR-012**: The skill MUST work for an agent in any folder, such as one that holds a campaign. It
  MUST NOT need the repository or its source code. The guide MUST give tested steps for
  adding the skill to Claude Code. It MUST also say that other agents that support the format can use the
  same folder, and that this has not been tested.
- **FR-013**: The skill's description MUST let an agent recognise when to use it, including when the
  user describes a roll without naming `dice` or giving dice notation.
- **FR-014**: The skill MUST be complete in itself. Using only the skill, an agent MUST be able to
  check that `dice` is available, build any valid command, read the result, and handle an error. It
  MUST NOT rely on knowledge of any game's rules. Turning a game's own terms into dice and options is up
  to whoever uses the skill, and the skill MUST say so.
- **FR-015**: The skill MUST cover every rolling and output option, the accepted values, the
  combinations that are rejected, and the order in which rules apply.
- **FR-016**: The skill MUST match common rolls to commands, covering at least those in FR-009, and MUST
  NOT name individual games, or their spells, features, or mechanics. It MUST also list what `dice` does not do, such as halving damage or comparing a total with a
  target.
- **FR-017**: The skill MUST explain both the text and the JSON output, including what each JSON field
  means.
- **FR-018**: The skill MUST be limited to how `dice` works. It MUST NOT tell the agent when to roll,
  whether to accept, change, or repeat a result, or what to tell players. The one exception is when `dice`
  cannot be run, so there is no result: the skill MUST then say to tell the user why, and not to make one up.
- **FR-019**: The skill MUST explain how to check whether `dice` is installed and recent enough, and
  MUST say how to install it, as the [standalone skill specification](../007-standalone-skill/spec.md)
  requires.
- **FR-020**: The skill MUST explain how to pass labels safely in PowerShell and Bash, so that their
  content is never run as a command.

**Accuracy**

- **FR-021**: Every example command in the guide and the skill MUST work unchanged in both PowerShell
  and Bash, or be given separately for each.
- **FR-022**: Every example output MUST be one that `dice` could produce for the command shown, with
  the exact layout and a correct total.
- **FR-023**: The guide and the skill MUST NOT contradict each other, `dice --help`, or the
  [CLI contract](../001-dice-roller-cli/contracts/cli.md).
- **FR-024**: The constitution MUST require that a change to the options, accepted values, output, or exit
  codes of `dice` updates its help, the guide, and the skill in the same pull request. No new CI check is
  needed for this.
- **FR-025**: This feature MUST NOT change the options, output, or behaviour of `dice`.

**Release**

- **FR-026**: Every CLI download, for each platform, MUST contain the guide and the skill as well as the
  executable. They MUST be the versions from the commit that the release was built from.
- **FR-027**: A release MUST NOT be published if the guide or the skill is missing from a CLI download.
- **FR-028**: Each CLI download MUST hold a single folder named `dice-<version>`, with the executable, the
  guide, and the skill inside it, so that extracting it cannot overwrite an unrelated `README.md`. The
  names of the downloads MUST NOT change. The installation steps in the root README and the guide MUST
  match this layout.
- **FR-029**: Both documents MUST be usable outside the repository, with no links that depend on its
  other files.
- **FR-030**: The [release contract](../002-versioned-releases/contracts/release.md) MUST list the new
  contents and layout of the CLI downloads. The changelog MUST mention the guide, the skill, and that
  `dice` is now inside a folder.

### Key Entities

- **CLI Guide**: the document that people read to learn `dice` and look up its options.
- **Agent Skill**: the instructions that an agent loads when it needs to roll dice, with a description
  that tells it when to do so.
- **Documented Example**: a command, usually with example output, that appears in the guide or the
  skill.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Someone new to `dice` makes their first roll within 3 minutes of opening the guide, on a
  machine without developer tooling.
- **SC-002**: The guide describes 100% of the options that `dice --help` lists, each with an example
  command and output.
- **SC-003**: Given only the skill, an agent produces a correct command on its first attempt for at
  least 9 of 10 common rolls, described by what their rules do to the dice, without reading `dice --help`.
- **SC-004**: Given only the skill, an agent correctly identifies the total, what happened to each die,
  and any natural 20 or natural 1 in 10 of 10 sample outputs, covering both text and JSON.
- **SC-005**: 100% of documented commands run as described on both Windows and Linux.
- **SC-006**: A reader can find any option's entry from the top of the guide within 30 seconds.
- **SC-007**: When this feature is merged, the help, the guide, and the skill describe the same options
  and accepted values, with no differences.
- **SC-008**: Every CLI download published after this feature contains both documents.
- **SC-009**: Starting from an extracted download, a user adds the skill to Claude Code within 2 minutes.

## Assumptions

- "The CLI release" means the existing `dice` downloads for Windows and Linux. The documents go inside
  them, rather than being separate downloads. The desktop app's downloads do not change.
- Moving `dice` into a folder is not a breaking change for versioning. The releases specification counts
  only the options, exit codes, and JSON output as the public interface.
- The maintainer decides which version first includes the documents.
- The guide describes the version of `dice` on `main`. At the time of writing, its options have not
  changed since 1.0.0.
- Readers of the guide know how to open a terminal, but not the rules of `dice`.
- The trials in SC-003 and SC-004 use Claude Code.
- Agents that use the skill can run commands on a machine where `dice` can be installed.
- The skill is needed even though `dice --help` is complete, because an agent reads the help only if
  it already knows that `dice` exists. The skill also matches common rolls to commands in more detail.
- The examples are checked by hand before this feature is merged. The examples in `dice --help` keep
  their existing CI check.
- The skill is not a rules reference. An agent that is asked for a roll by the name of a game's rule
  already knows that rule, or can look it up.
- The repository is public, so releases can be downloaded without a GitHub account.
- Both documents are in English only.

### Out of Scope

- Changing `dice`, including its help text
- How an agent runs a game, including when to roll and whether to follow the result
- A guide to the desktop app beyond what the README already has
- Instructions for agents that develop Roll Model, rather than use it
- Running `dice` through any route other than its command line, such as an MCP server
- Installing the skill automatically, or publishing it to a public marketplace
- Changing who can access releases. The
  [releases specification](../002-versioned-releases/spec.md) lists what to decide before sharing them.
