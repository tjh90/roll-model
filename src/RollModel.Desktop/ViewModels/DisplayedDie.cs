using RollModel.Core;

namespace RollModel.Desktop.ViewModels;

/// <summary>The words and numbers shown for one die.</summary>
internal sealed class DisplayedDie(DieResult die)
{
    public string Sides => $"d{die.Sides}";

    /// <summary>The first face rolled.</summary>
    public int Value => die.Original;

    public bool IsDropped => die.Dropped;

    /// <summary>What happened after the first roll, or null if nothing did.</summary>
    public string? Changes { get; } = DescribeChanges(die);

    /// <summary>The die in the format of the CLI's text output.</summary>
    public string Line => Changes is null ? $"{Sides} [{Value}]" : $"{Sides} [{Value}, {Changes}]";

    private static string? DescribeChanges(DieResult die)
    {
        List<string> changes = [];
        if (die.Rerolled)
        {
            changes.Add($"rerolled to {die.Face}");
        }

        if (die.Raised)
        {
            changes.Add($"raised to {die.Final}");
        }

        if (die.Dropped)
        {
            changes.Add("dropped");
        }

        return changes.Count > 0 ? string.Join(", ", changes) : null;
    }
}
