namespace RollModel.Core;

/// <summary>What the caller asked for, before validation.</summary>
public sealed record RollRequest
{
    /// <summary>The main dice and modifier, such as <c>2d6+3</c>.</summary>
    public required string Dice { get; init; }
}
