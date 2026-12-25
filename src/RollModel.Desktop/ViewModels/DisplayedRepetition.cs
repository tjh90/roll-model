using System.Globalization;
using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>The words and numbers shown for one repetition of a roll.</summary>
internal sealed class DisplayedRepetition(RollResult result)
{
    public int Total => result.Total;

    public bool IsNatural20 => result.Natural == Natural.Twenty;

    public bool IsNatural1 => result.Natural == Natural.One;

    /// <summary>The modifier with its sign, or null if there is none.</summary>
    public string? Modifier => result.Modifier == 0
        ? null
        : result.Modifier.ToString("+0;-0", CultureInfo.InvariantCulture);

    public IReadOnlyList<DiceGroup> Groups { get; } = [new DiceGroup("Main", result.Main)];
}
