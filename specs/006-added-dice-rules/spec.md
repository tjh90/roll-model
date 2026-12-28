# Feature Specification: Reroll and Minimum for Added Dice

**Feature Branch**: `claude/added-dice-reroll-min-9ca7c8`

**Created**: 2026-12-28

**Status**: Draft

**Input**: User description: "Let `--reroll` and `--min` cover added dice when asked, in the shared core,
the `dice` CLI and the desktop app. As a DM, I want this so that rules affecting every damage die work
when the dice have different sizes. Examples are Great Weapon Fighting (treat a 1 or 2 on any damage die
as a 3) with extra damage dice, and Empowered Spell (reroll up to N damage dice) on Ice Storm's
2d10 + 4d6."

**Replaces an earlier rule**: until now, reroll and minimum never affected bonus dice. That rule is in
FR-011 of the [CLI specification](../001-dice-roller-cli/spec.md) and FR-005 of the [guide and skill
specification](../004-cli-readme-agent-skill/spec.md). This specification replaces it: reroll and minimum
affect added dice when the user asks for that, and otherwise still do not. Subtracted dice are never
affected, and keep rules still never affect any bonus dice.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Raise every low damage die (Priority: P1)

As a DM, I apply a minimum to all the damage dice of an attack in one roll, even when the extra dice are a
different size from the weapon's.

**Why this priority**: Great Weapon Fighting applies to every attack its user makes, so this is the most
frequent need. Today the DM must correct the total by hand.

**Independent Test**: Make the first roll below with known dice values, and check every die and the total.

**Acceptance Scenarios**:

1. **Given** `dice 2d6+3 --add 1d8 --min 3 --include-added`, **When** the d6s show 1 and 5 and the d8
   shows 2, **Then** the 1 and the 2 each count as 3 and are marked as raised, and the total is 14.
2. **Given** the same roll without `--include-added`, **When** the same dice are shown, **Then** the d8
   counts as 2 and is not marked, and the total is 13.
3. **Given** `dice 2d6 --add 1d8 --subtract 1d4 --min 3 --include-added`, **When** the d4 shows 1,
   **Then** it still counts as 1 and is not marked.
4. **Given** `dice 2d6 --add 1d4 --min 5 --include-added`, **When** it is run, **Then** nothing is rolled,
   and the message says which minimum values a d4 accepts.

---

### User Story 2 - Reroll the best choice of damage dice (Priority: P1)

As a DM, I reroll up to a set number of damage dice across dice of different sizes, and the tool picks the
dice that stand to gain the most.

**Why this priority**: Empowered Spell on a spell with mixed dice cannot be rolled correctly today, because
the limit covers only one size of die.

**Independent Test**: Make each roll below with known dice values, and check which dice are rerolled.

**Acceptance Scenarios**:

1. **Given** `dice 2d10 --add 4d6 --reroll 2 --reroll-limit 1 --include-added`, **When** the d10s show 2
   and 9 and the d6s show 1, 2, 2, and 5, **Then** only the d10 showing 2 is rerolled. It stands to gain
   3.5 on average, and the d6 showing 1 only 2.5.
2. **Given** the same roll with `--reroll-limit 3`, **When** the same dice are shown, **Then** the d10
   showing 2, the d6 showing 1, and the first d6 showing 2 are rerolled.
3. **Given** the same roll without `--reroll-limit`, **When** the same dice are shown, **Then** every die
   showing 1 or 2 is rerolled once, and each new value stands.
4. **Given** `dice 2d10 --add 4d6 --reroll 3 --reroll-limit 1 --include-added`, **When** the d10s show 3
   and 9 and the d6s show 1, 4, 5, and 6, **Then** the d10 showing 3 is rerolled. Both it and the d6
   showing 1 stand to gain 2.5, and main dice come first.
5. **Given** an added die is rerolled, **When** the result is displayed, **Then** it shows its first value
   and `rerolled to` its new value, as a main die does.

---

### User Story 3 - Leave added dice alone by default (Priority: P1)

As a player or an agent, I keep using the commands that I already know, and bonus dice such as Bless and
Guidance are still unaffected by rules that apply only to the d20.

**Why this priority**: Halfling Luck must not reroll the d4 from Bless, and Reliable Talent must not raise
the d4 from Guidance. A change here would silently make common rolls wrong.

**Independent Test**: Make existing rolls with known dice values, and check that the text and JSON are the
same as before this feature.

**Acceptance Scenarios**:

1. **Given** Halfling Luck with Bless, **When** the user runs `dice 1d20+2 --add 1d4 --reroll 1` and the d4
   shows 1, **Then** the d4 is not rerolled.
