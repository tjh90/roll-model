using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

public class ValidationTests
{
    [Theory]
    [InlineData("")]
    [InlineData("4")]
    [InlineData("1d4+1")]
    [InlineData("1d4+0")]
    [InlineData("-1d4")]
    public void Malformed_bonus_dice_are_rejected(string bonus)
    {
        string message = $"'{bonus}' is not a valid bonus dice group. "
            + "Use a form such as 1d4, without a modifier.";

        AssertRejected(message, new RollRequest { Dice = "1d20", Added = new AddedDice([bonus]) });
        AssertRejected(message, new RollRequest { Dice = "1d20", Subtract = [bonus] });
    }

    [Fact]
    public void Bonus_dice_have_the_same_limits_as_main_dice()
    {
        AssertRejected(
            "The number of dice in '101d4' must be from 1 to 100.",
            new RollRequest { Dice = "1d20", Added = new AddedDice(["101d4"]) });
        AssertRejected(
            "The number of sides in '1d101' must be from 2 to 100.",
            new RollRequest { Dice = "1d20", Subtract = ["1d101"] });
    }

    [Fact]
    public void Bonus_groups_are_limited_across_both_kinds()
    {
        string[] five = ["1d4", "1d4", "1d4", "1d4", "1d4"];

        AssertAccepted(new RollRequest { Dice = "1d20", Added = new AddedDice(five), Subtract = five });
        AssertRejected(
            "A roll can have at most 10 bonus dice groups, but 11 were given.",
            new RollRequest { Dice = "1d20", Added = new AddedDice([.. five, "1d4"]), Subtract = five });
    }

    [Theory]
    [InlineData(RollMode.Advantage)]
    [InlineData(RollMode.Disadvantage)]
    public void Advantage_and_disadvantage_have_their_own_rules(RollMode mode)
    {
        RollRequest valid = new() { Dice = "1d20", Mode = mode };

        AssertAccepted(valid);
        AssertAccepted(valid with { Reroll = new Reroll(1, Limit: 1) });
        AssertRejected(
            "Advantage and disadvantage already choose which die to keep, so they cannot be "
                + "combined with a keep rule.",
            valid with { Keep = new Keep(KeepWhich.Highest, 1) });
        AssertRejected(
            "Only one die can be rerolled with advantage or disadvantage, so the reroll limit must "
                + "be 1.",
            valid with { Reroll = new Reroll(1, Limit: 2) });

        foreach (string dice in new[] { "2d20", "1d6" })
        {
            AssertRejected(
                "Advantage and disadvantage need a single d20. Use 1d20; the second die is rolled "
                    + "automatically.",
                valid with { Dice = dice });
        }
    }

    [Theory]
    [InlineData(KeepWhich.Highest)]
    [InlineData(KeepWhich.Lowest)]
    public void Keep_count_is_limited_by_the_dice_rolled(KeepWhich which)
    {
        RollRequest valid = new() { Dice = "3d6", Keep = new Keep(which, 1) };

        AssertAccepted(valid);
        AssertAccepted(valid with { Keep = new Keep(which, 3) });
        foreach (int count in new[] { -1, 0, 4, 5 })
        {
            AssertRejected(
                "The number of dice to keep must be from 1 to 3, the number of dice rolled.",
                valid with { Keep = new Keep(which, count) });
        }
    }

    [Fact]
    public void Reroll_value_must_leave_a_face_that_is_not_rerolled()
    {
        RollRequest valid = new() { Dice = "1d6", Reroll = new Reroll(1) };

        AssertAccepted(valid);
        AssertAccepted(valid with { Reroll = new Reroll(5) });
        foreach (int value in new[] { 0, 6 })
        {
            AssertRejected(
                "The reroll value for a d6 must be from 1 to 5.",
                valid with { Reroll = new Reroll(value) });
        }
    }

    [Fact]
    public void Reroll_limit_is_checked()
    {
        RollRequest valid = new() { Dice = "1d6", Reroll = new Reroll(1, Limit: 1) };

        AssertAccepted(valid);
        AssertAccepted(valid with { Reroll = new Reroll(1, Limit: 100) });
        foreach (int limit in new[] { 0, 101 })
        {
            AssertRejected(
                "The reroll limit must be from 1 to 100.",
                valid with { Reroll = new Reroll(1, limit) });
        }
    }

    [Fact]
    public void Minimum_must_be_a_face_of_the_die()
    {
        RollRequest valid = new() { Dice = "1d6", Minimum = 1 };

        AssertAccepted(valid);
        AssertAccepted(valid with { Minimum = 6 });
        foreach (int minimum in new[] { 0, 7 })
        {
            AssertRejected(
                "The minimum for a d6 must be from 1 to 6.", valid with { Minimum = minimum });
        }
    }

    private static void AssertAccepted(RollRequest request) =>
        Assert.NotEmpty(new DiceRoller(sides => sides).Roll(request));

    // No faces are scripted, so rolling any dice would fail the test.
    private static void AssertRejected(string message, RollRequest request) =>
        Assert.Equal(
            message,
            Assert.Throws<InvalidRollException>(() => ScriptedDice.Roll(request)).Message);
}
