using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

public class RollRuleTests
{
    [Theory]
    [InlineData(RollMode.Advantage, 21)]
    [InlineData(RollMode.Disadvantage, 14)]
    public void Advantage_and_disadvantage_keep_one_of_two_d20s(RollMode mode, int total)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "1d20+5", Mode = mode, Added = new AddedDice(["1d4"]) }, 8, 15, 1);

        Assert.Equal(total, result.Total);
        Assert.Equal([mode == RollMode.Advantage, mode == RollMode.Disadvantage], Dropped(result));
        Assert.Equal(1, Assert.Single(result.Added).Final);
    }

    [Fact]
    public void Bane_subtracts_its_die()
    {
        RollResult result = RollOne(new RollRequest { Dice = "1d20+3", Subtract = ["1d4"] }, 10, 4);

        Assert.Equal(9, result.Total);
        Assert.Equal(4, Assert.Single(result.Subtracted).Final);
    }

    [Fact]
    public void Great_Weapon_Fighting_raises_low_dice()
    {
        RollResult result = RollOne(new RollRequest { Dice = "2d6+3", Minimum = 3 }, 1, 5);

        Assert.Equal(11, result.Total);
        Assert.Equal(
            [
                new DieResult(6, 1, 1, 3, Rerolled: false, Raised: true, Dropped: false),
                new DieResult(6, 5, 5, 5, Rerolled: false, Raised: false, Dropped: false),
            ],
            result.Main);
    }

    [Fact]
    public void A_die_equal_to_the_minimum_is_not_raised() =>
        Assert.False(RollOne(new RollRequest { Dice = "1d6", Minimum = 3 }, 3).Main[0].Raised);

    [Theory]
    [InlineData(14, 16)]
    [InlineData(1, 3)]
    public void Halfling_Luck_rerolls_once_and_the_new_face_stands(int newFace, int total)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "1d20+2", Reroll = new Reroll(1) }, 1, newFace);

        Assert.Equal(total, result.Total);
        Assert.Equal(
            new DieResult(20, 1, newFace, newFace, Rerolled: true, Raised: false, Dropped: false),
            Assert.Single(result.Main));
    }

    [Fact]
    public void A_reroll_stands_even_if_worse()
    {
        RollResult result = RollOne(new RollRequest { Dice = "1d6", Reroll = new Reroll(3) }, 3, 1);

        Assert.Equal(1, result.Total);
    }

    [Fact]
    public void Minimum_applies_before_keep()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "3d10+2", Keep = new Keep(KeepWhich.Highest, 2), Minimum = 2 },
            1,
            7,
            4);

        Assert.Equal(13, result.Total);
        Assert.Equal(
            new DieResult(10, 1, 1, 2, Rerolled: false, Raised: true, Dropped: true), result.Main[0]);
        Assert.Equal([true, false, false], Dropped(result));
    }

    [Fact]
    public void Reroll_applies_before_minimum_and_keep()
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "2d6",
                Reroll = new Reroll(1),
                Minimum = 3,
                Keep = new Keep(KeepWhich.Highest, 1),
            },
            1,
            5,
            2);

        Assert.Equal(5, result.Total);
        Assert.Equal(
            new DieResult(6, 1, 2, 3, Rerolled: true, Raised: true, Dropped: true), result.Main[0]);
    }

    [Fact]
    public void Keep_uses_the_face_after_a_reroll()
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "2d6",
                Reroll = new Reroll(1),
                Keep = new Keep(KeepWhich.Highest, 1),
            },
            1,
            5,
            6);

        Assert.Equal(6, result.Total);
        Assert.Equal([false, true], Dropped(result));
    }

    [Theory]
    [InlineData(RollMode.Advantage)]
    [InlineData(RollMode.Disadvantage)]
    public void Only_one_die_is_rerolled_with_advantage_or_disadvantage(RollMode mode)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "1d20", Mode = mode, Reroll = new Reroll(1) }, 1, 1, 12);

        Assert.Equal([true, false], result.Main.Select(die => die.Rerolled));
        Assert.Equal(mode == RollMode.Advantage ? 12 : 1, result.Total);
    }

    [Fact]
    public void A_capped_reroll_takes_the_lowest_dice_first()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "4d6", Reroll = new Reroll(3, Limit: 2) }, 3, 1, 5, 2, 6, 4);

        // The 1 is rerolled before the 2, so it takes the first new face.
        Assert.Equal([3, 6, 5, 4], result.Main.Select(die => die.Face));
        Assert.Equal([false, true, false, true], result.Main.Select(die => die.Rerolled));
    }

    [Fact]
    public void A_capped_reroll_breaks_ties_by_roll_order()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "3d6", Reroll = new Reroll(2, Limit: 1) }, 5, 2, 2, 6);

        Assert.Equal([5, 6, 2], result.Main.Select(die => die.Face));
    }

    [Fact]
    public void An_uncapped_reroll_takes_every_low_die()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "3d6", Reroll = new Reroll(2) }, 2, 1, 3, 4, 5);

        Assert.Equal([5, 4, 3], result.Main.Select(die => die.Face));
    }

    [Theory]
    [InlineData(KeepWhich.Highest, 13, new[] { false, true, false, false })]
    [InlineData(KeepWhich.Lowest, 9, new[] { false, false, true, false })]
    public void Keep_drops_the_other_end(KeepWhich which, int total, bool[] dropped)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "4d6", Keep = new Keep(which, 3) }, 4, 1, 5, 4);

        Assert.Equal(total, result.Total);
        Assert.Equal(dropped, Dropped(result));
    }

    [Theory]
    [InlineData(KeepWhich.Highest)]
    [InlineData(KeepWhich.Lowest)]
    public void Equal_dice_are_kept_in_roll_order(KeepWhich which)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "3d6", Keep = new Keep(which, 1) }, 4, 4, 4);

        Assert.Equal([false, true, true], Dropped(result));
    }

    [Fact]
    public void Keeping_every_die_drops_none()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "3d6", Keep = new Keep(KeepWhich.Highest, 3) }, 1, 2, 3);

        Assert.Equal(6, result.Total);
        Assert.Equal([false, false, false], Dropped(result));
    }

    [Theory]
    [InlineData(RollMode.Advantage, null, new[] { true, false })]
    [InlineData(RollMode.Disadvantage, Natural.One, new[] { false, true })]
    public void Dice_tied_by_a_minimum_are_compared_by_face(
        RollMode mode, Natural? natural, bool[] dropped)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "1d20", Mode = mode, Minimum = 10 }, 1, 8);

        Assert.Equal(10, result.Total);
        Assert.Equal(natural, result.Natural);
        Assert.Equal(dropped, Dropped(result));
    }

    [Fact]
    public void A_raised_natural_1_is_still_flagged()
    {
        RollResult result = RollOne(new RollRequest { Dice = "1d20+5", Minimum = 10 }, 1);

        Assert.Equal(15, result.Total);
        Assert.Equal(Natural.One, result.Natural);
    }

    [Theory]
    [InlineData(20, Natural.Twenty)]
    [InlineData(7, null)]
    public void Naturals_use_the_face_after_a_reroll(int newFace, Natural? natural) =>
        Assert.Equal(
            natural,
            RollOne(new RollRequest { Dice = "1d20", Reroll = new Reroll(1) }, 1, newFace).Natural);

    [Fact]
    public void Naturals_are_flagged_when_one_of_several_d20s_is_kept() =>
        Assert.Equal(
            Natural.Twenty,
            RollOne(
                new RollRequest { Dice = "2d20", Keep = new Keep(KeepWhich.Highest, 1) }, 20, 1)
                .Natural);

    [Theory]
    [InlineData("1d20", 5, 20, null)]
    [InlineData("1d20", 20, 1, Natural.Twenty)]
    [InlineData("1d6", 1, 20, null)]
    public void Bonus_d20s_do_not_affect_naturals(
        string dice, int mainFace, int bonusFace, Natural? natural) =>
        Assert.Equal(
            natural,
            RollOne(new RollRequest { Dice = dice, Added = new AddedDice(["1d20"]) }, mainFace, bonusFace).Natural);

    [Fact]
    public void Main_dice_rules_do_not_affect_bonus_dice()
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "2d6",
                Keep = new Keep(KeepWhich.Highest, 1),
                Reroll = new Reroll(1),
                Minimum = 3,
                Added = new AddedDice(["2d4", "1d8"]),
                Subtract = ["1d4"],
            },
            5,
            6,
            1,
            1,
            2,
            1);

        Assert.Equal(6 + 1 + 1 + 2 - 1, result.Total);
        Assert.Equal([4, 4, 8], result.Added.Select(die => die.Sides));
        Assert.All(
            [.. result.Added, .. result.Subtracted],
            die => Assert.Equal(new DieResult(
                die.Sides, die.Final, die.Final, die.Final, false, false, false), die));
    }

    private static IEnumerable<bool> Dropped(RollResult result) =>
        result.Main.Select(die => die.Dropped);

    private static RollResult RollOne(RollRequest request, params int[] faces) =>
        Assert.Single(ScriptedDice.Roll(request, faces));
}