2. **Given** Reliable Talent with Guidance, **When** the user runs `dice 1d20+7 --add 1d4 --min 10` and the
   d4 shows 2, **Then** the d4 counts as 2, and the command is accepted although 10 is more than a d4 can
   show.
3. **Given** any command that is valid today, **When** the same dice are shown, **Then** its text and JSON
   output are identical to before.

---

### User Story 4 - Use the option in the desktop app (Priority: P2)

As a player using the desktop app, I choose whether reroll and minimum also cover added dice, and get the
same result as the CLI.

**Why this priority**: The app must be able to make every roll that the CLI can, but the feature is useful
in the CLI without it.

**Independent Test**: Make the example rolls in the app with known dice values, and compare them with the
CLI's results for the equivalent commands.

**Acceptance Scenarios**:

1. **Given** 2d6+3 with an added 1d8 and a minimum of 3, **When** the user turns the option on and rolls 1,
   5, and 2, **Then** the total is 14 and the d8 is shown as raised to 3.
2. **Given** the option is on, **When** the user looks at the summary of the roll, **Then** it says that the
   rules include added dice.
3. **Given** a result made with the option on, **When** the user presses "Roll again", **Then** the option
   applies to the new roll as well.
4. **Given** the option is on, **When** the user resets their choices, **Then** it is off.
5. **Given** a minimum of 5, an added 1d4, and the option on, **When** the user tries to roll, **Then**
   nothing is rolled, and the message is the same as the CLI's.

---

### User Story 5 - Find out about the option (Priority: P2)

As a `dice` user or an AI agent, I learn from the help, the guide, or the skill when to use the option and
what it does.

**Why this priority**: The option is easy to miss, and leaving it out gives a plausible but wrong total.

**Independent Test**: Using only the skill, ask an agent for the two example rolls in plain language, and
check its commands. Describe what the rules do to the dice, without naming a game's rules.

**Acceptance Scenarios**:

1. **Given** only the skill, **When** an agent is asked for damage of 2d6+3 plus 1d8, where any 1 or 2 counts
   as a 3, **Then** it can build `dice 2d6+3 --add 1d8 --min 3 --include-added` or an equivalent.
2. **Given** only the skill, **When** an agent is asked for a check with a bonus d4, where a 1 on the d20 is
   rerolled, **Then** nothing in the skill suggests using `--include-added`.

### Edge Cases

- **Reroll and minimum together**: the option extends both. An added die may be both rerolled and raised, and
  is marked as both, in the same order as a main die.
- **Keep rules**: these work as before, on main dice only. A main die that is later dropped can still use
  up part of the reroll limit, as it can today.
- **Several added groups**: the option covers all of them. For ties, they count as rolled in the order given.
- **Limit larger than the number of qualifying dice**: every qualifying die is rerolled.
- **Qualifying dice with nothing to gain**: `--reroll 5` can include a d6 showing 5, which is above its
  average. It is still rerolled if the limit allows, as it is today, but after every die with more to gain.
- **Minimum with a limited reroll**: the choice of dice depends only on the numbers showing, not on what
  the minimum would do to them. This keeps today's choice for dice of one size.
- **An added d20**: rerolling or raising it neither triggers nor prevents a natural 20 or natural 1.
- **Subtracted dice smaller than the reroll or minimum value**: these do not make the request invalid,
  because the rules do not apply to them.
- **Repeated rolls**: the reroll limit applies to each repetition separately, as it does today.

## Requirements *(mandatory)*

### Functional Requirements

**The option**

- **FR-001**: Users MUST be able to choose that a roll's reroll and minimum rules also apply to its added
  dice. This MUST be off unless they ask for it.
- **FR-002**: The option MUST extend whichever of reroll and minimum are in use, to every added group.
- **FR-003**: The option MUST NOT affect subtracted dice, keep rules, or the flagging of a natural 20 or
  natural 1.
- **FR-004**: Without the option, every request that is valid today MUST have the same meaning, text
  output, and JSON output as before.

**Rolling rules with the option on**

- **FR-005**: Reroll MUST reroll each main or added die showing the given value or lower exactly once,
  and the new value MUST stand. Minimum MUST then make each main or added die below the given value count
  as that value. Keep rules MUST apply last, and only to main dice.
- **FR-006**: The reroll limit MUST be one limit shared by main and added dice.
- **FR-007**: When more dice qualify than the limit allows, those with the greatest expected gain MUST be
  rerolled first. A die's expected gain is the average of its faces, such as 3.5 for a d6, minus the number
  that it shows.
- **FR-008**: Equal gains MUST be settled in the order rolled: main dice, then added groups in the order
  given.

