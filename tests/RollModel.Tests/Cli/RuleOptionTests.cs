using Xunit;

namespace RollModel.Tests.Cli;

public class RuleOptionTests
{
    [Fact]
    public void Attack_with_Bless() => AssertPrints(
        "Total: 28 (natural 20)\n"
            + "  Main: d20 [8, dropped] d20 [20]\n"
            + "  Added: d4 [3]\n"
            + "  Modifier: +5\n",
        [8, 20, 3],
        "1d20+5", "--advantage", "--add", "1d4");

    [Fact]
    public void Attack_with_disadvantage() => AssertPrints(
        "Total: 8\n  Main: d20 [8] d20 [20, dropped]\n  Modifier: +0\n",
        [8, 20],
        "--disadvantage", "1d20");

    [Fact]
    public void Save_under_Bane() => AssertPrints(
        "Total: 9\n  Main: d20 [10]\n  Subtracted: d4 [4]\n  Modifier: +3\n",
        [10, 4],
        "1d20+3", "--subtract", "1d4");

    [Fact]
    public void Several_bonus_groups() => AssertPrints(
        "Total: 15\n"
            + "  Main: d20 [10]\n"
            + "  Added: d4 [1] d6 [2] d6 [3]\n"
            + "  Subtracted: d8 [1]\n"
            + "  Modifier: +0\n",
        [10, 1, 2, 3, 1],
        "1d20", "--add", "1d4", "--subtract", "1d8", "--add=2d6");

    [Fact]
    public void Every_main_dice_rule_together() => AssertPrints(
        "Total: 13\n"
            + "  Main: d10 [1, rerolled to 1, raised to 2, dropped] d10 [7] d10 [4]\n"
            + "  Modifier: +2\n",
        [1, 7, 4, 1],
        "3d10+2", "--keep-highest", "2", "--min", "2", "--reroll", "1");

    [Fact]
    public void Keep_lowest() => AssertPrints(
        "Total: 2\n  Main: d6 [2] d6 [5, dropped]\n  Modifier: +0\n",
        [2, 5],
        "2d6", "--keep-lowest", "1");

    [Fact]
    public void Limited_reroll() => AssertPrints(
        "Total: 8\n  Main: d6 [2] d6 [1, rerolled to 6]\n  Modifier: +0\n",
        [2, 1, 6],
        "2d6", "--reroll", "2", "--reroll-limit", "1");

    [Fact]
    public void Minimum_that_includes_added_dice() => AssertPrints(
        "Total: 14\n"
            + "  Main: d6 [1, raised to 3] d6 [5]\n"
            + "  Added: d8 [2, raised to 3]\n"
            + "  Modifier: +3\n",
        [1, 5, 2],
        "2d6+3", "--add", "1d8", "--min", "3", "--include-added");

    [Fact]
    public void Limited_reroll_that_includes_added_dice() => AssertPrints(
        "Total: 27\n"
            + "  Main: d10 [2, rerolled to 8] d10 [9]\n"
            + "  Added: d6 [1] d6 [2] d6 [2] d6 [5]\n"
            + "  Modifier: +0\n",
        [2, 9, 1, 2, 2, 5, 8],
        "2d10", "--add", "4d6", "--reroll", "2", "--reroll-limit", "1", "--include-added");

    [Theory]
    [InlineData(
        "Advantage and disadvantage cancel out. Roll a plain 1d20 instead.",
        "--advantage", "--disadvantage")]
    [InlineData(
        "Use either --keep-highest or --keep-lowest, not both.",
        "--keep-highest", "1", "--keep-lowest", "1")]
    [InlineData("--reroll-limit needs --reroll.", "--reroll-limit", "1")]
    [InlineData(
        "The minimum for a d4 must be from 1 to 4.",
        "--add", "1d4", "--min", "5", "--include-added")]
    [InlineData(
        "This roll has no added dice to include in the reroll or minimum.",
        "--min", "5", "--include-added")]
    public void Conflicting_options_are_rejected(string message, params string[] options) =>
        AssertRejected(message, options);

    [Theory]
    [InlineData("--advantage", "--advantage", "--advantage")]
    [InlineData("--disadvantage", "--disadvantage", "--disadvantage")]
    [InlineData("--min", "--min", "1", "--min", "2")]
    [InlineData("--include-added", "--include-added", "--include-added")]
    [InlineData("--keep-highest", "--keep-highest", "1", "--keep-highest", "1")]
    public void Repeated_options_are_rejected(string name, params string[] options) =>
        AssertRejected($"{name} can be given only once.", options);

    [Theory]
    [InlineData("x")]
    [InlineData("")]
    [InlineData("-")]
    [InlineData("1.5")]
    [InlineData("--advantage")]
    public void Malformed_numbers_are_rejected(string value) =>
        AssertRejected($"--min needs a whole number, not '{value}'.", "--min", value);

    [Theory]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("99999999999")]
    [InlineData("-99999999999")]
    public void Numbers_out_of_range_get_the_core_message(string value) =>
        AssertRejected("The minimum for a d20 must be from 1 to 20.", "--min", value);

    [Fact]
    public void Missing_values_are_rejected() =>
        AssertRejected("Required argument missing for option: '--min'.", "--min");

    [Fact]
    public void Flags_do_not_take_a_value() =>
        AssertRejected("Unrecognized command or argument 'false'.", "--advantage", "false");

    [Fact]
    public void Include_added_does_not_take_a_value() =>
        AssertRejected("Unrecognized command or argument 'false'.", "--include-added", "false");

    [Fact]
    public void Each_bonus_option_takes_one_group() =>
        AssertRejected("Unrecognized command or argument '1d6'.", "--add", "1d4", "1d6");

    private static void AssertPrints(string expected, int[] faces, params string[] args) =>
        Assert.Equal(new CliRun(0, expected, ""), CliRun.WithFaces(faces, args));

    private static void AssertRejected(string message, params string[] options) =>
        Assert.Equal(
            new CliRun(2, "", message + "\n"), CliRun.WithFaces([], ["1d20", .. options]));
}
