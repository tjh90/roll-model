# Contract: Core API

The surface that front ends use. Types are described in [data-model.md](../data-model.md).

```csharp
namespace RollModel.Core;

public sealed class DiceRoller
{
    // Uses the secure random source.
    public DiceRoller();

    // rollDie receives a number of sides and returns a face from 1 to that number.
    public DiceRoller(Func<int, int> rollDie);

    // Throws InvalidRollException, before rolling, if the request is invalid.
    public IReadOnlyList<RollResult> Roll(RollRequest request);
}

public sealed class InvalidRollException : Exception;
```

## Output formats

`TextOutput.Format(results)` and `JsonOutput.Format(results)` return a request's results in the formats
defined in the [CLI contract](cli.md), so that every front end can offer the same ones.

## Order of random values

For each repetition, `rollDie` is called for the main dice in order, then rerolls from the lowest
die upwards, then added groups, then subtracted groups. If the request includes added dice in its
rules, the added groups come before the rerolls, which go from the greatest expected gain down.
Tests may rely on this order.

## Validation messages

The first problem found, in the order below, becomes the exception's message. Front ends MUST show
it unchanged. Messages avoid option names, because the UI will not have them. Text in braces is
replaced with values from the request.

Each dice string is checked in full before the next: the main dice, then added groups, then
subtracted groups.

| Problem | Message |
|---------|---------|
| Malformed main dice | `'{dice}' is not a valid roll. Use a form such as 1d20, 2d6+3, or 1d4-1.` |
| Malformed bonus dice | `'{dice}' is not a valid bonus dice group. Use a form such as 1d4, without a modifier.` |
| Dice count | `The number of dice in '{dice}' must be from 1 to 100.` |
| Sides | `The number of sides in '{dice}' must be from 2 to 100.` |
| Modifier | `The modifier in '{dice}' must be from -1000 to +1000.` |
| Too many bonus groups | `A roll can have at most 10 bonus dice groups, but {n} were given.` |
| Advantage or disadvantage with keep | `Advantage and disadvantage already choose which die to keep, so they cannot be combined with a keep rule.` |
| Advantage or disadvantage without a single d20 | `Advantage and disadvantage need a single d20. Use 1d20; the second die is rolled automatically.` |
| Keep count | `The number of dice to keep must be from 1 to {count}, the number of dice rolled.` |
| Added dice included without a reroll or minimum | `Added dice can be included only in a reroll or a minimum, and this roll has neither.` |
| Added dice included when there are none | `This roll has no added dice to include in the reroll or minimum.` |
| Added dice included with advantage or disadvantage | `Advantage and disadvantage cannot be used when the reroll or minimum includes added dice. Roll the added dice separately.` |
| Reroll value | `The reroll value for a d{sides} must be from 1 to {sides - 1}.` |
| Reroll cap | `The reroll limit must be from 1 to 100.` |
| Reroll cap with advantage or disadvantage | `Only one die can be rerolled with advantage or disadvantage, so the reroll limit must be 1.` |
| Minimum | `The minimum for a d{sides} must be from 1 to {sides}.` |
| Repetitions | `The number of repetitions must be from 1 to 100.` |
| Label | `The label must be 1 to 200 characters on one line, without control characters.` |
| Multiplier | `The multiplier must be from 2 to 1000.` |
| Multiplier with a modifier | `A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is multiplied too. Leave out the modifier.` |

For the reroll value and minimum, `{sides}` is the smallest die that the rules apply to: the main die, or the
smallest main or added die if added dice are included.
