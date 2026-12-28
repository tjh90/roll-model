using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

public class RepeatTests
{
    [Fact]
    public void Each_repetition_rolls_its_own_dice()
    {
        IReadOnlyList<RollResult> results = ScriptedDice.Roll(
            new RollRequest
            {
                Dice = "2d6+1",
                Keep = new Keep(KeepWhich.Highest, 1),
                Added = new AddedDice(["1d4"]),
                Times = 3,
            },
            6, 5, 1,
            2, 3, 2,
            1, 1, 3);

        Assert.Equal([8, 6, 5], results.Select(result => result.Total));
    }

    [Fact]
    public void Each_repetition_has_its_own_natural_flag()
    {
        IReadOnlyList<RollResult> results = ScriptedDice.Roll(
            new RollRequest { Dice = "1d20", Times = 3 }, 20, 1, 10);

        Assert.Equal(
            [Natural.Twenty, Natural.One, null], results.Select(result => result.Natural));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    public void Repetitions_within_the_limit_are_made(int times) =>
        Assert.Equal(times, HighestFaces(new RollRequest { Dice = "1d6", Times = times }).Count);

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    [InlineData(101)]
    public void Repetitions_out_of_range_are_rejected(int times) =>
        AssertRejected(
            "The number of repetitions must be from 1 to 100.",
            new RollRequest { Dice = "1d6", Times = times });

    [Theory]
    [InlineData("G")]
    [InlineData("Goblin attack")]
    [InlineData("Épée de Zoë 🗡")]
    public void Labels_are_copied_to_every_result(string label)
    {
        IReadOnlyList<RollResult> results =
            HighestFaces(new RollRequest { Dice = "1d6", Times = 2, Label = label });

        Assert.Equal([label, label], results.Select(result => result.Label));
    }

    [Fact]
    public void Labels_can_have_200_characters_but_no_more()
    {
        string longest = new('x', 200);

        Assert.Equal(
            longest, HighestFaces(new RollRequest { Dice = "1d6", Label = longest })[0].Label);
        AssertLabelRejected(longest + "x");
    }

    [Theory]
    [InlineData("")]
    [InlineData("two\nlines")]
    [InlineData("two\rlines")]
    [InlineData("two\u2028lines")]
    [InlineData("two\u2029lines")]
    [InlineData("a\ttab")]
    [InlineData("\u001b[31mred")]
    public void Unsafe_labels_are_rejected(string label) => AssertLabelRejected(label);

    private static void AssertLabelRejected(string label) =>
        AssertRejected(
            "The label must be 1 to 200 characters on one line, without control characters.",
            new RollRequest { Dice = "1d6", Label = label });

    // No faces are scripted, so rolling any dice would fail the test.
    private static void AssertRejected(string message, RollRequest request) =>
        Assert.Equal(
            message,
            Assert.Throws<InvalidRollException>(() => ScriptedDice.Roll(request)).Message);

    private static IReadOnlyList<RollResult> HighestFaces(RollRequest request) =>
        new DiceRoller(sides => sides).Roll(request);
}
