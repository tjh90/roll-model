namespace RollModel.Core;

/// <summary>The outcome of one repetition of a roll.</summary>
/// <param name="Label">The label from the request.</param>
/// <param name="Total">
/// Kept main dice, plus added dice, minus subtracted dice, times the multiplier, plus the modifier.
/// </param>
/// <param name="Modifier">The modifier, or 0.</param>
/// <param name="Multiplier">The multiplier, or 1. The modifier is 0 when this is more than 1.</param>
/// <param name="Natural">Set when exactly one d20 is kept and it shows 20 or 1.</param>
/// <param name="Main">Every main die in the order rolled, including dropped dice.</param>
/// <param name="Added">Every added bonus die.</param>
/// <param name="Subtracted">Every subtracted bonus die, as positive values.</param>
public sealed record RollResult(
    string? Label,
    int Total,
    int Modifier,
    int Multiplier,
    Natural? Natural,
    IReadOnlyList<DieResult> Main,
    IReadOnlyList<DieResult> Added,
    IReadOnlyList<DieResult> Subtracted);
