using CommunityToolkit.Mvvm.ComponentModel;
using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>One entry in the list of results.</summary>
/// <param name="number">Counts up from 1 for each roll since the app opened.</param>
/// <param name="request">What was rolled.</param>
/// <param name="results">One result for each repetition.</param>
internal sealed partial class DisplayedResult(
    int number, RollRequest request, IReadOnlyList<RollResult> results) : ObservableObject
{
    private const int MaxDiceShown = 1000;

    public int Number => number;

    public RollRequest Request => request;

    public IReadOnlyList<RollResult> Results => results;

    public string Heading => $"Roll {Number}";

    public string? Label => request.Label;

    public string Description { get; } = RollDescription.Describe(request);

    public bool IsRepeated => results.Count > 1;

    public IReadOnlyList<DisplayedRepetition> Repetitions { get; } = CreateRepetitions(results);

    /// <summary>How the last attempt to copy this result went, or null if something else has been done since.</summary>
    [ObservableProperty]
    public partial string? CopyMessage { get; set; }

    private static DisplayedRepetition[] CreateRepetitions(IReadOnlyList<RollResult> results)
    {
        int dice = results.Sum(result => result.Main.Count + result.Added.Count + result.Subtracted.Count);
        return
        [
            .. results.Select((result, index) => new DisplayedRepetition(
                result,
                results.Count > 1 ? $"{index + 1} of {results.Count}" : null,
                canHideDice: dice > MaxDiceShown)),
        ];
    }
}
