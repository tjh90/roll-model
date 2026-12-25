using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>Dice that play the same part in a roll.</summary>
internal sealed record DiceGroup(string Name, IReadOnlyList<DieResult> Dice)
{
    /// <summary>The dice as one line, in the format of the CLI's text output.</summary>
    public string Line => string.Join(' ', Dice.Select(die => $"d{die.Sides} [{die.Original}]"));
}
