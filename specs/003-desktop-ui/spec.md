# Feature Specification: Desktop UI

**Feature Branch**: `claude/speckit-cli-ui-78ada4`

**Created**: 2026-12-25

**Status**: Draft

**Input**: User description: "I'd like to add a UI that provides a user-friendly way to access all
of the functionality that the CLI currently exposes. It could be (but does not have to be) a locally
hosted website that users can access if they are on the same local network, but I would like to be
able to have an installable/desktop version too. JS should be kept to a minimum. It could also be a
desktop native app using WPF/Avalonia or similar. For the UI, it might be acceptable to be Windows
only (linux users should be confortable with the command line)"

**Decisions made before writing**: the first version is a desktop app only, for both Windows and
Linux, supplied as a portable download. Access from a phone over the local network is wanted later.

## Clarifications

### Session 2026-12-25

- Q: Should the app keep earlier rolls on screen while it is open, or show only the latest one? → A:
  Keep a list of this session's rolls, newest first, with a clear button; it is lost when the app
  closes.
- Q: Which Linux systems must the app be tested on and officially support? → A: The current Ubuntu
  LTS desktop only; other distributions are best effort.
- Q: Should users also be able to type or paste a roll such as `2d6+3`? → A: No. Dice are chosen
  with controls only; the matching notation is shown but cannot be edited.
- Q: Should users be able to pick an earlier roll from the session list and use it again? → A: Yes.
  A "Roll again" button on each result immediately makes the same roll and adds a new result.
- Q: Which of the three mocked-up layouts should be built? → A: "Dice first", with a way to switch dark
  mode on and off, and an accent colour that is easy to change. The accent is blue.
- Q: Should the app remember the dark mode switch after it closes? → A: No. It follows the system each
  time it opens.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Make a basic roll (Priority: P1)

As a player, I open the app, choose my dice and modifier, press Roll, and see the total and every
die, without learning any command or notation.

**Why this priority**: This is the smallest useful UI, and every other story builds on it.

**Independent Test**: Open the app, roll 1d20+5 and 8d6 without typing dice notation, and check that
each total equals the sum of the dice shown plus the modifier.

**Acceptance Scenarios**:

1. **Given** the app has just opened, **When** the user presses Roll without changing anything,
   **Then** one d20 is rolled with no modifier and its result is shown.
2. **Given** the user chooses two d6 and a modifier of +3, **When** they roll, **Then** both dice,
   the modifier, and a total equal to their sum are shown.
3. **Given** a single d20 shows 20 or 1, **When** the result is displayed, **Then** it is clearly
   marked in words as a natural 20 or natural 1.
4. **Given** a result is shown, **When** the user presses Roll again, **Then** the same roll is made
   again, the new result appears first, and the earlier result stays below it.
5. **Given** the user asks for 0 dice, **When** they try to roll, **Then** nothing is rolled and a
   message explains the problem and the accepted values.
6. **Given** several rolls have been made, **When** the user clears the list, **Then** every result
   is removed and the chosen roll is unchanged.
7. **Given** several rolls have been made, **When** the user closes and reopens the app, **Then**
   the list is empty.
8. **Given** an earlier result in the list, **When** the user presses its "Roll again" button,
   **Then** the same roll is made with the same rules, label, and repetitions, a new result appears
   first, and the earlier result and the current choices are unchanged.
9. **Given** the app is open, **When** the user switches dark mode on or off, **Then** the whole window
   changes at once, and their choices and results are unchanged.

---

### User Story 2 - Apply common D&D mechanics (Priority: P1)

As a player, I apply advantage, disadvantage, bonus dice, keep, reroll, and minimum rules by
choosing them from labelled controls, and I can see how each one affected my dice.

**Why this priority**: These rules are needed for ordinary play, and their option names are the
hardest part of the CLI to remember.

**Independent Test**: Make each roll below against known dice values. Check that every die and total
matches what the CLI gives for the equivalent command.

**Acceptance Scenarios**:

