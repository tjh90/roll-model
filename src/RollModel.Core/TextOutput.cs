using System.Globalization;
using System.Text;

namespace RollModel.Core;

/// <summary>Formats results for people. Lines end in LF on every platform.</summary>
public static class TextOutput
{
    public static string Format(IReadOnlyList<RollResult> results)
    {
        StringBuilder text = new();

        // Every result has the same label.
        if (results[0].Label is { } label)
        {
            text.Append(label).Append('\n');
        }

        for (int index = 0; index < results.Count; index++)
        {
            if (results.Count > 1)
            {
                string blankLine = index > 0 ? "\n" : "";
                text.Append(
                    CultureInfo.InvariantCulture,
                    $"{blankLine}Roll {index + 1} of {results.Count}\n");
            }

            AppendResult(text, results[index]);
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
        AppendBonus(text, "Added", result.Added);
        AppendBonus(text, "Subtracted", result.Subtracted);
        text.Append(CultureInfo.InvariantCulture, $"  Modifier: {result.Modifier:+0;-0;+0}\n");
        if (result.Multiplier != 1)
        {
            text.Append(CultureInfo.InvariantCulture, $"  Multiplier: x{result.Multiplier}\n");
        }
    }

    private static void AppendBonus(StringBuilder text, string name, IReadOnlyList<DieResult> dice)
    {
        if (dice.Count > 0)
        {
            text.Append(CultureInfo.InvariantCulture, $"  {name}: {FormatDice(dice)}\n");
        }
    }

    private static string FormatDice(IEnumerable<DieResult> dice) =>
        string.Join(' ', dice.Select(FormatDie));

    private static string FormatDie(DieResult die)
    {
        string rerolled = die.Rerolled ? $", rerolled to {die.Face}" : "";
        string raised = die.Raised ? $", raised to {die.Final}" : "";
        string dropped = die.Dropped ? ", dropped" : "";
        return $"d{die.Sides} [{die.Original}{rerolled}{raised}{dropped}]";
    }
}
