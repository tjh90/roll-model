using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>Everything on screen. Each window has one.</summary>
internal sealed partial class RollSession(DiceRoller roller) : ObservableObject
{
    private const int MaxResults = 100;

    private int _rollCount;

    [ObservableProperty]
    public partial RollForm Form { get; private set; } = new();

    /// <summary>Every listed result, newest first.</summary>
    public IReadOnlyList<DisplayedResult> Results => Latest is null ? [] : [Latest, .. Earlier];

    [ObservableProperty]
    public partial DisplayedResult? Latest { get; private set; }

    /// <summary>Every listed result except the latest, newest first.</summary>
    public ObservableCollection<DisplayedResult> Earlier { get; } = [];

    [ObservableProperty]
    public partial string? Error { get; private set; }

    [RelayCommand]
    private void Roll() => TryRoll(Form.CreateRequest);

    [RelayCommand]
    private void RollAgain(DisplayedResult result) => TryRoll(() => result.Request);

    [RelayCommand]
    private void ClearResults()
    {
        Latest = null;
        Earlier.Clear();
    }

    [RelayCommand]
    private void Reset()
    {
        Form = new RollForm();
        Error = null;
    }

    private void TryRoll(Func<RollRequest> createRequest)
    {
        try
        {
            RollRequest request = createRequest();
            Add(request, roller.Roll(request));
            Error = null;
        }
        catch (InvalidRollException exception)
        {
            Error = exception.Message;
        }
        catch (Exception exception)
        {
            Error = $"The roll failed unexpectedly: {exception.Message}";
        }
    }

    private void Add(RollRequest request, IReadOnlyList<RollResult> results)
    {
        if (Latest is not null)
        {
            Earlier.Insert(0, Latest);
        }

        if (Earlier.Count == MaxResults)
        {
            Earlier.RemoveAt(MaxResults - 1);
        }

        Latest = new DisplayedResult(++_rollCount, request, results);
    }
}