1. **Given** 1d20+5, **When** the user chooses advantage, adds a 1d4 bonus, and rolls, **Then** two
   d20s are shown with the lower marked as dropped, and the d4 and 5 are added.
2. **Given** 1d20+3, **When** the user subtracts a 1d4 and rolls, **Then** the d4 is shown as
   subtracted and is taken from the total.
3. **Given** 2d6+3 with a minimum of 3, **When** the dice show 1 and 5, **Then** the 1 is shown as
   raised to 3 and the total is 11.
4. **Given** 1d20+2 rerolling 1s, **When** the die shows 1, **Then** both the 1 and the new value
   are shown, and the new value is used.
5. **Given** 8d6 rerolling 2s or lower with a limit of 3 dice, **When** five dice qualify, **Then**
   only the three lowest are rerolled.
6. **Given** advantage is chosen, **When** the user chooses disadvantage, **Then** it replaces
   advantage, so that both can never apply at once.
7. **Given** a rule that cannot apply to the chosen dice, such as advantage on 2d6, **When** the
   user tries to roll, **Then** nothing is rolled and a message explains why.
8. **Given** several rules are in use, **When** the user chooses to start again, **Then** every
   control returns to the state it had when the app opened.

---

### User Story 3 - Get and start the app (Priority: P1)

As a player, I download the app for my platform, extract it, and open it like any other desktop
program, with no installation, sign-in, or network connection.

**Why this priority**: The UI is for people who prefer not to use a command line, so needing one to
start it would defeat its purpose.

**Independent Test**: On a Windows machine and a Linux machine without developer tooling, download
the app, disconnect from the network, open it from the file manager, and make a roll.

**Acceptance Scenarios**:

1. **Given** the extracted Windows download, **When** the user opens the app from File Explorer,
   **Then** it appears in its own window, with no console window or separate browser.
2. **Given** the extracted Linux download on the current Ubuntu LTS desktop, **When** the user opens
   the app, **Then** it appears in its own window and offers the same features as on Windows.
3. **Given** no network connection, **When** the user opens the app and rolls, **Then** everything
   works.
4. **Given** the app is open, **When** the user looks for its version, **Then** they can find it,
   and it matches the release it came from.
5. **Given** something the app needs from the operating system is missing, **When** the user opens
   it, **Then** they are told what is missing rather than seeing nothing happen.

---

### User Story 4 - Repeat and label rolls (Priority: P2)

As a player, I make the same roll several times at once and give it a label, so that I can generate
ability scores or tell results apart.

**Why this priority**: This saves effort, but the same outcome is possible by rolling repeatedly.

**Independent Test**: Roll 4d6 keeping the highest 3, six times, labelled "Ability scores". Check
for six separate results under that label.

**Acceptance Scenarios**:

1. **Given** 4d6 keeping the highest 3 and repeated 6 times, **When** the user rolls, **Then** six
   numbered results are shown in the order rolled, each with its own total and dice, and with no
   combined total.
2. **Given** the label "Goblin attack", **When** the user rolls, **Then** the label is shown
   unchanged with the result.
3. **Given** a label containing markup such as `<b>Goblin</b>`, **When** the user rolls, **Then** it
   is shown as the literal text entered.

---

### User Story 5 - Copy a result (Priority: P3)

As a player, I copy a result as readable text or JSON, so that I can paste it into a group chat or
give it to an AI agent.

**Why this priority**: It completes parity with the CLI's two output formats, but play does not
depend on it.

**Independent Test**: Make a roll, copy it in each format, and check that the pasted content matches
the CLI's format and the result on screen.

**Acceptance Scenarios**:

1. **Given** a result is shown, **When** the user copies it as text, **Then** the pasted text has
   the same content and layout as the CLI's text output.
2. **Given** a result is shown, **When** the user copies it as JSON, **Then** the pasted JSON has
   the same structure as the CLI's JSON output.
3. **Given** the clipboard is unavailable, **When** the user tries to copy, **Then** they are told
   that it failed.

### Edge Cases

- **Choices changed after a roll**: every listed result still shows the roll it came from, so that
  it cannot be mistaken for the new choices.
