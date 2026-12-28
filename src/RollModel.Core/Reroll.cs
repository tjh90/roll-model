namespace RollModel.Core;

/// <summary>Rerolls low dice once each.</summary>
/// <param name="Value">Dice showing this value or lower are rerolled.</param>
/// <param name="Limit">The most dice to reroll, furthest below average first, or null for no limit.</param>
public sealed record Reroll(int Value, int? Limit = null);
