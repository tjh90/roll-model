# Feature Specification: Multiply a Roll

**Feature Branch**: `claude/multiply-roll-option-ff9101`

**Created**: 2026-12-28

**Status**: Draft

**Input**: User description (summarised): "Add an option to multiply a roll, in the shared core, the `dice`
CLI and the desktop app. As a DM, I want to multiply a roll so that I can make rolls such as an encounter
distance of 6d6 x 10 feet. It exists so that an AI Dungeon Master never has to do dice arithmetic itself."

**Decisions made before writing**: the multiplier applies to the dice only, and a roll that has a modifier
cannot be multiplied. Rules differ on which comes first: 500 + 1d10 x 25 leaves the 500 out, but doubling
everything in a roll includes the modifier. Refusing is safer than a plausible wrong total.

## Clarifications

### Session 2026-12-28

- Q: Should a modifier of zero, such as `6d6+0`, be accepted with a multiplier? → A: No. Any modifier written in
  the dice string is rejected, including `+0` and `-0`.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Multiply a roll (Priority: P1)

As an AI agent acting as Dungeon Master, or a person at the command line, I multiply a roll in the same
command that makes it, so that the total needs no further arithmetic.

**Why this priority**: This is the purpose of the feature, and AI agents are the main users of `dice`.

**Independent Test**: Make each roll below against known dice values, and check the total in both text and
JSON.

**Acceptance Scenarios**:

1. **Given** the dice show 1, 2, 3, 4, 5, and 6, **When** the user runs `dice 6d6 --multiply 10`, **Then**
   the total is 210, and every die and the multiplier are shown.
2. **Given** main dice showing 1, 2, and 5, where the 1 is rerolled to 6, an added d4 showing 2, and a
   subtracted d6 showing 3, **When** the user runs
   `dice 3d6 --reroll 1 --min 3 --keep-highest 2 --add 1d4 --subtract 1d6 --multiply 10`, **Then** the 2 is
   raised to 3 and dropped, and the total is (6 + 5 + 2 - 3) x 10 = 100.
3. **Given** `--times 3`, **When** the user runs `dice 6d6 --multiply 10 --times 3`, **Then** there are three
   results, each with its own dice and its own multiplied total, and no combined total.
4. **Given** a multiplied roll, **When** `--json` is given, **Then** every result object has the multiplied
   total and a `multiplier` of 10.
5. **Given** a roll without `--multiply`, **When** it is made, **Then** the text output does not mention a
   multiplier, and with `--json` every result object has a `multiplier` of 1.

---

### User Story 2 - Be refused when the order is unclear (Priority: P1)

As an AI agent or a person, I am told why a roll with a modifier cannot be multiplied, so that I never act on
a total that is wrong but looks right.

**Why this priority**: A wrong total that looks plausible is worse than no total, because nobody would notice
it.

**Independent Test**: Run each invalid command below. Check that no dice are rolled, and that the message
explains the problem.

**Acceptance Scenarios**:

1. **Given** a modifier, **When** the user runs `dice 1d10+500 --multiply 25`, **Then** it is rejected before
   any dice are rolled, with a message saying that a roll with a modifier cannot be multiplied, because rules
   differ on whether the modifier is multiplied too.
2. **Given** a negative modifier or a modifier of zero, **When** the user runs `dice 2d6-1 --multiply 2` or
   `dice 6d6+0 --multiply 10`, **Then** it is rejected in the same way.
3. **Given** a multiplier of 1, 0, -2, or 1001, **When** the command is run, **Then** it is rejected with a
   message giving the accepted values, 2 to 1000.
4. **Given** a multiplier of `1.5` or `ten`, **When** the command is run, **Then** it is rejected with a
   message saying that a whole number is needed.
5. **Given** `--multiply` twice in one command, **When** it is run, **Then** it is rejected, even if both
   values are the same.

---

### User Story 3 - Multiply a roll in the desktop app (Priority: P2)

As a DM using the desktop app, I turn on a multiplier alongside the other rules, and see it with the result.

