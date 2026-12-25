using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>Dice that play the same part in a roll.</summary>
internal sealed class DiceGroup(string name, IReadOnlyList<DieResult> dice)
{
    public string Name => name;

    public IReadOnlyList<DisplayedDie> Dice { get; } = [.. dice.Select(die => new DisplayedDie(die))];

    /// <summary>The dice as one line, in the format of the CLI's text output.</summary>
    public string Line => string.Join(' ', Dice.Select(die => die.Line));
}
