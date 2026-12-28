using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>Describes a roll in the same words wherever it appears.</summary>
internal static class RollDescription
{
    /// <summary>The dice and modifier, then each rule in use, such as <c>1d20+5, advantage, add 1d4</c>.</summary>
    public static string Describe(RollRequest request) => string.Join(", ", GetParts(request));

    private static IEnumerable<string> GetParts(RollRequest request)
    {
        yield return request.Dice;

        if (request.Mode != RollMode.Normal)
        {
            yield return request.Mode == RollMode.Advantage ? "advantage" : "disadvantage";
        }

        foreach (string dice in request.Added.Add)
        {
            yield return $"add {dice}";
        }

        foreach (string dice in request.Subtract)
        {
            yield return $"subtract {dice}";
        }

        if (request.Keep is { } keep)
        {
            yield return $"keep {(keep.Which == KeepWhich.Highest ? "highest" : "lowest")} {keep.Count}";
        }

        if (request.Reroll is { } reroll)
        {
            string orLower = reroll.Value > 1 ? " or lower" : "";
            string limit = reroll.Limit is { } most
                ? $" on at most {most} {(most == 1 ? "die" : "dice")}"
                : "";
            yield return $"reroll {reroll.Value}{orLower}{limit}";
        }

        if (request.Minimum is { } minimum)
        {
            yield return $"minimum {minimum}";
        }

        if (request.Added.IncludeAdded)
        {
            yield return "include added dice";
        }

        if (request.Multiplier is { } multiplier)
        {
            yield return $"multiply by {multiplier}";
        }

        if (request.Times != 1)
        {
            yield return $"{request.Times} times";
        }
    }
}
