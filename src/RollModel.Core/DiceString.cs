using System.Globalization;
using System.Text.RegularExpressions;

namespace RollModel.Core;

/// <summary>A dice string, such as <c>2d6+3</c>, split into numbers within the allowed limits.</summary>
/// <param name="Count">The number of dice.</param>
/// <param name="Sides">The number of sides on each die.</param>
/// <param name="Modifier">The modifier, or 0.</param>
/// <param name="HasModifier">Whether a modifier was written, even if it is 0.</param>
internal sealed partial record DiceString(int Count, int Sides, int Modifier, bool HasModifier)
{
    private const int MaxCount = 100;
    private const int MinSides = 2;
    private const int MaxSides = 100;
    private const int MaxModifier = 1000;

    public static DiceString ParseRoll(string text)
    {
        Match match = Pattern().Match(text);
        if (!match.Success)
        {
            throw new InvalidRollException(
                $"'{text}' is not a valid roll. Use a form such as 1d20, 2d6+3, or 1d4-1.");
        }

        return Parse(text, match);
    }

    public static DiceString ParseBonus(string text)
    {
        Match match = Pattern().Match(text);
        if (!match.Success || match.Groups["modifier"].Success)
        {
            throw new InvalidRollException(
                $"'{text}' is not a valid bonus dice group. Use a form such as 1d4, without a modifier.");
        }

        return Parse(text, match);
    }

    private static DiceString Parse(string text, Match match)
    {
        int count = ParseNumber(match.Groups["count"], 1, MaxCount, whenMissing: 1)
            ?? throw new InvalidRollException(
                $"The number of dice in '{text}' must be from 1 to {MaxCount}.");
        int sides = ParseNumber(match.Groups["sides"], MinSides, MaxSides, whenMissing: null)
            ?? throw new InvalidRollException(
                $"The number of sides in '{text}' must be from {MinSides} to {MaxSides}.");
        int modifier = ParseNumber(match.Groups["modifier"], -MaxModifier, MaxModifier, whenMissing: 0)
            ?? throw new InvalidRollException(
                $"The modifier in '{text}' must be from -{MaxModifier} to +{MaxModifier}.");

        return new DiceString(count, sides, modifier, match.Groups["modifier"].Success);
    }

    /// <summary>Returns null if the number is out of range, including too large to store.</summary>
    private static int? ParseNumber(Group group, int min, int max, int? whenMissing)
    {
        if (group.Length == 0)
        {
            return whenMissing;
        }

        bool isStorable = int.TryParse(
            group.ValueSpan,
            NumberStyles.AllowLeadingSign,
            CultureInfo.InvariantCulture,
            out int number);
        return isStorable && number >= min && number <= max ? number : null;
    }

    [GeneratedRegex(@"\A(?<count>[0-9]*)[dD](?<sides>[0-9]+)(?<modifier>[+-][0-9]+)?\z")]
    private static partial Regex Pattern();
}
