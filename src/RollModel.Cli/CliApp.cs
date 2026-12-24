using System.CommandLine;
using RollModel.Core;

namespace RollModel.Cli;

/// <summary>Turns command-line arguments into a roll, and prints the result.</summary>
internal static class CliApp
{
    private const int Success = 0;
    private const int UnexpectedFailure = 1;
    private const int InvalidRequest = 2;

    // Response files are off so that @ has no special meaning, such as at the start of a label.
    private static readonly ParserConfiguration _parserConfiguration = new()
    {
        EnablePosixBundling = false,
        ResponseFileTokenReplacer = null,
    };

    public static int Run(string[] args, DiceRoller roller, TextWriter output, TextWriter error)
    {
        Argument<string> dice = new("dice")
        {
            Description = "Dice to roll, with an optional modifier: 1d20, 2d6+3, or 1d4-1.",
        };
        RootCommand command = new("Rolls dice for D&D.") { dice };

        // Errors are handled here because the parser would print help to standard output.
        ParseResult parsed = command.Parse(args, _parserConfiguration);
        if (parsed.Errors.Count > 0)
        {
            bool isDiceMissing = parsed.GetResult(dice) is not { Tokens.Count: > 0 };
            error.WriteLine(isDiceMissing
                ? "No dice were given. Try 'dice 1d20+5', or 'dice --help' for all options."
                : parsed.Errors[0].Message);
            return InvalidRequest;
        }

        // Only help and version have an action.
        if (parsed.Action is not null)
        {
            return parsed.Invoke(new InvocationConfiguration { Output = output, Error = error });
        }

        string text;
        try
        {
            RollRequest request = new() { Dice = parsed.GetRequiredValue(dice) };
            text = TextOutput.Format(roller.Roll(request));
        }
        catch (InvalidRollException exception)
        {
            error.WriteLine(exception.Message);
            return InvalidRequest;
        }
        catch (Exception exception)
        {
            error.WriteLine($"The roll failed unexpectedly: {exception.Message}");
            return UnexpectedFailure;
        }

        output.Write(text);
        return Success;
    }
}
