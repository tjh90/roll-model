# Research: Multiply a Roll

**Date**: 2026-12-28 | **Plan**: [plan.md](./plan.md)

No new technology is needed. These are the design questions that the specification left open, answered from the
current code. Before any change, the build has no warnings and every test passes, apart from 7 that only run on
request.

## 1. Telling `+0` from no modifier

- **Decision**: `DiceString` gains `HasModifier`, set from whether the pattern matched a modifier.
- **Rationale**: the parser reads `6d6+0` and `6d6` as the same thing, but only the second can be multiplied. The
  pattern already knows the difference, and nothing else has to change. The app never writes `+0`, so a modifier
  field holding 0 can be multiplied, as the specification requires.
- **Alternatives considered**:
  - Making `Modifier` nullable: every use would need a fallback, and the number parser already uses null to mean
    "out of range".
  - Looking for `+` or `-` in the text while validating: reads the dice string in a second place.

## 2. Representing the multiplier

- **Decision**: `int? Multiplier` on `RollRequest`, where null means none. `int Multiplier` on `RollResult`, where
  1 means none.
- **Rationale**: a request must tell "none" from an explicit 1, which is rejected. A result must always have a
  number, because the JSON fields come straight from the result type.
- **Alternatives considered**: defaulting the request to 1, as `Times` does. `--multiply 1` would then be accepted.

## 3. Applying it

- **Decision**: `DiceRoller` calculates the dice subtotal, multiplies it, then adds the modifier. The modifier is
  always 0 when there is a multiplier.
- **Rationale**: one formula covers every roll, and leaves the rerolls, minimum, keep, and natural flags alone. The
  largest total is 110,000 x 1000 = 110,000,000, which an `int` holds exactly.
- **Alternatives considered**: multiplying in each front end, which Principle I forbids.

## 4. Order of validation

- **Decision**: check the multiplier after everything else: first its range, then the modifier.
- **Rationale**: existing requests keep the message they get today, and the new lines stay away from the reroll and
  minimum checks.
- **Alternatives considered**: beside the modifier's own limits in `DiceString`, which does not know about the rest
  of the request.

## 5. Showing it

- **Decision**: text output gains a last line, `  Multiplier: x10`, only when a multiplier is used. In JSON,
  `multiplier` follows `modifier`. The app shows `x10` under `Multiplier` in the same way as it shows a modifier.
- **Rationale**: it matches the lines around it, and `x` is plain ASCII. `Modifier: +0` stays, because it is
  documented as always present.
- **Alternatives considered**: putting the sum in the `Total` line, such as `Total: 21 x 10 = 210`. That makes the
  total harder to pick out for anything that reads the text.

## 6. Command-line option

- **Decision**: use the existing `WholeNumber` helper for `--multiply`.
- **Rationale**: it already handles malformed and very large numbers, and the command already rejects missing
  values and repeats. Checked against `--times` in the current build.
- **Alternatives considered**: a multiplier inside the dice string, such as `6d6x10`. The specification asks for an
  option, and a new notation would need its own rules about order.

## 7. Control in the app

- **Decision**: an extra rule named `Multiply`, with a number field named `Multiply by` that starts at 10. It sits
  between `Minimum value` and `Repeat`.
- **Rationale**: it follows the pattern of the other extra rules, which gives it keyboard use, a tooltip, and an
  accessible name. The order matches how the rules apply. 10 suits the distances that prompted the feature.
- **Alternatives considered**: a field beside `Modifier`, always visible. It would suggest that the two can be used
  together, which is the case that is rejected.

## 8. Working with feature 006

- **Decision**: allow `--multiply` with `--include-added`, and apply the multiplier after both kinds of dice are final.
- **Rationale**: feature 006, which was merged first, lets the reroll and minimum cover added dice. That only changes
  the values of dice, and the multiplier uses their final values. No rule is needed for the two together.
- **Order**: the app lists `multiply by {n}` after `include added dice`, because it applies later.

## 9. Wording

- **Decision**: say that "rules differ on whether the modifier is multiplied too", and use a distance of 6d6 x 10 feet
  as the example.
- **Rationale**: version 2.2.0 of the constitution requires public text to be neutral between games. The message still
  gives the reason, and whoever makes the roll knows which rule applies.
- **Alternatives considered**: leaving out the reason. An agent would then be more likely to guess at an order.
