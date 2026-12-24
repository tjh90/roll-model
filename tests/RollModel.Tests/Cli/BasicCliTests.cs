using System.Security.Cryptography;
using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Cli;

public class BasicCliTests
{
    [Theory]
    [InlineData("1d20+5", new[] { 12 }, "Total: 17\n  Main: d20 [12]\n  Modifier: +5\n")]
    [InlineData("1d4-1", new[] { 3 }, "Total: 2\n  Main: d4 [3]\n  Modifier: -1\n")]
    [InlineData("2d6", new[] { 2, 6 }, "Total: 8\n  Main: d6 [2] d6 [6]\n  Modifier: +0\n")]
    [InlineData("1d20", new[] { 20 }, "Total: 20 (natural 20)\n  Main: d20 [20]\n  Modifier: +0\n")]
    [InlineData("1d20", new[] { 1 }, "Total: 1 (natural 1)\n  Main: d20 [1]\n  Modifier: +0\n")]
    public void Results_are_printed(string dice, int[] faces, string expected) =>
        Assert.Equal(new CliRun(0, expected, ""), CliRun.WithFaces(faces, dice));

    [Fact]
    public void Core_messages_are_shown_unchanged() =>
        AssertRejected("The number of dice in '0d6' must be from 1 to 100.\n", "0d6");

    [Fact]
    public void Missing_dice_are_explained() =>
        AssertRejected("No dice were given. Try 'dice 1d20+5', or 'dice --help' for all options.\n");

    [Theory]
    [InlineData("--nope")]
    [InlineData("extra")]
    [InlineData("@file")]
    [InlineData("[diagram]")]
    public void Unknown_arguments_are_rejected(string argument) =>
        AssertRejected($"Unrecognized command or argument '{argument}'.\n", "1d20", argument);

    [Theory]
    [InlineData("--help")]
    [InlineData("-h")]
    [InlineData("-?")]
    public void Help_is_printed(string option)
    {
        CliRun run = CliRun.WithFaces([], option);

        Assert.Equal(0, run.ExitCode);
        Assert.Contains("--help", run.Output, StringComparison.Ordinal);
        Assert.Contains("2d6+3", run.Output, StringComparison.Ordinal);
        Assert.Empty(run.Error);
    }

    [Fact]
    public void A_failing_random_source_is_reported_without_a_result()
    {
        DiceRoller roller = new(_ => throw new CryptographicException("No randomness."));

        CliRun run = CliRun.WithRoller(roller, "1d20");

        Assert.Equal(new CliRun(1, "", "The roll failed unexpectedly: No randomness.\n"), run);
    }

    private static void AssertRejected(string message, params string[] args) =>
        Assert.Equal(new CliRun(2, "", message), CliRun.WithFaces([], args));
}