**Why this priority**: The app must offer every roll that the CLI accepts, but the need is greatest for AI
agents, which use the CLI.

**Independent Test**: Make the rolls from Stories 1 and 2 in the app with the same dice values. Check that
every total, message, and copied result matches the CLI.

**Acceptance Scenarios**:

1. **Given** 6d6 with a multiplier of 10, **When** the dice show 1 to 6 and the user rolls, **Then** the total
   is 210, and the multiplier is shown both in the description of the roll and in the result.
2. **Given** a modifier other than 0 and a multiplier, **When** the user tries to roll, **Then** nothing is
   rolled, the CLI's message is shown, and their choices are kept.
3. **Given** a multiplied result, **When** the user copies it as text or JSON, **Then** the content is exactly
   what the CLI prints for the same result.
4. **Given** a multiplied result, **When** the user presses its "Roll again" button, **Then** the new roll has
   the same multiplier.
5. **Given** a multiplier is in use, **When** the user turns it off or resets their choices, **Then** the next
   roll is not multiplied.

---

### User Story 4 - Learn when to use the option (Priority: P2)

As an AI agent, I learn from the help or the skill when to multiply a roll and when not to, so that I choose
the right command the first time.

**Why this priority**: An agent only uses options it knows about, and this one is easily mistaken for the way
to roll a critical hit.

**Independent Test**: Give an agent only the skill, then only the help. Ask each time for the rolls below.

**Acceptance Scenarios**:

1. **Given** the request "how far away are they, 6d6 x 10 feet?", **When** the agent chooses a
   command, **Then** it runs `dice 6d6 --multiply 10`.
2. **Given** a critical hit that doubles the dice but not the modifier of 2d6+3, **When** the agent chooses a
   command, **Then** it rolls twice as many dice, `dice 4d6+3`, and does not use `--multiply`.

### Edge Cases

- **A modifier of zero**: `dice 6d6+0 --multiply 10` is rejected like any other modifier, although `dice 6d6+0`
  stays valid. In the app, a modifier of 0 means that there is none, so the roll can be multiplied.
- **Negative subtotal**: `dice 1d4 --subtract 1d6 --multiply 10` with dice showing 1 and 5 totals -40, without
  adjustment.
- **Natural 20 or natural 1**: flagged by the same rules as before. The multiplier changes only the total.
- **Advantage or disadvantage**: the kept die is multiplied, as with any other kept dice.
- **Largest total**: the largest accepted roll, 100d100 with ten added groups of 100d100 and a multiplier of
  1000, can total 110,000,000 and is exact.
- **Multiplier too large to store**: rejected as outside the accepted values, like any other large number.
- **Several problems in one request**: at least one is reported, and nothing is rolled.

## Requirements *(mandatory)*

These extend the [CLI specification](../001-dice-roller-cli/spec.md) and the [desktop UI
specification](../003-desktop-ui/spec.md). Everything in those that is not mentioned here still applies.

### Functional Requirements

**Multiplying**

- **FR-001**: A roll MUST be able to have one multiplier, a whole number from 2 to 1000. Without one, the roll
  MUST behave as it does today.
- **FR-002**: With a multiplier, the total MUST equal the dice subtotal times the multiplier. The dice subtotal
  is the kept main dice, after reroll, minimum, and keep, plus added dice, minus subtracted dice.
- **FR-003**: The multiplier MUST NOT change any individual die, how dice are rerolled, raised, or kept, or
  when a natural 20 or natural 1 is flagged.
- **FR-004**: When a roll is repeated, each result MUST be multiplied separately.

**Validation**

- **FR-005**: A multiplier with a dice string that has a modifier, including `+0` or `-0`, MUST be rejected
  before any dice are rolled. The message MUST say that a roll with a modifier cannot be multiplied, give the
  reason, and say to leave out the modifier.
- **FR-006**: A multiplier outside 2 to 1000 MUST be rejected before any dice are rolled, with a message that
  gives the accepted values.
