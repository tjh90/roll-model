namespace RollModel.Core;

/// <summary>One die's journey from the first face rolled to the value that counts.</summary>
/// <param name="Sides">Number of sides.</param>
/// <param name="Original">The first face rolled.</param>
/// <param name="Face">The face after any reroll.</param>
/// <param name="Final">The value after any minimum.</param>
/// <param name="Rerolled">Whether the die was rerolled, even if it showed the same face again.</param>
/// <param name="Raised">Whether the minimum raised the die.</param>
/// <param name="Dropped">Whether the die is left out of the total.</param>
public sealed record DieResult(
    int Sides,
    int Original,
    int Face,
    int Final,
    bool Rerolled,
    bool Raised,
    bool Dropped);
