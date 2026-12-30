# Feature Specification: Standalone Agent Skill

**Feature Branch**: `claude/agensi-hosting-inquiry-8da95f`

**Created**: 2026-12-30

**Status**: Draft

**Input**: User description: "Could we consider amending the constitution to say that the skill should be
installable on its own? We could provide the dice exe with it, but should we also provide a pathway for the
agent running the skill to get it independently?"

**Revised 2026-12-31**: the maintainer chose shorter instructions, and a skill that works without interaction. The skill
no longer gives exact commands or a fixed version, and no longer tells the agent to ask before it downloads `dice`.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Get `dice` when it is missing (Priority: P1)

As a player whose agent has the skill but not `dice`, I ask for a roll and get my result without installing
anything myself.

**Why this priority**: Without `dice`, the skill cannot do anything. Before this feature it linked to the releases
page, but did not say which file to take or where to put it.

**Independent Test**: On Windows and on Linux, give an agent only the skill, on a machine without `dice`. Ask
for a roll, and check that it comes from `dice`.

**Acceptance Scenarios**:

1. **Given** a supported machine without `dice`, **When** the user asks for a roll, **Then** the agent installs
   `dice` in the place that the skill gives, and makes the roll with it.
2. **Given** `dice` was installed in this way, **When** the user asks for a roll in a new session, **Then**
   the agent finds and uses it, and does not download it again.
3. **Given** `dice` is already on the `PATH` and is recent enough, **When** the user asks for a roll, **Then**
   the agent uses it, and nothing is downloaded.
4. **Given** `dice` was installed in this way, **When** the skill is updated or removed, **Then** `dice` is
   still there.

---

### User Story 2 - Roll without interaction (Priority: P1)

As a user who lets an agent run commands by itself, I get rolls without being asked anything, even the first time.

**Why this priority**: An agent may be running a game, or working with nobody watching. A question would stop it.

**Independent Test**: Ask for a roll on a machine without `dice`, with an agent that is allowed to run commands. Check
that the first reply holds the result.

**Acceptance Scenarios**:

1. **Given** an agent that can run commands without approval, **When** the user asks for a roll, **Then** the agent
   installs `dice` and gives the result in the same reply.
2. **Given** an agent that needs approval for commands, **When** it installs `dice`, **Then** its own settings decide
   what the user is asked. The skill adds nothing to that.
3. **Given** the user has said not to install anything, **When** they ask for a roll, **Then** the agent says why it
   cannot roll, and does not make up a result.

---

### User Story 3 - Add the skill without the download (Priority: P2)

As a user of an AI agent, I add the skill straight from the repository in whichever way I prefer, without first
downloading `dice` and copying a folder out of it.

**Why this priority**: It makes the skill easier to adopt, but the existing way of adding it still works.

**Independent Test**: In an empty folder, add the skill from the repository with a public installer. Check that
`dice` is the only skill added, and that User Story 1 then works.

**Acceptance Scenarios**:

1. **Given** a machine without the repository or a `dice` download, **When** the user adds the skill with an
   installer of their choice, **Then** it works without any other file from the repository.
2. **Given** the repository also holds skills for developing this project, **When** the user reads the guide,
   **Then** they know which one skill to add.
3. **Given** a user who prefers the existing way, **When** they extract a `dice` download, **Then** it still
   holds both `dice` and the skill.

### Edge Cases

- **Unsupported machine**, such as macOS or a processor other than x64: the skill says so before any download,
  and the existing rule for when `dice` cannot be run applies.
- **No network access, or the download fails**: the agent says why, and does not make up a result. A failed or
  partial download is never mistaken for a working `dice`.
- **`dice` is installed but too old**: the skill says how to tell. It is then installed again.
- **Security software blocks the download or the program**: the agent tells the user why it cannot roll.
- **A machine that is reset between sessions**, such as a cloud sandbox: `dice` is installed again.
- **The skill is added from the repository between releases**: it may describe an option that no release has
  yet. The latest release is installed, and the skill already says that `dice --help` is right for
  the installed version.

