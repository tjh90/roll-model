using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

public class DiceStringTests
{
    // Every die shows its highest face, so the dice reveal how the string was read.
    private static readonly DiceRoller _highestFaces = new(sides => sides);

    [Theory]
    [InlineData("1d20", 1, 20, 0)]
    [InlineData("d20", 1, 20, 0)]
    [InlineData("1D20", 1, 20, 0)]
    [InlineData("2d6+3", 2, 6, 3)]
    [InlineData("1d4-1", 1, 4, -1)]
    [InlineData("1d6+0", 1, 6, 0)]
    [InlineData("1d2", 1, 2, 0)]
    [InlineData("100d100+1000", 100, 100, 1000)]
    [InlineData("100d100-1000", 100, 100, -1000)]
    public void Valid_strings_are_read(string dice, int count, int sides, int modifier)
    {
        RollResult result = Assert.Single(_highestFaces.Roll(new RollRequest { Dice = dice }));

        Assert.Equal(count, result.Main.Count);
        Assert.All(result.Main, die => Assert.Equal(sides, die.Sides));
        Assert.Equal(modifier, result.Modifier);
        Assert.Equal((count * sides) + modifier, result.Total);
    }

    [Theory]
    [InlineData("")]
    [InlineData("20")]
    [InlineData("d")]
    [InlineData("1d")]
    [InlineData("-1d6")]
    [InlineData("1d6+")]
    [InlineData("1d6+1+1")]
    [InlineData("1d6+1d4")]
    [InlineData("1d%")]
    [InlineData("1.5d6")]
    [InlineData("1d20 + 5")]
    [InlineData(" 1d20")]
    [InlineData("1d20\n")]
    [InlineData("١d٦")]
    [InlineData("--nope")]
    public void Malformed_strings_are_rejected(string dice) =>
        AssertRejected(
            dice, $"'{dice}' is not a valid roll. Use a form such as 1d20, 2d6+3, or 1d4-1.");

    [Theory]
    [InlineData("0d6")]
    [InlineData("101d6")]
    [InlineData("99999999999d6")]
    public void Counts_out_of_range_are_rejected(string dice) =>
        AssertRejected(dice, $"The number of dice in '{dice}' must be from 1 to 100.");

    [Theory]
    [InlineData("1d0")]
    [InlineData("1d1")]
    [InlineData("1d101")]
    [InlineData("1d99999999999")]
    public void Sides_out_of_range_are_rejected(string dice) =>
        AssertRejected(dice, $"The number of sides in '{dice}' must be from 2 to 100.");

    [Theory]
    [InlineData("1d6+1001")]
    [InlineData("1d6-1001")]
    [InlineData("1d6+99999999999")]
    [InlineData("1d6-99999999999")]
    public void Modifiers_out_of_range_are_rejected(string dice) =>
        AssertRejected(dice, $"The modifier in '{dice}' must be from -1000 to +1000.");

    private static void AssertRejected(string dice, string message)
    {
        // No faces are scripted, so rolling any dice would fail the test.
        InvalidRollException exception = Assert.Throws<InvalidRollException>(
            () => ScriptedDice.Roll(new RollRequest { Dice = dice }));

        Assert.Equal(message, exception.Message);
    }
}
