using RollModel.Cli;
using RollModel.Core;

namespace RollModel.Tests.Cli;

/// <summary>The outcome of running the command line inside the test process.</summary>
internal sealed record CliRun(int ExitCode, string Output, string Error)
{
    /// <summary>Runs with scripted faces, which must all be used.</summary>
    public static CliRun WithFaces(int[] faces, params string[] args)
    {
        ScriptedDice dice = new(faces);
        CliRun run = WithRoller(dice.Roller, args);
        dice.AssertAllUsed();
        return run;
    }

    public static CliRun WithRoller(DiceRoller roller, params string[] args)
    {
        using StringWriter output = new() { NewLine = "\n" };
        using StringWriter error = new() { NewLine = "\n" };
        int exitCode = CliApp.Run(args, roller, output, error);
        return new CliRun(exitCode, output.ToString(), error.ToString());
    }
}
