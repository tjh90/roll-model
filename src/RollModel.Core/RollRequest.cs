namespace RollModel.Core;

/// <summary>What the caller asked for, before validation.</summary>
public sealed record RollRequest
{
    /// <summary>The main dice and modifier, such as <c>2d6+3</c>.</summary>
    public required string Dice { get; init; }

    /// <summary>Advantage or disadvantage, which need a single d20 and exclude a keep rule.</summary>
    public RollMode Mode { get; init; } = RollMode.Normal;

    /// <summary>Which main dice to keep, or null to keep them all.</summary>
    public Keep? Keep { get; init; }

    /// <summary>Which low dice to reroll, or null for none.</summary>
    public Reroll? Reroll { get; init; }

    /// <summary>Dice below this value count as this value.</summary>
    public int? Minimum { get; init; }

    /// <summary>Bonus dice to add, and whether the reroll and minimum apply to them.</summary>
    public AddedDice Added { get; init; } = new([]);

    /// <summary>Bonus dice to subtract, such as <c>1d4</c>. No other rules apply to them.</summary>
    public IReadOnlyList<string> Subtract { get; init; } = [];

    /// <summary>What to multiply the dice by, or null for nothing. Needs dice without a modifier.</summary>
    public int? Multiplier { get; init; }

    /// <summary>How many times to make the whole roll.</summary>
    public int Times { get; init; } = 1;

    /// <summary>Text that is copied to every result, to tell rolls apart.</summary>
    public string? Label { get; init; }
}
