# Contract: Command Line

```text
dice <dice> [options]
```

Options are listed in FR-025 of the [specification](../spec.md), except `--include-added`, which is defined in the
[added dice specification](../../006-added-dice-rules/spec.md), and `--multiply N`, which is defined in the
[multiply specification](../../005-multiply-roll/spec.md). `--version`, `-h`, and `-?` also
work, as the parser provides them.

## Exit codes and streams

| Exit code | Meaning | Standard output | Standard error |
|-----------|---------|-----------------|----------------|
| 0 | Success, help, or version | The result | Empty |
| 1 | Unexpected failure, such as no random source | Empty | A message |
| 2 | Invalid request | Empty | A message |

Error messages are plain text, even with `--json`. Messages about the roll itself come unchanged
from the [core](./core-api.md). The CLI words only messages about options: unknown, repeated, or
conflicting options, and values that are not whole numbers.

Both streams use UTF-8. PowerShell sessions on Windows may read captured output in an older
encoding, which garbles accented labels in text output. Running `[Console]::OutputEncoding =
[Text.Encoding]::UTF8` first fixes that. JSON output is plain ASCII, so it is never affected.

## Parsing rules

- Options may come before or after the dice string.
- `--add` and `--subtract` may be repeated, with one dice group each time. Any other option may be
  given only once.
- Flags take no value, so `--json false` is an error.
- `@` has no special meaning.
- `--option value` and `--option=value` are equivalent.

## Conflicting options

A roll request cannot express these conflicts, so the CLI rejects them itself, before calling the
core:

| Options | Message |
|---------|---------|
| `--advantage` with `--disadvantage` | `Advantage and disadvantage cancel out. Roll a plain 1d20 instead.` |
| `--keep-highest` with `--keep-lowest` | `Use either --keep-highest or --keep-lowest, not both.` |
| `--reroll-limit` without `--reroll` | `--reroll-limit needs --reroll.` |

A repeated option is rejected with `{option} can be given only once.`, and a malformed number with
`{option} needs a whole number, not '{value}'.`

## Text output

`dice 1d20+5 --advantage --add 1d4 --label "Goblin attack"`

```text
Goblin attack
Total: 28 (natural 20)
  Main: d20 [8, dropped] d20 [20]
  Added: d4 [3]
  Modifier: +5
```

`dice 3d10+2 --keep-highest 2 --min 2 --reroll 1 --times 2`

```text
Roll 1 of 2
Total: 13
  Main: d10 [1, rerolled to 1, raised to 2, dropped] d10 [7] d10 [4]
  Modifier: +2

Roll 2 of 2
Total: 18
  Main: d10 [9] d10 [3, dropped] d10 [7]
  Modifier: +2
```

- The label appears once, on the first line.
- `Roll X of N` and the blank line between results appear only when there is more than one result.
- Each die shows its original value, then whichever apply, in this order: `rerolled to {face}`,
  `raised to {final}`, `dropped`.
- Added dice show `rerolled to` and `raised to` only with `--include-added`. They are never dropped.
- `Added` and `Subtracted` appear only when there are such dice. `Modifier` always appears with its
  sign, including `+0`.
- `Multiplier` comes last, such as `Multiplier: x10`, and appears only when a multiplier is used.

## JSON output

Always one compact line holding an array, with one result object per repetition. Every field below
is always present. Non-ASCII characters in labels may be escaped, and parse back to the original
text.

| Result field | Type | Meaning |
|--------------|------|---------|
| `label` | string or null | The label, or null if none was given |
| `total` | integer | The total of the roll |
| `modifier` | integer | The modifier, or 0 |
| `multiplier` | integer | The multiplier, or 1 |
| `natural` | 20, 1, or null | The natural 20 or natural 1 flag, or null if neither applies |
| `main` | array of dice | Main dice in the order rolled, including dropped dice |
| `added` | array of dice | Added bonus dice; may be empty |
| `subtracted` | array of dice | Subtracted bonus dice, as positive values; may be empty |

| Die field | Type | Meaning |
|-----------|------|---------|
| `sides` | integer | Number of sides |
| `original` | integer | The first face rolled |
| `face` | integer | The face after any reroll |
| `final` | integer | The value after any minimum |
| `rerolled` | boolean | Whether the die was rerolled |
| `raised` | boolean | Whether the minimum raised the die |
| `dropped` | boolean | Whether the die was left out of the total |

The C# types in the core define this format. Tests compare the exact JSON for known dice, so that it
cannot change by accident.

`dice 1d20+2 --reroll 1 --json`, formatted here for reading:

```json
[
  {
    "label": null,
    "total": 16,
    "modifier": 2,
    "multiplier": 1,
    "natural": null,
    "main": [
      {
        "sides": 20,
        "original": 1,
        "face": 14,
        "final": 14,
        "rerolled": true,
        "raised": false,
        "dropped": false
      }
    ],
    "added": [],
    "subtracted": []
  }
]
```

## Help

`--help` describes every option, states the order in which rules apply, and includes the examples in
[quickstart.md](../quickstart.md).