- **Invalid roll after a valid one**: the error is shown, nothing is added to the list, and earlier
  results are not presented as the outcome of the invalid request.
- **Long sessions**: once the list holds 100 rolls, each new roll removes the oldest. A repeated
  roll counts as one.
- **Text or an empty field where a number is needed**: nothing is rolled, and the message names the
  field.
- **Largest roll**: 100 dice with 10 bonus groups of 100 dice, repeated 100 times, remains readable
  and does not freeze the app. For results this large, the dice may be hidden until asked for, but
  every total stays visible.
- **Reroll limit without a reroll**: the limit cannot be set until a reroll value is given.
- **Keep highest and keep lowest**: these are alternatives, so only one can be chosen.
- **Roll pressed several times quickly**: each accepted press makes one complete roll, and results
  are never mixed.
- **Small windows and enlarged text**: content can be scrolled or rearranged, and no control becomes
  unreachable.
- **Randomness unavailable**: an error is shown, and no weaker source is substituted.
- **App opened twice**: the two windows work independently.

## Requirements *(mandatory)*

### Functional Requirements

**Parity with the CLI**

- **FR-001**: The UI MUST let users make every roll that the CLI accepts. This covers the dice
  string and every rolling option in FR-025 of the [CLI
  specification](../001-dice-roller-cli/spec.md).
- **FR-002**: The UI MUST use the same shared rules as the CLI for rolling and validation, so that
  the same request and the same dice give the same result or rejection in both.
- **FR-003**: The UI MUST NOT offer any way to fix or influence the random values.

**Choosing a roll**

- **FR-004**: Users MUST be able to choose the number of dice, sides, and modifier without knowing
  dice notation.
- **FR-005**: The standard dice (d4, d6, d8, d10, d12, d20, and d100) MUST each be selectable
  directly. Any other number of sides that the CLI accepts MUST also be possible.
- **FR-006**: The app MUST open ready to roll 1d20 with no modifier and no other rules.
- **FR-007**: Normal, advantage, and disadvantage MUST be alternatives, as MUST keeping all, the
  highest, or the lowest dice.
- **FR-008**: Users MUST be able to add and remove individual bonus dice groups, and choose whether
  each is added or subtracted.
- **FR-009**: Each rule MUST have a short plain-language explanation available within the app.
- **FR-010**: Before rolling, the app MUST show the dice and modifier in dice notation, such as
  `2d6+3`, as read-only text, together with every rule in use. No rule may be in effect without
  being visible.
- **FR-011**: Choices MUST remain in place after a roll so that it can be repeated, and users MUST
  be able to reset them all in one action.

**Showing results**

- **FR-012**: Each result MUST show everything required by FR-016 to FR-018 of the CLI
  specification: the total, modifier, any natural 20 or natural 1, and the full history of every
  die.
- **FR-013**: The total MUST be the most prominent part of each result.
- **FR-014**: The app MUST list the results of up to 100 rolls made since it was opened, newest
  first. Each MUST identify the roll that produced it, including its label if given, and the latest
  MUST be easy to tell apart from earlier ones.
- **FR-015**: Repeated rolls MUST appear as separate numbered results in the order rolled, without a
  combined total.
- **FR-016**: Users MUST be able to copy any listed result as text or JSON, in the formats defined
  by the [CLI contract](../001-dice-roller-cli/contracts/cli.md).
- **FR-017**: Users MUST be able to clear the list of results in one action, separate from resetting
  their choices.
- **FR-018**: Each listed result MUST have a "Roll again" button that immediately makes the same
  roll, with the same rules, label, and repetitions, and adds a new result. It MUST NOT change the
  user's current choices or the earlier result. It MUST NOT be called "reroll", which is the name of
  a rolling rule.

**Errors**

- **FR-019**: An invalid request MUST NOT roll any dice. The message MUST appear next to the
  relevant control or the Roll button, and the user's choices MUST be kept so that they can correct
  them.
- **FR-020**: Messages about the roll itself MUST be those of the shared rules. Messages worded by
  the UI MUST NOT mention command-line options.

