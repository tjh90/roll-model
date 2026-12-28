# Feature Specification: Dice Roller Core and CLI

**Feature Branch**: `claude/speckit-constitution-a1ed72`

**Created**: 2026-12-24

**Status**: Draft

**Input**: User description (summarised): "Build a dice roller for D&D 2024, for me and a few close
friends. Two independent front ends share identical rolling rules: a command-line tool, used mainly
by AI agents acting as Dungeon Master, and a graphical browser UI for people. It must run on Windows
and Linux. Only the core and CLI are in scope for this feature; the UI will follow later."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Make a basic roll (Priority: P1)

As an agent or command-line user, I roll one group of dice with an optional modifier using a single
command, and read the total and every die on the console.

**Why this priority**: This is the smallest useful product, and every other story builds on it.

**Independent Test**: Run `dice 1d20+5` and `dice 8d6`, then check that each total equals the sum of
the dice shown plus the modifier.

**Acceptance Scenarios**:

1. **Given** the tool is installed, **When** the user runs `dice 1d20+5`, **Then** the output shows
   the value of the d20, the modifier, and a total equal to their sum.
2. **Given** a negative modifier, **When** the user runs `dice 1d4-1`, **Then** 1 is subtracted from
   the die.
3. **Given** a single d20 shows 20 or 1, **When** the result is displayed, **Then** it is flagged as
   a natural 20 or natural 1.
4. **Given** an invalid request such as `dice 0d6`, **When** it is run, **Then** nothing is rolled,
   a message explaining the problem goes to standard error, and the exit code is non-zero.

---

### User Story 2 - Apply common D&D mechanics (Priority: P1)

As an agent or command-line user, I apply advantage, disadvantage, bonus dice, keep, reroll, and
minimum rules by naming them, so that I never have to adjust a result by hand.

**Why this priority**: Applying these rules correctly is what distinguishes the tool from a random
number generator. It is needed for ordinary play.

**Independent Test**: Run each example below against known dice values and check the outcome of
every die and the total.

**Acceptance Scenarios**:

1. **Given** an attack with Bless, **When** the user runs `dice 1d20+5 --advantage --add 1d4`,
   **Then** two d20s are rolled, the higher is kept, and one d4 and 5 are added.
2. **Given** a save under Bane, **When** the user runs `dice 1d20+3 --subtract 1d4`, **Then** the d4
   is subtracted from the total.
3. **Given** Great Weapon Fighting, **When** the user runs `dice 2d6+3 --min 3` and the dice show 1
   and 5, **Then** the 1 counts as 3, is marked as raised, and the total is 11.
4. **Given** Halfling Luck, **When** the user runs `dice 1d20+2 --reroll 1` and the die shows 1,
   **Then** it is rerolled once, the new value stands even if it is another 1, and the die is marked
   as rerolled.
5. **Given** the user runs `dice 3d10+2 --keep-highest 2 --min 2` and the dice show 1, 7, and 4,
   **Then** the 1 becomes 2 and is dropped, and the total is 13.
6. **Given** Halfling Luck with advantage, **When** both d20s show 1 and `--reroll 1` is given,
   **Then** only one of them is rerolled.
7. **Given** `dice 4d6 --reroll 3 --reroll-limit 2` and dice showing 3, 1, 5, and 2, **Then** only
   the 1 and the 2 are rerolled.
8. **Given** a natural 1 raised by `dice 1d20+5 --min 10`, **Then** the die counts as 10 and the
   result is still flagged as a natural 1.

---

### User Story 3 - Repeat and label rolls (Priority: P2)

As an agent or command-line user, I repeat a roll several times in one command and attach a label,
so that I can generate ability scores or tell results apart.

**Why this priority**: This saves effort, but the same outcome is possible with separate commands.

**Independent Test**: Run `dice 4d6 --keep-highest 3 --times 6 --label "Ability scores"` and check
for six separate results under that label.

**Acceptance Scenarios**:

1. **Given** the user runs `dice 4d6 --keep-highest 3 --times 6`, **Then** six independent results
   are shown, each with its own total and dice, and no combined total.
2. **Given** `--label "Goblin attack"`, **When** the roll completes, **Then** the label appears
   unchanged in the output.

---

### User Story 4 - Consume results programmatically (Priority: P2)

As an AI agent acting as Dungeon Master, I request a roll as JSON, so that I can use the total, the
flags, and the individual dice without interpreting prose.

**Why this priority**: Agents are the main users, but they can also work from the readable output.

**Independent Test**: Run each documented example with `--json`, parse the output, and check that it
holds the same kinds of information as the readable text.

**Acceptance Scenarios**:

1. **Given** any valid roll, **When** `--json` is given, **Then** standard output holds one JSON
   array and nothing else.
