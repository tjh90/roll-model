using Xunit;

namespace RollModel.Tests.Cli;

public class MultiplyOptionTests
{
    [Fact]
    public void Text_shows_the_multiplier_last() => AssertPrints(
        "Total: 210\n"
            + "  Main: d6 [1] d6 [2] d6 [3] d6 [4] d6 [5] d6 [6]\n"
            + "  Modifier: +0\n"
            + "  Multiplier: x10\n",
        [1, 2, 3, 4, 5, 6],
        "6d6", "--multiply", "10");

    [Fact]
    public void Each_repetition_shows_its_own_multiplied_total() => AssertPrints(
        "Roll 1 of 2\n"
            + "Total: 30\n"
            + "  Main: d6 [3]\n"
            + "  Modifier: +0\n"
            + "  Multiplier: x10\n"
            + "\n"
            + "Roll 2 of 2\n"
            + "Total: 50\n"
            + "  Main: d6 [5]\n"
            + "  Modifier: +0\n"
            + "  Multiplier: x10\n",
        [3, 5],
        "1d6", "--multiply=10", "--times", "2");

    [Fact]
    public void Json_has_the_multiplier() => AssertPrints(
        """[{"label":null,"total":30,"modifier":0,"multiplier":10,"natural":null,"main":["""
            + """{"sides":4,"original":3,"face":3,"final":3"""
            + ""","rerolled":false,"raised":false,"dropped":false}"""
            + """],"added":[],"subtracted":[]}]"""
            + "\n",
        [3],
        "1d4", "--multiply", "10", "--json");

    [Theory]
    [InlineData("1d10+500", "25")]
    [InlineData("2d6-1", "2")]
    [InlineData("6d6+0", "10")]
    public void A_roll_with_a_modifier_is_rejected(string dice, string multiplier) => AssertRejected(
        "A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is "
            + "multiplied too. Leave out the modifier.",
        dice, "--multiply", multiplier);

    [Theory]
    [InlineData("-2")]
    [InlineData("1")]
    [InlineData("1001")]
    [InlineData("99999999999")]
    public void Numbers_out_of_range_are_rejected(string multiplier) =>
        AssertRejected("The multiplier must be from 2 to 1000.", "6d6", "--multiply", multiplier);

    [Theory]
    [InlineData("1.5")]
    [InlineData("ten")]
    public void Malformed_numbers_are_rejected(string multiplier) => AssertRejected(
        $"--multiply needs a whole number, not '{multiplier}'.", "6d6", "--multiply", multiplier);

    [Fact]
    public void A_missing_number_is_rejected() =>
        AssertRejected("Required argument missing for option: '--multiply'.", "6d6", "--multiply");

    [Fact]
    public void Repeats_are_rejected_even_with_the_same_number() => AssertRejected(
        "--multiply can be given only once.", "6d6", "--multiply", "10", "--multiply", "10");

    private static void AssertPrints(string expected, int[] faces, params string[] args) =>
        Assert.Equal(new CliRun(0, expected, ""), CliRun.WithFaces(faces, args));

    // No faces are scripted, so rolling any dice would fail the test.
    private static void AssertRejected(string message, params string[] args) =>
        Assert.Equal(new CliRun(2, "", message + "\n"), CliRun.WithFaces([], args));
}