**Accessibility**

- **FR-021**: Every feature MUST be usable with a keyboard alone, with a visible focus indicator and
  a logical order.
- **FR-022**: Every control MUST have a name that assistive technology can read, and natural 20s and 1s,
  dropped dice, and errors MUST be shown in words, not by colour alone. Beyond that, accessibility is
  best effort. Conformance with a standard such as WCAG is not required.

**Desktop app**

- **FR-023**: The app MUST open in its own window on Windows 11 x64 and the current Ubuntu LTS
  desktop x64, with the same features and roll behaviour on both. It MUST be tested on both before
  release.
- **FR-024**: The app MUST be supplied as a portable download for each platform that runs after
  being extracted, without an installer, administrator rights, or developer tooling. Anything it
  needs that the operating system does not already include MUST be listed in the README.
- **FR-025**: The app MUST work fully offline and MUST NOT be reachable from other devices.
- **FR-026**: The app MUST hold rolls, labels, and other history only in memory while it is open. It
  MUST NOT write them to disk, and MUST NOT send data anywhere.
- **FR-027**: The app MUST show its version, which MUST follow the rules for the CLI in the
  [releases specification](../002-versioned-releases/spec.md).
- **FR-028**: The app MUST be included in releases alongside the CLI, as that specification
  requires. Adding it MUST NOT change the CLI's downloads, options, or output.
- **FR-029**: The README MUST explain how to download and open the app on each platform.

**Appearance**

- **FR-030**: The app MUST open in the system's light or dark theme, and users MUST be able to switch
  between them at any time. The switch lasts until the app closes, and is not
  remembered.
- **FR-031**: The app MUST open maximised, and MUST have its own icon in the title bar and taskbar.

### Key Entities

The UI uses the Roll Request, Dice Group, Die Result, and Roll Result defined in the CLI
specification, and adds one entity:

- **Displayed Result**: the outcome of one roll in the current session: the request that produced
  it, its label, and one Roll Result per repetition. It is lost when it is cleared, when 100 newer
  rolls have been made, or when the app closes.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: At least 4 of 5 people who have never used the CLI make a 1d20+5 roll with advantage
  within 1 minute of first opening the app, without help.
- **SC-002**: Every example roll in the CLI's help can be made in the UI and, for the same dice,
  gives the same total, flags, and die details.
- **SC-003**: Every invalid value or combination listed in FR-021 to FR-023 of the CLI specification
  is either impossible to choose or rejected with a message naming the problem.
- **SC-004**: Repeating the current roll takes one action, and its result appears within half a
  second for any roll of up to 20 dice.
- **SC-005**: The app is ready to use within 5 seconds of being opened.
- **SC-006**: From the release page, a user makes their first roll within 3 minutes on a supported
  machine that has the requirements listed in the README.
- **SC-007**: Every acceptance scenario gives the same outcome on Windows and Linux.
- **SC-008**: Every acceptance scenario can be completed using only a keyboard.

## Assumptions

- Users are the author and a few trusted friends, each running their own copy. No sign-in is needed.
- The maintainer chose the technology for the UI during planning, and the constitution was amended to
  match.
- Phone access is expected later as a separate web UI that reuses the shared rules, but not these
  screens. Nothing is built for it now.
- `--json` chooses an output format in the CLI, so its UI equivalent is copying a result as JSON.
  `--help` is matched by the explanations in FR-009, and `--version` by FR-027.
- Other Linux distributions may work, but are not tested, and problems on them do not block a
  release.
- Downloads are unsigned, so Windows may show a warning when the app is first opened. The README
  explains this.
- The UI is in English only.

### Out of Scope

- Access from phones or other devices over a local network. This is a likely future feature, and
  will need its own decisions about access control and small screens.
- Installers, Start menu entries, and automatic updates
- Typing or pasting dice notation
- Roll history kept after the app closes, saved or favourite rolls, and character sheets
- Seeing other players' rolls
- 3D or animated dice, sound, and themes other than light and dark
- Platforms other than Windows x64 and Linux x64