2. **Given** a roll without `--times`, **When** `--json` is given, **Then** the array holds exactly
   one result object.
3. **Given** `--times 6`, **When** `--json` is given, **Then** the array holds six result objects,
   in the order rolled and with the same structure as a single result.
4. **Given** `--label "Goblin attack"`, **When** `--json` is given, **Then** every result object
   includes the label unchanged.
5. **Given** an invalid roll, **When** `--json` is given, **Then** standard output is empty, the
   message goes to standard error, and the exit code is non-zero.

---

### Edge Cases

- **Tied dice when keeping**: the face shown after any reroll but before any minimum breaks the tie:
  the higher face is kept for keep-highest, and the lower for keep-lowest. If still tied, the die
  rolled first is kept. For example, faces 1 and 8 both raised to 10 with advantage keep the 8, so
  no natural 1 is flagged.
- **Reroll then minimum**: a die may be both rerolled and raised, and is marked as both.
- **Totals of zero or below**: `dice 1d4-5` reports the arithmetic total without adjustment.
- **Several d20s kept**: `dice 2d20` adds both dice together, so neither is "the" d20 roll and no
  natural 20 or natural 1 is flagged, even if a die shows 20 or 1. `dice 2d20 --keep-highest 1`
  keeps one die, so it can be flagged. With `--times`, each repetition is judged separately.
- **A d20 used as a bonus die**: it neither triggers nor prevents a natural flag.
- **Keeping every die**: `dice 3d6 --keep-highest 3` is valid and drops nothing.
- **Several problems in one request**: at least one is reported, and nothing is rolled.
- **Randomness unavailable**: the request fails with an error; no weaker source is substituted.

## Requirements *(mandatory)*

### Functional Requirements

#### Roll definition

- **FR-001**: A roll MUST have exactly one main dice group, an optional positive or negative whole
  number modifier, and zero or more bonus dice groups.
- **FR-002**: Each bonus dice group MUST be either added to or subtracted from the total.
- **FR-003**: The dice string MUST accept only a count, sides, and a modifier, for example `2d6+3`.
  The count MAY be omitted and then means 1. The letter `d` MUST be accepted in either case.
- **FR-004**: The total MUST equal the sum of the final values of the kept main dice, plus added
  bonus dice, minus subtracted bonus dice, plus the modifier.

#### Rolling rules

- **FR-005**: The rules MUST be applied to main dice in this order: reroll, minimum, keep.
- **FR-006**: Reroll MUST reroll each main die showing the given value or lower exactly once. The
  new value MUST stand, even if it is lower or would itself qualify for a reroll.
- **FR-007**: Users MUST be able to cap the number of dice rerolled. When more dice qualify than the
  cap allows, the lowest MUST be rerolled first, with ties going to the die rolled first.
- **FR-008**: Minimum MUST make each main die below the given value count as that value.
- **FR-009**: Users MUST be able to keep either the highest N or the lowest N main dice. Ties MUST
  be resolved as described under Edge Cases.
- **FR-010**: Advantage MUST roll two d20s and keep the highest. Disadvantage MUST roll two d20s and
  keep the lowest. In both cases, at most one die MUST be rerolled.
- **FR-011**: Keep, reroll, and minimum MUST NOT affect bonus dice.
- **FR-012**: A result MUST be flagged as a natural 20 or natural 1 when exactly one main d20 is
  kept and its face, after any reroll but before any minimum, is 20 or 1.

#### Randomness

- **FR-013**: Every face of a die MUST be equally likely, and each die MUST be independent.
- **FR-014**: Rolls MUST NOT be predictable from earlier rolls or from the time. The clock MUST NOT
  be used as a seed.
- **FR-015**: The CLI MUST NOT offer users any way to fix or influence the random values.

#### Results

- **FR-016**: Each result MUST show its total, its modifier, and any natural 20 or natural 1 flag.
- **FR-017**: For every main and bonus die, each result MUST show the sides, the original value, the
  final value, and whether the die was rerolled, raised to the minimum, or dropped. A rerolled die
  MUST also show its face after the reroll.
- **FR-018**: Each result MUST identify which dice are main dice, added dice, and subtracted dice.

#### Validation

- **FR-019**: Invalid requests MUST be rejected before any dice are rolled, with a message that
  names the problem and the accepted values or alternative.
- **FR-020**: Validation of rolls and its messages MUST be defined once in the shared rules, so that
  every front end accepts and rejects the same rolls with the same explanation. Conflicts between
  options that a front end offers separately, but that cannot form a roll at all, MUST be rejected
  by that front end.
