namespace RollModel.Core;

/// <summary>A request that has passed validation, with its dice strings parsed.</summary>
internal sealed record ValidRoll(
    RollRequest Request,
    DiceString Main,
    IReadOnlyList<DiceString> Added,
    IReadOnlyList<DiceString> Subtracted);
