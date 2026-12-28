# Contract: Desktop UI

What the window contains and how it behaves. Tests find controls by the names given here, which are
also what screen readers announce. The data behind them is in [data-model.md](../data-model.md).

## Layout

The window is titled `Roll Model` and has two regions: **Choose a roll** and **Results**. They sit side
by side in a wide window and one above the other in a narrow one. Everything can be reached by scrolling
down, never sideways. The window follows the system's display scale.

- **Size**: the window opens maximised. Restoring it gives a smaller, centred window that fits a 1080p screen at
  150% scale.
- **Icon**: a d20 with a different pastel colour for each face, in the title bar and taskbar, and on the Windows executable.
- **Always visible**: in a wide window, the error message, `Your roll`, `Reset choices`, and `Roll` stay at the
  bottom of **Choose a roll** while the choices above them scroll. The `Dark mode` switch and the version stay
  at the bottom of **Results** in the same way.
- **Dark mode**: a switch named `Dark mode`. When the app opens, it matches the system's setting. Changing it
  affects this window until the app closes.
- **Accent colour**: blue marks the Roll button, selected choices, links, and the dice outlines. It is
  set in one place for each theme, and every use refers to it. The greys are neutral, so that any accent suits
  them.

## Choose a roll

Pressing Enter in any field rolls. Number fields are plain text fields, so that anything typed into them
is either used or reported, never silently replaced.

| Control | Kind | Name |
|---------|------|------|
| Standard dice | Large radio buttons, each with an outline of the die: d4, d6, d8, d10, d12, d20, d100, Other | `Die` |
| Other sides | Number, shown for Other | `Sides` |
| Count | Number, with buttons to change it by 1, down to 1 | `Number of dice` |
| Modifier | Number, with buttons to change it by 1 | `Modifier` |
| Advantage | Radio buttons: Normal, Advantage, Disadvantage | `Advantage` |
| Extra rules | On or off buttons, one for each rule below | `Bonus dice`, `Keep some dice`, `Reroll low dice`, `Minimum value`, `Multiply`, `Repeat`, `Label` |
| Summary | Read-only text | `Your roll` |
| Roll | Main button | `Roll` |
| Reset | Button | `Reset choices` |

Turning on an extra rule shows its controls below the buttons. Turning it off hides them and removes the rule,
so a rule in use is never hidden.

| Extra rule | Controls | Name |
|------------|----------|------|
| Bonus dice | A row each: Add or Subtract, number of dice, sides, and Remove. Starts with one row. | `Bonus dice 1`, and so on |
| | Button, unavailable once there are 10 rows | `Add bonus dice` |
| | Checkbox, shown only while a row is set to Add and `Reroll low dice` or `Minimum value` is on | `Apply reroll and minimum to added dice` |
| Keep some dice | Radio buttons: Highest, Lowest | `Keep` |
| | Number | `Dice to keep` |
| Reroll low dice | Number | `Reroll this value or lower` |
| | Checkbox, then a number | `Limit rerolls`, `Most dice to reroll` |
| Minimum value | Number | `Count lower dice as` |
| Multiply | Number | `Multiply by` |
| Repeat | Number | `Times to roll` |
| Label | Text | `Label` |

- Focus starts on `Roll`, so Enter or Space rolls as soon as the app opens.
- Every rule has one sentence of explanation, shown with its controls. For an extra rule, it is also the
  button's tooltip, so that it can be read before turning the rule on.
- `Your roll` shows the notation, then each rule in use, such as `1d20+5, advantage, add 1d4`. It
  ends the reroll and minimum with `include added dice` if they cover those. While a number is
  missing, it shows the message that rolling would give.
- Removing a bonus dice row moves focus to the next row, or to `Add bonus dice` if there is none. Removing
  the only row turns the rule off and moves focus to its button.
- Adding the tenth row moves focus to that row, because `Add bonus dice` becomes unavailable. `Clear results`
  moves focus to `Roll`, because the button disappears.

## Errors

- The message appears directly above the Roll button and is a live region.
- Messages from the core are shown unchanged. They are listed in the [core
  contract](../../001-dice-roller-cli/contracts/core-api.md).
- The UI words only these:

| Problem | Message |
|---------|---------|
| Empty or malformed number | `{field name} needs a whole number.` |
| Copying failed | `The result could not be copied.` |
| Unexpected failure | `The roll failed unexpectedly: {reason}` |

For a bonus dice row, `{field name}` includes the row, such as `Bonus dice 1, number of dice`. The
copying message appears beside the button that was pressed.

## Results

Results are listed newest first. When there are none, the region says `No rolls yet.`

Each result is a group with a heading, `Roll {number}`, followed by the label if there is one. It
shows:

- the roll, in the same words as `Your roll`;
- the total, in the largest text, followed by `Natural 20` or `Natural 1` in words if it applies;
- main, added, and subtracted dice, the modifier unless it is 0, and any multiplier, such as `x10`;
- buttons named `Roll again`, `Copy as text`, and `Copy as JSON`.

The latest result is marked `Latest` in words. `Clear results` appears above the list when it is not
empty.

**Latest and earlier**: the latest result shows each die as a tile, with its value in large text and its sides
and any words below. Earlier results are listed under `Earlier rolls` and show their dice as lines of text, in
the format of the CLI's text output. Both have the same buttons.

**Dice**: each shows its sides and first value, then in words any of `rerolled to {face}`, `raised to
{final}`, and `dropped`, in that order. Style may reinforce the words but never replace them.

**Repetitions**: one group holds them all, each headed `{n} of {times}` with its own total and dice.
There is no combined total.

**More than 1,000 dice**: each repetition's dice are hidden behind a `Show dice` control, and are created
only when it is opened. Totals stay visible.

**Screen readers**: the latest total is a live region, so that it can be announced.

## Copying

| Button | Clipboard content |
|--------|-------------------|
| `Copy as text` | Exactly what the CLI prints for the same result |
| `Copy as JSON` | Exactly what the CLI prints with `--json` |

`Copied` appears beside the button until the next action. Both formats are defined in the [CLI contract](../../001-dice-roller-cli/contracts/cli.md).

## Version

The version is shown at the bottom of the window, beside the `Dark mode` switch. It follows the rules for `dice --version` in the
[release contract](../../002-versioned-releases/contracts/release.md).

## Starting

| Situation | Behaviour |
|-----------|-----------|
| A file beside the app, or a system library, is missing | A message names what is missing and says to extract the whole download again. It appears in a message box on Windows, and in a `zenity` dialog on Linux if that is available. It also goes to standard error. The exit code is 1. On Windows, copies of a missing file in other programs' folders are never used. |
| Already open | A second, independent window opens. |

The app takes no command-line options.

## Downloads

| Platform | File | To open |
|----------|------|---------|
| Windows x64 | `roll-model-<version>-win-x64.zip` | `roll-model.exe` |
| Linux x64 | `roll-model-<version>-linux-x64.tar.gz` | `roll-model`, marked as executable |

Each archive holds one folder, `roll-model-<version>`, because the app needs the files beside it. The
folder also holds the project's `LICENSE`, a `THIRD-PARTY-NOTICES.txt`, and a `licences` folder with the
notices that some libraries supply. Debug symbols are left out. The
CLI's downloads are unchanged.
