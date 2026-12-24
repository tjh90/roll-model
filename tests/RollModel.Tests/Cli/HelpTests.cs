using System.CommandLine;
using RollModel.Cli;
using Xunit;

namespace RollModel.Tests.Cli;

public class HelpTests
{
    private static readonly string _help = CliRun.WithFaces([], "--help").Output;

    public static TheoryData<string> Options =>
        [.. new DiceCommand().Options.Select(option => option.Name)];

    // The same file that CI runs in PowerShell and Bash.
    public static TheoryData<string> Examples => [.. File.ReadAllLines("examples.txt")];

    [Theory]
    [MemberData(nameof(Options))]
    public void Every_option_is_described(string name)
    {
        string line = Assert.Single(
            _help.Split('\n'),
            line => line.StartsWith("  -", StringComparison.Ordinal)
                && line.Split(' ', ',').Contains(name));

        // At least two spaces separate an option from its description.
        Assert.Matches(@"\S {2,}\S", line);
    }

    [Theory]
    [MemberData(nameof(Examples))]
    public void Every_documented_example_is_included(string example) =>
        Assert.Contains($"  {example}\n", _help, StringComparison.Ordinal);

    [Fact]
    public void The_order_of_the_rules_is_stated() =>
        Assert.Contains("reroll, then minimum, then keep", _help, StringComparison.Ordinal);
}
