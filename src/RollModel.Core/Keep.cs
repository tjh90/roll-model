namespace RollModel.Core;

/// <summary>Which end of the main dice to keep.</summary>
public enum KeepWhich
{
    Highest,
    Lowest,
}

/// <summary>Keeps some of the main dice and drops the rest.</summary>
/// <param name="Which">Whether to keep the highest or the lowest dice.</param>
/// <param name="Count">How many dice to keep.</param>
public sealed record Keep(KeepWhich Which, int Count);
