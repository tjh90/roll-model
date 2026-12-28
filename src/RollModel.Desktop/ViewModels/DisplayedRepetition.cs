using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>The words and numbers shown for one repetition of a roll.</summary>
/// <param name="result">What was rolled.</param>
/// <param name="heading">Its place among the repetitions, or null if there is only one.</param>
/// <param name="canHideDice">Whether the dice stay hidden until asked for, because there are so many.</param>
internal sealed partial class DisplayedRepetition(RollResult result, string? heading, bool canHideDice)
    : ObservableObject
{
    private DiceGroup[]? _groups;

    public string? Heading => heading;

    public bool CanHideDice => canHideDice;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Groups))]
    public partial bool IsShowingDice { get; set; } = !canHideDice;

    public int Total => result.Total;

    public bool IsNatural20 => result.Natural == Natural.Twenty;

    public bool IsNatural1 => result.Natural == Natural.One;

    /// <summary>The modifier with its sign, or null if there is none.</summary>
    public string? Modifier => result.Modifier == 0
        ? null
        : result.Modifier.ToString("+0;-0", CultureInfo.InvariantCulture);

    /// <summary>The multiplier, such as <c>x10</c>, or null if there is none.</summary>
    public string? Multiplier => result.Multiplier == 1
        ? null
        : string.Create(CultureInfo.InvariantCulture, $"x{result.Multiplier}");

    /// <summary>
    /// The main, added, and subtracted dice, leaving out any that the roll does not have. Empty while the
    /// dice are hidden, so that nothing is created for them.
    /// </summary>
    public IReadOnlyList<DiceGroup> Groups => IsShowingDice ? _groups ??= CreateGroups(result) : [];

    private static DiceGroup[] CreateGroups(RollResult result) =>
    [
        .. new[]
        {
            new DiceGroup("Main", result.Main),
            new DiceGroup("Added", result.Added),
            new DiceGroup("Subtracted", result.Subtracted),
        }.Where(group => group.Dice.Count > 0),
    ];
}
