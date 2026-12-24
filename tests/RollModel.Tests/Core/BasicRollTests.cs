using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

public class BasicRollTests
{
    [Theory]
    [InlineData("2d6+3", 11, 2, 6)]
    [InlineData("1d4-1", 2, 3)]
    [InlineData("1d4-5", -4, 1)]
    [InlineData("3d8", 14, 8, 1, 5)]
    public void Total_is_the_dice_plus_the_modifier(string dice, int total, params int[] faces)
    {
        RollResult result = RollOne(dice, faces);

        Assert.Equal(total, result.Total);
        Assert.Equal(faces, result.Main.Select(die => die.Final));
    }

    [Fact]
    public void Plain_dice_are_reported_without_changes()
    {
        RollResult result = RollOne("1d20+5", 12);

        Assert.Equal(
            new DieResult(20, 12, 12, 12, Rerolled: false, Raised: false, Dropped: false),
            Assert.Single(result.Main));
        Assert.Null(result.Label);
        Assert.Empty(result.Added);
        Assert.Empty(result.Subtracted);
    }

    [Theory]
    [InlineData("1d20", 20, Natural.Twenty)]
    [InlineData("1d20-5", 20, Natural.Twenty)]
    [InlineData("1d20", 1, Natural.One)]
    [InlineData("1d20", 19, null)]
    [InlineData("1d20", 2, null)]
    [InlineData("1d6", 1, null)]
    [InlineData("1d100", 20, null)]
    public void Only_a_d20_showing_20_or_1_is_flagged(string dice, int face, Natural? natural) =>
        Assert.Equal(natural, RollOne(dice, face).Natural);

    [Theory]
    [InlineData(20, 7)]
    [InlineData(1, 1)]
    public void Two_d20s_are_never_flagged(int first, int second) =>
        Assert.Null(RollOne("2d20", first, second).Natural);

    [Fact]
    public void Default_dice_reach_every_face_and_stay_in_range()
    {
        DiceRoller roller = new();

        // Missing any one face in 10,000 rolls of a d4 is far less likely than one in a billion.
        HashSet<int> faces = [.. Enumerable.Range(0, 100)
            .SelectMany(_ => roller.Roll(new RollRequest { Dice = "100d4" })[0].Main)
            .Select(die => die.Face)];

        Assert.Equal([1, 2, 3, 4], faces.Order());
    }

    private static RollResult RollOne(string dice, params int[] faces) =>
        Assert.Single(ScriptedDice.Roll(new RollRequest { Dice = dice }, faces));
}
