using System.CommandLine;
using System.CommandLine.Parsing;
using System.Globalization;
using RollModel.Core;

namespace RollModel.Cli;

/// <summary>Defines the command's options, and turns them into a roll request.</summary>
internal sealed class DiceCommand : RootCommand
{
    private readonly Argument<string> _dice = new("dice")
    {
        Description = "Dice to roll, with an optional modifier: 1d20, 2d6+3, or 1d4-1.",
    };

    private readonly Option<bool> _advantage =
        Flag("--advantage", "Roll two d20s and keep the highest. Needs 1d20.");

    private readonly Option<bool> _disadvantage =
        Flag("--disadvantage", "Roll two d20s and keep the lowest. Needs 1d20.");

    private readonly Option<int?> _keepHighest =
        WholeNumber("--keep-highest", "Keep only the highest N dice.");

    private readonly Option<int?> _keepLowest =
        WholeNumber("--keep-lowest", "Keep only the lowest N dice.");

    private readonly Option<int?> _reroll =
        WholeNumber("--reroll", "Reroll dice showing N or lower, once each.");

    private readonly Option<int?> _rerollLimit =
        WholeNumber("--reroll-limit", "Reroll at most N dice, lowest first. Needs --reroll.");

    private readonly Option<int?> _minimum =
        WholeNumber("--min", "Count dice below N as N.");

    private readonly Option<string[]> _add =
        BonusDice("--add", "Add bonus dice, such as 1d4. Can be repeated.");

    private readonly Option<string[]> _subtract =
        BonusDice("--subtract", "Subtract bonus dice, such as 1d4. Can be repeated.");

    private readonly Option<int?> _times =
        WholeNumber("--times", "Make the whole roll N times.");

    private readonly Option<string> _label = new("--label")
    {
        Description = "Print a label with the result.",
        HelpName = "TEXT",
    };

    private readonly Option<bool> _json =
        Flag("--json", "Print the result as JSON instead of text.");

    public DiceCommand()
        : base("Rolls dice for D&D.")
    {
        Add(_dice);
        Add(_advantage);
        Add(_disadvantage);
        Add(_keepHighest);
        Add(_keepLowest);
        Add(_reroll);
        Add(_rerollLimit);
        Add(_minimum);
        Add(_add);
        Add(_subtract);
        Add(_times);
        Add(_label);
        Add(_json);
    }

    /// <summary>Describes the first problem with the options, or returns null if there is none.</summary>
    public string? FindError(ParseResult parsed)
    {
        // The parser accepts repeated flags, so repeats are checked here for every option.
        OptionResult? repeated = parsed.CommandResult.Children
            .OfType<OptionResult>()
            .FirstOrDefault(result =>
                result.IdentifierTokenCount > 1 && result.Option != _add && result.Option != _subtract);
        if (repeated is not null)
        {
            return $"{repeated.Option.Name} can be given only once.";
        }

        if (parsed.GetResult(_dice) is not { Tokens.Count: > 0 })
        {
            return "No dice were given. Try 'dice 1d20+5', or 'dice --help' for all options.";
        }

        return parsed.Errors.Count > 0 ? parsed.Errors[0].Message : FindConflict(parsed);
    }

    public bool IsJsonWanted(ParseResult parsed) => parsed.GetValue(_json);

    /// <summary>Builds the request. The options must have no errors.</summary>
    public RollRequest CreateRequest(ParseResult parsed) => new()
    {
        Dice = parsed.GetRequiredValue(_dice),
        Mode = parsed.GetValue(_advantage) ? RollMode.Advantage
            : parsed.GetValue(_disadvantage) ? RollMode.Disadvantage
            : RollMode.Normal,
        Keep = parsed.GetValue(_keepHighest) is { } highest ? new Keep(KeepWhich.Highest, highest)
            : parsed.GetValue(_keepLowest) is { } lowest ? new Keep(KeepWhich.Lowest, lowest)
            : null,
        Reroll = parsed.GetValue(_reroll) is { } value
            ? new Reroll(value, parsed.GetValue(_rerollLimit))
            : null,
        Minimum = parsed.GetValue(_minimum),
        Add = parsed.GetValue(_add) ?? [],
        Subtract = parsed.GetValue(_subtract) ?? [],
        Times = parsed.GetValue(_times) ?? 1,
        Label = parsed.GetValue(_label),
    };

    /// <summary>Finds option pairs that a roll request cannot express, so the core never sees them.</summary>
    private string? FindConflict(ParseResult parsed)
    {
        if (parsed.GetValue(_advantage) && parsed.GetValue(_disadvantage))
        {
            return "Advantage and disadvantage cancel out. Roll a plain 1d20 instead.";
        }

        if (parsed.GetValue(_keepHighest) is not null && parsed.GetValue(_keepLowest) is not null)
        {
            return "Use either --keep-highest or --keep-lowest, not both.";
        }

        return parsed.GetValue(_rerollLimit) is not null && parsed.GetValue(_reroll) is null
            ? "--reroll-limit needs --reroll."
            : null;
    }

    private static Option<bool> Flag(string name, string description) => new(name)
    {
        Description = description,
        Arity = ArgumentArity.Zero,
    };

    private static Option<string[]> BonusDice(string name, string description) => new(name)
    {
        Description = description,
        HelpName = "DICE",
    };

    private static Option<int?> WholeNumber(string name, string description) => new(name)
    {
        Description = description,
        HelpName = "N",
        CustomParser = result =>
        {
            string text = result.Tokens[0].Value;
            int? number = ParseWholeNumber(text);
            if (number is null)
            {
                result.AddError($"{name} needs a whole number, not '{text}'.");
            }

            return number;
        },
    };

    /// <summary>
    /// Reads a whole number. Numbers too large to store become the nearest that can be stored, so
    /// that the core reports them as out of range.
    /// </summary>
    private static int? ParseWholeNumber(string text)
    {
        if (int.TryParse(
            text, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out int number))
        {
            return number;
        }

        ReadOnlySpan<char> digits = text is ['-' or '+', ..] ? text.AsSpan(1) : text;
        if (digits.IsEmpty || digits.ContainsAnyExceptInRange('0', '9'))
        {
            return null;
        }

        return text[0] == '-' ? int.MinValue : int.MaxValue;
    }
}