- **FR-007**: The rules and messages in FR-005 and FR-006 MUST be shared by the CLI and the app. The messages
  MUST make sense in both, so they MUST NOT mention command-line options.

**Command line**

- **FR-008**: The CLI MUST accept the multiplier as `--multiply N`, at most once. A missing value, a value that
  is not a whole number, or a repeat MUST be rejected in the same way as for the CLI's other number options.
- **FR-009**: Text output MUST show the multiplier with each result when one is used, in ASCII characters only.
  When none is used, it MUST NOT mention one.
- **FR-010**: JSON output MUST have a `multiplier` number on every result, which is 1 when none is used.
- **FR-011**: Every command that is valid before this feature MUST keep its meaning and its exact text output.
  Its JSON output MUST change only by gaining the `multiplier` field.

**Desktop app**

- **FR-012**: The app MUST offer the multiplier as an optional rule, off by default, in the same way as its
  other optional rules. This includes a short explanation, keyboard use, and a name that assistive technology
  can read.
- **FR-013**: The app MUST show a multiplier that is in use in the description of the roll, both before rolling
  and in the list of results, and with each result's dice. When none is used, it MUST NOT mention one there.
- **FR-014**: The app MUST accept and reject the same multiplied rolls as the CLI, with the same results.
  Copied text and JSON MUST match the CLI's output, and "Roll again" MUST keep the multiplier.

**Documentation**

- **FR-015**: `--help`, the CLI guide, and the agent skill MUST describe `--multiply`, its accepted values,
  what it multiplies, that it cannot be used with a modifier and why, and the new JSON field. Each MUST include
  the example of a distance of 6d6 x 10 feet. Existing JSON examples MUST be updated.
- **FR-016**: The same documents MUST say that a critical hit is still made by rolling more dice, not by
  multiplying. The guide and the skill MUST no longer imply that `dice` cannot multiply a roll, and MUST still
  say that it does not halve damage.
- **FR-017**: The changelog MUST list the new option for both programs, and the new JSON field, under
  `[Unreleased]`.
- **FR-018**: The help, guide, skill, changelog, messages, and app MUST describe multiplying by what it does to the
  dice. They MUST NOT name individual games, or the spells, features, or mechanics of one game.

### Key Entities

- **Roll Request**: gains an optional multiplier.
- **Roll Result**: gains the multiplier that was applied, or 1. Its total includes the multiplier.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A distance of 6d6 x 10 feet takes one command, or one roll in the app, and needs no
  arithmetic afterwards.
- **SC-002**: Every multiplied total can be reproduced by hand from the dice and multiplier shown.
- **SC-003**: 100% of the invalid multipliers and combinations in Story 2 are rejected, with no dice rolled and
  a message naming the problem.
- **SC-004**: For the same dice, every example command that was documented before this feature gives identical
  text output, and JSON that differs only by the new field.
- **SC-005**: For the same request and dice, the CLI and the app give the same total or the same rejection in
  100% of the acceptance scenarios.
- **SC-006**: Given only the skill, and separately given only the help, an agent chooses the correct command on
  its first attempt for both requests in Story 4.

## Assumptions

- A roll such as 500 + 1d10 x 25 still needs one step outside `dice`: roll
  `dice 1d10 --multiply 25`, then add 500. This is accepted as the cost of never giving a wrong total.
- An unused multiplier is reported as 1 in JSON, but 1 is not accepted as a value to choose, because it would
  have no effect.
- The existing `Modifier` line of the text output stays for multiplied rolls, showing `+0`, because it is
  documented as always present.
- A new JSON field is not a breaking change, so this feature needs a minor version. The maintainer sets the
  version when releasing.
- Applying reroll and minimum to added dice is specified separately, as [feature
  006](../006-added-dice-rules/spec.md). This feature does not depend on it, and multiplies whatever values the dice
  end up with.

### Out of Scope

- Multiplying a roll that has a modifier, or choosing whether the modifier is multiplied
- Halving, dividing, or multiplying by a fraction
- Resistance and vulnerability
- Multiplying only some of the dice, or using more than one multiplier
- Units, such as feet
