using System.CommandLine.Parsing;
using RollModel.Cli;
using RollModel.Core;
using RollModel.Desktop.ViewModels;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>Makes every documented example in both the CLI and the app, with the same dice.</summary>
public class ParityTests
{
    /// <summary>The choices in the app that make the same roll as each example.</summary>
    private static readonly Dictionary<string, Action<RollForm>> _choices = new()
    {
        ["dice 1d20+5"] = form => form.Modifier = "5",
        ["dice 1d20+5 --advantage --add 1d4"] = form =>
        {
            form.Modifier = "5";
            form.Mode = RollMode.Advantage;
            form.HasBonusDice = true;
        },
        ["dice 1d20+3 --subtract 1d4"] = form =>
        {
            form.Modifier = "3";
            RollFormTests.AddRow(form, isSubtracted: true, "1", "4");
        },
        ["dice 4d6 --keep-highest 3 --times 6 --label \"Scores\""] = form =>
        {
            (form.Count, form.Die) = ("4", "6");
            (form.IsKeeping, form.KeepCount) = (true, "3");
            (form.IsRepeating, form.Times) = (true, "6");
            (form.HasLabel, form.Label) = (true, "Scores");
        },
        ["dice 2d6+3 --min 3"] = form =>
        {
            (form.Count, form.Die, form.Modifier) = ("2", "6", "3");
            (form.HasMinimum, form.Minimum) = (true, "3");
        },
        ["dice 2d6+3 --add 1d8 --min 3 --include-added"] = form =>
        {
            (form.Count, form.Die, form.Modifier) = ("2", "6", "3");
            RollFormTests.AddRow(form, isSubtracted: false, "1", "8");
            (form.HasMinimum, form.Minimum, form.IncludeAdded) = (true, "3", true);
        },
        ["dice 1d20+2 --reroll 1"] = form => (form.Modifier, form.IsRerolling) = ("2", true),
        ["dice 3d10+2 --keep-highest 2 --min 2"] = form =>
        {
            (form.Count, form.Die, form.Modifier) = ("3", "10", "2");
            (form.IsKeeping, form.KeepCount) = (true, "2");
            form.HasMinimum = true;
        },
        ["dice 8d6 --reroll 2 --reroll-limit 3"] = form =>
        {
            (form.Count, form.Die) = ("8", "6");
            (form.IsRerolling, form.RerollValue) = (true, "2");
            (form.HasRerollLimit, form.RerollLimit) = (true, "3");
        },
        ["dice 2d10 --add 4d6 --reroll 2 --reroll-limit 3 --include-added"] = form =>
        {
            (form.Count, form.Die) = ("2", "10");
            RollFormTests.AddRow(form, isSubtracted: false, "4", "6");
            (form.IsRerolling, form.RerollValue) = (true, "2");
            (form.HasRerollLimit, form.RerollLimit, form.IncludeAdded) = (true, "3", true);
        },
        ["dice 6d6 --multiply 10"] = form => (form.Count, form.Die, form.HasMultiplier) = ("6", "6", true),
        ["dice 1d20+5 --json"] = form => form.Modifier = "5",
    };

    public static TheoryData<string> Examples => [.. File.ReadAllLines("examples.txt")];

    [Theory]
    [MemberData(nameof(Examples))]
    public async Task The_app_and_the_CLI_give_the_same_output(string example)
    {
        Assert.True(_choices.ContainsKey(example), $"Add the app's choices for '{example}' to this test.");
        string? copied = null;
        RollSession session = new(CreateRoller(), text =>
        {
            copied = text;
            return Task.CompletedTask;
        });
        _choices[example](session.Form);
        session.RollCommand.Execute(null);
        Assert.Null(session.Error);

        await session.CopyAsTextCommand.ExecuteAsync(session.Latest);
        Assert.Equal(RunCli(example, isJson: false), copied);
        await session.CopyAsJsonCommand.ExecuteAsync(session.Latest);
        Assert.Equal(RunCli(example, isJson: true), copied);
    }

    private static string RunCli(string example, bool isJson)
    {
        // The first word is the program's name.
        IEnumerable<string> args =
            CommandLineParser.SplitCommandLine(example).Skip(1).Where(argument => argument != "--json");
        StringWriter output = new();
        int exitCode =
            CliApp.Run([.. args, .. isJson ? ["--json"] : Array.Empty<string>()], CreateRoller(), output, TextWriter.Null);
        Assert.Equal(0, exitCode);
        return output.ToString();
    }

    /// <summary>Rolls 1, 2, 3, and so on, starting again after the highest face, so that every rule applies.</summary>
    private static DiceRoller CreateRoller()
    {
        int count = 0;
        return new DiceRoller(sides => (count++ % sides) + 1);
    }
}
