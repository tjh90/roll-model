using CommunityToolkit.Mvvm.ComponentModel;

namespace RollModel.Desktop.ViewModels;

/// <summary>One row of bonus dice. Numbers are kept as typed.</summary>
internal sealed partial class BonusDiceForm : ObservableObject
{
    [ObservableProperty]
    public partial bool IsSubtracted { get; set; }

    [ObservableProperty]
    public partial string? Count { get; set; } = "1";

    [ObservableProperty]
    public partial string? Sides { get; set; } = "4";

    /// <summary>The row's position, counting from 1.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(
        nameof(CountName), nameof(SidesName), nameof(AddName), nameof(SubtractName), nameof(RemoveName))]
    public partial int Number { get; set; }

    // Several rows can be on screen, so every control's name includes the row.
    public string CountName => $"Bonus dice {Number}, number of dice";

    public string SidesName => $"Bonus dice {Number}, sides";

    public string AddName => $"Add bonus dice {Number}";

    public string SubtractName => $"Subtract bonus dice {Number}";

    public string RemoveName => $"Remove bonus dice {Number}";
}
