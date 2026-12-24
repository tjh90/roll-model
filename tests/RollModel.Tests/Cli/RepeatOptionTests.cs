using Xunit;

namespace RollModel.Tests.Cli;

public class RepeatOptionTests
{
    [Fact]
    public void Repeated_rolls_are_numbered_under_one_label() => Assert.Equal(
        new CliRun(
            0,
            "Ability scores\n"
                + "Roll 1 of 2\n"
                + "Total: 15\n"
                + "  Main: d6 [6] d6 [5] d6 [4] d6 [3, dropped]\n"
                + "  Modifier: +0\n"
                + "\n"
                + "Roll 2 of 2\n"
                + "Total: 3\n"
                + "  Main: d6 [1] d6 [1] d6 [1] d6 [1, dropped]\n"
                + "  Modifier: +0\n",
            ""),
        CliRun.WithFaces(
            [6, 5, 4, 3, 1, 1, 1, 1],
            "4d6", "--keep-highest", "3", "--times", "2", "--label", "Ability scores"));

    [Fact]
    public void One_repetition_is_not_numbered() => Assert.Equal(
        new CliRun(0, "Total: 4\n  Main: d6 [4]\n  Modifier: +0\n", ""),
        CliRun.WithFaces([4], "1d6", "--times", "1"));

    [Theory]
    [InlineData("@home")]
    [InlineData("--dashes")]
    [InlineData("Épée")]
    [InlineData("it's \"quoted\"")]
    public void Labels_are_printed_unchanged(string label)
    {
        string expected = $"{label}\nTotal: 4\n  Main: d6 [4]\n  Modifier: +0\n";

        Assert.Equal(new CliRun(0, expected, ""), CliRun.WithFaces([4], "1d6", "--label", label));
        Assert.Equal(new CliRun(0, expected, ""), CliRun.WithFaces([4], "1d6", $"--label={label}"));
    }

    [Theory]
    [InlineData("The number of repetitions must be from 1 to 100.", "--times", "0")]
    [InlineData("--times needs a whole number, not 'x'.", "--times", "x")]
    [InlineData("--times can be given only once.", "--times", "1", "--times", "2")]
    [InlineData("--label can be given only once.", "--label", "a", "--label", "b")]
    [InlineData(
        "The label must be 1 to 200 characters on one line, without control characters.",
        "--label", "")]
    public void Invalid_options_are_rejected(string message, params string[] options) =>
        Assert.Equal(
            new CliRun(2, "", message + "\n"), CliRun.WithFaces([], ["1d6", .. options]));
}
