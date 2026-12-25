using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>The state of one window.</summary>
internal sealed partial class RollSession(DiceRoller roller) : ObservableObject
{
    [ObservableProperty]
    public partial string Count { get; set; } = "1";

    [ObservableProperty]
    public partial string? Total { get; private set; }

    [RelayCommand]
    private void Roll()
    {
        try
        {
            Total = $"Total: {roller.Roll(new RollRequest { Dice = $"{Count}d20" })[0].Total}";
        }
        catch (InvalidRollException exception)
        {
            Total = exception.Message;
        }
    }
}
