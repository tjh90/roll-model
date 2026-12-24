using System.Globalization;
using System.Text;
using RollModel.Core;

namespace RollModel.Cli;

/// <summary>Formats results for people. Lines end in LF on every platform.</summary>
internal static class TextOutput
{
    public static string Format(IReadOnlyList<RollResult> results)
    {
        StringBuilder text = new();
        foreach (RollResult result in results)
        {
            AppendResult(text, result);
        }

        return text.ToString();
    }

    private static void AppendResult(StringBuilder text, RollResult result)
    {
        string natural = result.Natural is { } face
            ? string.Create(CultureInfo.InvariantCulture, $" (natural {(int)face})")
            : "";
        text.Append(CultureInfo.InvariantCulture, $"Total: {result.Total}{natural}\n");
        text.Append(CultureInfo.InvariantCulture, $"  Main: {FormatDice(result.Main)}\n");
        text.Append(CultureInfo.InvariantCulture, $"  Modifier: {result.Modifier:+0;-0;+0}\n");
    }

    private static string FormatDice(IEnumerable<DieResult> dice) =>
        string.Join(' ', dice.Select(die =>
            string.Create(CultureInfo.InvariantCulture, $"d{die.Sides} [{die.Original}]")));
}
