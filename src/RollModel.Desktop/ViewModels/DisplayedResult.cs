using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>One entry in the list of results. It never changes.</summary>
/// <param name="Number">Counts up from 1 for each roll since the app opened.</param>
/// <param name="Request">What was rolled.</param>
/// <param name="Results">One result for each repetition.</param>
internal sealed record DisplayedResult(
    int Number, RollRequest Request, IReadOnlyList<RollResult> Results)
{
    public string Heading => $"Roll {Number}";

    public string Description => RollDescription.Describe(Request);

    public IReadOnlyList<DisplayedRepetition> Repetitions { get; } =
        [.. Results.Select(result => new DisplayedRepetition(result))];
}
