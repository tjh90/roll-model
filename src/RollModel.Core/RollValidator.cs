namespace RollModel.Core;

/// <summary>Checks a whole request before any dice are rolled.</summary>
internal static class RollValidator
{
    private const int MaxBonusGroups = 10;
    private const int MaxRerollLimit = 100;
    private const int MaxTimes = 100;
    private const int MinMultiplier = 2;
    private const int MaxMultiplier = 1000;
    private const int MaxLabelLength = 200;

    /// <exception cref="InvalidRollException">The first problem found.</exception>
    public static ValidRoll Validate(RollRequest request)
    {
        DiceString main = DiceString.ParseRoll(request.Dice);
        DiceString[] added = [.. request.Added.Add.Select(DiceString.ParseBonus)];
        DiceString[] subtracted = [.. request.Subtract.Select(DiceString.ParseBonus)];

        int bonusGroups = added.Length + subtracted.Length;
        Require(
            bonusGroups <= MaxBonusGroups,
            $"A roll can have at most {MaxBonusGroups} bonus dice groups, but {bonusGroups} were given.");

        ValidateMode(request, main);
        ValidateKeep(request.Keep, main);
        ValidateIncludeAdded(request);

        // A value that suits the smallest die suits every larger one.
        int sides = request.Added.IncludeAdded
            ? Math.Min(main.Sides, added.Min(group => group.Sides))
            : main.Sides;
        ValidateReroll(request, sides);
        Require(
            request.Minimum is null || IsBetween(request.Minimum.Value, 1, sides),
            $"The minimum for a d{sides} must be from 1 to {sides}.");
        Require(
            IsBetween(request.Times, 1, MaxTimes),
            $"The number of repetitions must be from 1 to {MaxTimes}.");
        Require(
            request.Label is null || IsValidLabel(request.Label),
            $"The label must be 1 to {MaxLabelLength} characters on one line, without control "
                + "characters.");
        ValidateMultiplier(request.Multiplier, main);

        return new ValidRoll(request, main, added, subtracted);
    }

    private static void ValidateMode(RollRequest request, DiceString main)
    {
        if (request.Mode == RollMode.Normal)
        {
            return;
        }

        Require(
            request.Keep is null,
            "Advantage and disadvantage already choose which die to keep, so they cannot be "
                + "combined with a keep rule.");
        Require(
            main is { Count: 1, Sides: 20 },
            "Advantage and disadvantage need a single d20. Use 1d20; the second die is rolled "
                + "automatically.");
    }

    private static void ValidateKeep(Keep? keep, DiceString main) =>
        Require(
            keep is null || IsBetween(keep.Count, 1, main.Count),
            $"The number of dice to keep must be from 1 to {main.Count}, the number of dice rolled.");

    private static void ValidateIncludeAdded(RollRequest request)
    {
        if (!request.Added.IncludeAdded)
        {
            return;
        }

        Require(
            request.Reroll is not null || request.Minimum is not null,
            "Added dice can be included only in a reroll or a minimum, and this roll has neither.");
        Require(
            request.Added.Add.Count > 0,
            "This roll has no added dice to include in the reroll or minimum.");
        Require(
            request.Mode == RollMode.Normal,
            "Advantage and disadvantage cannot be used when the reroll or minimum includes added "
                + "dice. Roll the added dice separately.");
    }

    private static void ValidateReroll(RollRequest request, int sides)
    {
        if (request.Reroll is not { } reroll)
        {
            return;
        }

        Require(
            IsBetween(reroll.Value, 1, sides - 1),
            $"The reroll value for a d{sides} must be from 1 to {sides - 1}.");
        Require(
            reroll.Limit is null || IsBetween(reroll.Limit.Value, 1, MaxRerollLimit),
            $"The reroll limit must be from 1 to {MaxRerollLimit}.");
        Require(
            request.Mode == RollMode.Normal || reroll.Limit is null or 1,
            "Only one die can be rerolled with advantage or disadvantage, so the reroll limit must "
                + "be 1.");
    }

    private static void ValidateMultiplier(int? multiplier, DiceString main)
    {
        Require(
            multiplier is null || IsBetween(multiplier.Value, MinMultiplier, MaxMultiplier),
            $"The multiplier must be from {MinMultiplier} to {MaxMultiplier}.");
        Require(
            multiplier is null || !main.HasModifier,
            "A roll with a modifier cannot be multiplied, because rules differ on whether the "
                + "modifier is multiplied too. Leave out the modifier.");
    }

    private static bool IsValidLabel(string label) =>
        IsBetween(label.Length, 1, MaxLabelLength) && !label.Any(IsControlOrLineBreak);

    // Unicode's own line and paragraph separators do not count as control characters.
    private static bool IsControlOrLineBreak(char character) =>
        char.IsControl(character) || character is '\u2028' or '\u2029';

    private static bool IsBetween(int value, int min, int max) => value >= min && value <= max;

    private static void Require(bool isValid, string message)
    {
        if (!isValid)
        {
            throw new InvalidRollException(message);
        }
    }
}