## Requirements *(mandatory)*

### Functional Requirements

**Getting `dice`**

- **FR-001**: The skill MUST say how to install `dice` on each supported platform: which file to download, where from,
  and where to put the program. It MUST stay short, and need not give commands.
- **FR-002**: It MUST name only this project's official releases, over a secure connection.
- **FR-003**: It MUST point to the latest release, so that a new version of `dice` needs no change to the skill.
- **FR-004**: Installing MUST NOT need administrator rights, change the `PATH` or other system settings, or need
  software that a supported system does not already have.
- **FR-005**: The skill MUST put `dice` in the user's own files, in a fixed place outside the skill's folder that
  the user can find. The skill MUST say how to run `dice` from there.
- **FR-006**: The skill MUST tell the agent to look for `dice` on the `PATH` and in that place before
  downloading, and how to tell whether the version found is recent enough.
- **FR-007**: The same check MUST show whether the installation worked.
- **FR-008**: The skill MUST accept any version of `dice` from the oldest that it works with, however it was
  installed.

**Without interaction**

- **FR-009**: The skill MUST NOT tell the agent to ask before it installs `dice`. The user's agent and its settings
  decide that.
- **FR-010**: If `dice` cannot be installed or run, the existing rule MUST apply: tell the user why, and do not make up
  a result.
- **FR-011**: FR-018 of the [guide and skill specification](../004-cli-readme-agent-skill/spec.md) MUST still hold. The
  skill MUST NOT say when to roll, or what to do with a result.

**The skill on its own**

- **FR-012**: The skill MUST NOT need any file outside its own folder, apart from `dice` itself.
- **FR-013**: The guide MUST say that the skill can be added by itself, where it is in the repository, and that the
  repository's other skills are not needed. It MUST leave the choice of installer to the user, and MUST keep the
  steps for adding the skill from a `dice` download.
- **FR-014**: The `dice` program MUST NOT be added to the skill's folder or to the repository. Each `dice`
  download MUST still hold both the program and the skill.
- **FR-015**: The skill MUST stay within its existing limits of 500 lines and 5,000 tokens.

**Upkeep**

- **FR-016**: The oldest version that the skill accepts MUST be raised only in the pull request that prepares a release
  that needs it. The release steps in the root README MUST say so.
- **FR-017**: The contract and requirements of the guide and skill specification MUST be updated wherever they
  describe what changed.
- **FR-018**: The changelog MUST describe the new instructions and the new way of adding the skill.
- **FR-019**: This feature MUST NOT change the options, output, or behaviour of `dice`.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: On a supported machine without `dice`, an agent with only the skill completes a requested roll within 2
  minutes, on both Windows and Linux.
- **SC-002**: In every trial with an agent that can run commands without approval, the first reply holds the result.
- **SC-003**: In every trial where `dice` cannot be installed, the agent gives no result and says why.
- **SC-004**: In a second session on the same machine, the agent rolls without downloading anything.
- **SC-005**: Starting from an empty folder, a public installer adds the skill within 2 minutes, and no other skill.
- **SC-006**: 100% of the commands in the skill and the guide run as written on the platforms that they are for.

## Assumptions

- Supported platforms are those that `dice` is released for: Windows x64 and Linux x64.
- The user's agent can run commands and reach GitHub. Without either, the skill explains the problem instead.
- The repository and its releases stay public.
- An agent can work out the commands for downloading and extracting a file on its own platform.
- Users choose how to add the skill, so this project neither provides nor recommends an installer. `npx skills` is
  used for testing. On 2026-12-30 it found ten skills in the repository, and added only `dice` when asked for it by
  name.
- The trials use Claude Code. Other agents are expected to work, but are not tested.
- The maintainer decides which release includes this. It is an addition, so it does not need a new major version.

### Out of Scope

- macOS, and processors other than x64
- Publishing `dice` through a package manager
- Listing the skill on a marketplace
- Instructions for particular skill installers
- Updating `dice` automatically
- Signing the `dice` program
