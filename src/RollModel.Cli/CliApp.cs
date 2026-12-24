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
        DiceCommand command = new();
        ParseResult parsed = command.Parse(args, _parserConfiguration);

        // Only help and version have an action, apart from errors, which are handled here because
        // the parser would print help to standard output.
        if (parsed.Errors.Count == 0 && parsed.Action is not null)
        {
            return parsed.Invoke(new InvocationConfiguration { Output = output, Error = error });
        }

        if (command.FindError(parsed) is { } problem)
        {
            error.WriteLine(problem);
            return InvalidRequest;
        }

        string text;
        try
        {
            IReadOnlyList<RollResult> results = roller.Roll(command.CreateRequest(parsed));
            text = command.IsJsonWanted(parsed)
                ? JsonOutput.Format(results)
                : TextOutput.Format(results);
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