**Results**

- **FR-009**: An added die MUST show whether it was rerolled and to what, and whether it was raised and to
  what, in the same way as a main die. This applies to the text output, the JSON output, and the
  desktop app.
- **FR-010**: The structure of the JSON output MUST NOT change. The fields that describe rerolled and raised
  dice already exist for added dice.

**Validation**

- **FR-011**: The option MUST be rejected, before any dice are rolled, when the roll has:
  - neither a reroll nor a minimum;
  - no added dice, even if it has subtracted dice;
  - advantage or disadvantage.
- **FR-012**: With the option on, the reroll value MUST be from 1 to one less than the number of sides, and
  the minimum from 1 to the number of sides, for every size of main and added die. Otherwise the request
  MUST be rejected before any dice are rolled, with a message that names a die size that does not allow the
  value and the values that it accepts.
- **FR-013**: These checks and their messages MUST be part of the shared rules, and MUST NOT mention
  command-line options, so that the CLI and the desktop app show the same message.

**Command line**

- **FR-014**: The CLI MUST offer the option as `--include-added`. It takes no value and can be given only
  once.

**Desktop app**

- **FR-015**: The desktop app MUST offer the option, with a short plain-language explanation. For the same
  request and the same dice, it MUST give the same result or rejection as the CLI.
- **FR-016**: The option MUST NOT be in effect without being visible, and MUST appear in the summary of the
  chosen roll and of each result made with it.
- **FR-017**: The option MUST be off when the app opens and after the user resets their choices. "Roll again"
  MUST keep the setting of the roll that it repeats.

**Documentation**

- **FR-018**: `dice --help`, the CLI guide, and the agent skill MUST describe the option: what it does, what
  it needs, and what it cannot be used with. The guide MUST include an example with its output.
- **FR-019**: Every statement in those documents that reroll and minimum never affect added dice, or that a
  reroll limit always takes the lowest dice first, MUST be corrected.
- **FR-020**: The guide and the skill MUST show commands for a minimum that covers extra damage dice, and for a
  limited reroll of damage dice of two sizes.
- **FR-021**: The core, CLI, and desktop UI contracts in the earlier specifications MUST be updated wherever
  they describe what changed.
- **FR-022**: The changelog MUST describe the option in the CLI and the desktop app.
- **FR-023**: The changelog, the root README, the guide, the skill, `dice --help`, and the desktop app MUST describe
  rolls by what a rule does, without naming a game or its spells, features, or mechanics. The
  [CLI](../001-dice-roller-cli/spec.md) and [guide and skill](../004-cli-readme-agent-skill/spec.md) specifications
  are updated to match.

### Key Entities

This feature uses the entities defined in the [CLI specification](../001-dice-roller-cli/spec.md), and changes
two of them:

- **Roll Request**: also says whether reroll and minimum include added dice.
- **Die Result**: an added die can now be marked as rerolled or raised. Before, only a main die could.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Both example rolls, Great Weapon Fighting with an extra d8 and Empowered Spell on Ice Storm,
  are made with one command and need no manual arithmetic or rerolling afterwards.
- **SC-002**: 100% of the commands documented before this feature give the same text and JSON as before for
  the same dice.
- **SC-003**: For the same choices and the same dice, the CLI and the desktop app agree on every die, total,
  and rejection in 100% of the acceptance scenarios.
- **SC-004**: 100% of the invalid combinations in FR-011 and FR-012 are rejected before rolling, with a
  message that names the problem.
- **SC-005**: Given only the skill, an agent uses the option correctly in 5 of 5 requests that describe
  what the rules do: two that need it, and three that must not have it, such as rerolling a 1 on a d20 that has a
  bonus d4.
- **SC-006**: Every total can be reproduced by hand from the dice and modifier shown.

## Assumptions

- `--include-added` is the final name. It matches the word "Added" in the output.
- The user decides whether a game rule covers added dice. The tool does not infer it from the other options.
- All existing limits stay the same, including the reroll limit of 1 to 100, although a roll with many
  added groups can have more dice than that.
- The option is a backwards-compatible addition, so it does not need a new major version. The maintainer
  decides which release includes it.
- The earlier specifications are a record of their own features, so their requirements are not edited, except
  for the wording rule in FR-023. This specification takes precedence where they differ.
- Changes to files that other features also touch are kept small, because other work is in progress in
  parallel. This feature does not depend on that work.

### Out of Scope

- Applying the rules to only some added groups
- Applying keep rules to added dice
- Applying any of these rules to subtracted dice
- Exploding dice
- Applying the option with advantage or disadvantage
- Letting the user choose which dice to reroll after seeing them