- **FR-021**: The following limits MUST be enforced:

  | Item | Accepted values |
  |------|-----------------|
  | Dice in each group | 1 to 100 |
  | Sides on each die | 2 to 100 |
  | Modifier | -1000 to +1000 |
  | Bonus dice groups | 0 to 10 |
  | Keep count | 1 to the number of main dice |
  | Reroll value | 1 to one less than the number of sides |
  | Reroll cap | 1 to 100 |
  | Minimum | 1 to the number of sides |
  | Repetitions | 1 to 100 |
  | Label length | 1 to 200 characters, on one line, without control characters |

- **FR-022**: These combinations MUST be rejected:
  - keep-highest with keep-lowest;
  - advantage or disadvantage with an explicit keep option;
  - advantage or disadvantage on anything other than a single d20;
  - a reroll cap without a reroll value;
  - a reroll cap above 1 with advantage or disadvantage.
- **FR-023**: Advantage with disadvantage MUST be rejected with a message explaining that they
  cancel out and that a plain d20 should be rolled instead.

#### Command line

- **FR-024**: The command MUST be named `dice` and take one dice string, with everything else given
  as named options.
- **FR-025**: The CLI MUST support these options:

  | Option | Meaning |
  |--------|---------|
  | `--advantage` | Roll two d20s and keep the highest |
  | `--disadvantage` | Roll two d20s and keep the lowest |
  | `--keep-highest N` | Keep the highest N main dice |
  | `--keep-lowest N` | Keep the lowest N main dice |
  | `--reroll N` | Reroll main dice showing N or lower, once each |
  | `--reroll-limit N` | Reroll at most N dice |
  | `--min N` | Count main dice below N as N |
  | `--add DICE` | Add a bonus dice group, such as `1d4`; repeatable |
  | `--subtract DICE` | Subtract a bonus dice group, such as `1d4`; repeatable |
  | `--times N` | Make the whole roll N times, independently |
  | `--label TEXT` | Attach a label to the output |
  | `--json` | Print the result as JSON instead of text |
  | `--help` | Describe the command |

- **FR-026**: Unknown options, missing or malformed values, and repeats of an option not marked
  repeatable MUST be rejected.
- **FR-027**: Successful results MUST go to standard output with exit code 0. Errors MUST go to
  standard error with a non-zero exit code and nothing on standard output.
- **FR-028**: JSON output MUST always be an array with one object per repetition, in the order
  rolled, and so MUST hold exactly one object when `--times` is not given. Every object MUST have
  the same structure and contain all the information required by FR-016 to FR-018, plus the label if
  given.
- **FR-029**: `--help` MUST describe every option and include worked examples, so that an agent
  can use the tool without other documentation.
- **FR-030**: The CLI MUST behave identically on Windows and Linux, and every documented example
  MUST work unchanged in PowerShell and Bash.
- **FR-031**: The CLI MUST work offline and MUST NOT store rolls, labels, or any other history.

### Key Entities

- **Roll Request**: what the user asked for: one main dice group, a modifier, bonus dice groups, and
  the keep, reroll, minimum, and advantage or disadvantage rules.
- **Dice Group**: a number of dice with the same number of sides. A group is main, added, or
  subtracted.
- **Die Result**: one die's sides, original value, face after any reroll, final value, and whether
  it was rerolled, raised, or dropped.
- **Roll Result**: the outcome of one repetition: total, modifier, die results, and any natural 20
  or natural 1 flag.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Each roll in the acceptance scenarios is made with one command and needs no manual
  arithmetic afterwards.
- **SC-002**: Given only the `--help` text, an AI agent produces the correct command on its first
  attempt for at least 9 of 10 common rolls, described by what their rules do to the dice.
- **SC-003**: Results appear within half a second for any single roll, on both Windows and Linux.
- **SC-004**: Over at least 100,000 rolls of each standard die (d4, d6, d8, d10, d12, d20, and
  d100), the spread of faces is consistent with a fair die at the 99.9% confidence level.
- **SC-005**: 100% of the invalid values and combinations listed in FR-021 to FR-023 are rejected
  with a message naming the problem.
- **SC-006**: Every total can be reproduced by hand from the dice and modifier shown.
- **SC-007**: All acceptance scenarios produce the same outcome on Windows and Linux.

## Assumptions

- Users are the author, a few trusted friends, and AI agents they run locally. No sign-in is needed.
- A future browser UI will reuse the same rules and validation, but will not communicate with the
  CLI. Its needs inform the choice of technology during planning.
- The limits in FR-021 exceed normal D&D play and exist to catch mistakes and excessive requests.
- Critical hits are made by asking for more dice, for example `dice 4d6+3` instead of `2d6+3`.
- Rules about outcomes, such as minimum damage, halved damage, or hitting a target number, are
  applied by the user or agent.
- Error messages are plain text, even when `--json` is given.
- The tool is in English only.

### Out of Scope

- The graphical UI, sharing rolls between front ends, and seeing other players' rolls live
- Accounts, character sheets, and roll history
- Exploding dice
- Public internet hosting
