namespace RollModel.Core;

/// <summary>Rerolls low main dice once each.</summary>
/// <param name="Value">Dice showing this value or lower are rerolled.</param>
/// <param name="Limit">The most dice to reroll, lowest first, or null for no limit.</param>
public sealed record Reroll(int Value, int? Limit = null);
