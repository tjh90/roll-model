namespace RollModel.Core;

/// <summary>Bonus dice that are added to the total.</summary>
/// <param name="Add">The groups of dice, such as <c>1d4</c>.</param>
/// <param name="IncludeAdded">Whether the reroll and minimum apply to these dice as well as the main dice.</param>
public sealed record AddedDice(IReadOnlyList<string> Add, bool IncludeAdded = false);
