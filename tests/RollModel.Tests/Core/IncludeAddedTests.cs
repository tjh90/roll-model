using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

/// <summary>Reroll and minimum rules that also apply to added dice.</summary>
public class IncludeAddedTests
{
    private static readonly RollRequest _iceStorm = new()
    {
        Dice = "2d10",
        Added = new AddedDice(["4d6"], IncludeAdded: true),
        Reroll = new Reroll(2),
    };

    [Fact]
    public void Great_Weapon_Fighting_raises_every_damage_die()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "2d6+3", Added = new AddedDice(["1d8"], IncludeAdded: true), Minimum = 3 }, 1, 5, 2);

        Assert.Equal(14, result.Total);
        Assert.Equal([true, false], result.Main.Select(die => die.Raised));
        Assert.Equal(
            new DieResult(8, 2, 2, 3, Rerolled: false, Raised: true, Dropped: false),
            Assert.Single(result.Added));
    }

    [Fact]
    public void Added_dice_are_not_raised_unless_included()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "2d6+3", Added = new AddedDice(["1d8"]), Minimum = 3 }, 1, 5, 2);

        Assert.Equal(13, result.Total);
        AssertPlain(Assert.Single(result.Added));
    }

    [Fact]
    public void Halfling_Luck_does_not_reroll_the_die_from_Bless()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "1d20+2", Added = new AddedDice(["1d4"]), Reroll = new Reroll(1) }, 1, 12, 1);

        Assert.Equal(15, result.Total);
        AssertPlain(Assert.Single(result.Added));
    }

    [Fact]
    public void Reliable_Talent_does_not_raise_the_die_from_Guidance()
    {
        RollResult result = RollOne(
            new RollRequest { Dice = "1d20+7", Added = new AddedDice(["1d4"]), Minimum = 10 }, 4, 2);

        Assert.Equal(19, result.Total);
        AssertPlain(Assert.Single(result.Added));
    }

    [Fact]
    public void Subtracted_dice_are_never_included()
    {
        // The subtracted dice are rolled last, after the rerolls of the main and added dice.
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "1d6",
                Added = new AddedDice(["1d8"], IncludeAdded: true),
                Subtract = ["2d4"],
                Reroll = new Reroll(1),
                Minimum = 3,
            },
            1,
            1,
            5,
            6,
            1,
            2);

        // The d8 has more to gain, so it takes the first new face.
        Assert.Equal(6, Assert.Single(result.Main).Final);
        Assert.Equal(5, Assert.Single(result.Added).Final);
        Assert.Equal(6 + 5 - 1 - 2, result.Total);
        Assert.All(result.Subtracted, AssertPlain);
    }

    [Fact]
    public void An_added_die_can_be_rerolled_and_raised()
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "1d6",
                Added = new AddedDice(["1d8"], IncludeAdded: true),
                Reroll = new Reroll(1),
                Minimum = 3,
            },
            5,
            1,
            2);

        Assert.Equal(8, result.Total);
        Assert.Equal(
            new DieResult(8, 1, 2, 3, Rerolled: true, Raised: true, Dropped: false),
            Assert.Single(result.Added));
    }

    [Fact]
    public void Keep_rules_never_drop_added_dice()
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "2d6",
                Added = new AddedDice(["2d4"], IncludeAdded: true),
                Keep = new Keep(KeepWhich.Highest, 1),
                Minimum = 2,
            },
            5,
            6,
            1,
            4);

        Assert.Equal(6 + 2 + 4, result.Total);
        Assert.Equal([true, false], result.Main.Select(die => die.Dropped));
        Assert.All(result.Added, die => Assert.False(die.Dropped));
    }

    [Theory]
    [InlineData(20, 1, 20, Natural.Twenty)]
    [InlineData(5, 1, 20, null)]
    [InlineData(5, 1, 1, null)]
    public void Changing_an_added_d20_does_not_affect_naturals(
        int mainFace, int addedFace, int newFace, Natural? natural)
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "1d20",
                Added = new AddedDice(["1d20"], IncludeAdded: true),
                Reroll = new Reroll(1),
                Minimum = 2,
            },
            mainFace,
            addedFace,
            newFace);

        Assert.Equal(natural, result.Natural);
    }

    [Fact]
    public void A_limited_reroll_takes_the_die_with_the_most_to_gain()
    {
        RollResult result = RollOne(
            _iceStorm with { Reroll = new Reroll(2, Limit: 1) }, 2, 9, 1, 2, 2, 5, 8);

        Assert.Equal([8, 9, 1, 2, 2, 5], Faces(result));
        Assert.Equal([true, false], result.Main.Select(die => die.Rerolled));
        Assert.All(result.Added, die => Assert.False(die.Rerolled));
    }

    [Fact]
    public void A_larger_limit_takes_the_next_best_dice_in_turn()
    {
        RollResult result = RollOne(
            _iceStorm with { Reroll = new Reroll(2, Limit: 3) }, 2, 9, 1, 2, 2, 5, 10, 6, 4);

        // The d10 takes the first new face, then the 1, then the first 2.
        Assert.Equal([10, 9, 6, 4, 2, 5], Faces(result));
    }

    [Theory]
    [InlineData(null)]
    [InlineData(100)]
    public void Every_low_die_is_rerolled_once_if_the_limit_allows(int? limit)
    {
        RollResult result = RollOne(
            _iceStorm with { Reroll = new Reroll(2, limit) }, 2, 9, 1, 2, 2, 5, 1, 6, 4, 3);

        // The d10's new 1 stands.
        Assert.Equal([1, 9, 6, 4, 3, 5], Faces(result));
    }

    [Theory]
    [InlineData("2d10", "4d6", new[] { 3, 9, 1, 4, 5, 6, 7 }, new[] { 7, 9, 1, 4, 5, 6 })]
    [InlineData("4d6", "2d10", new[] { 1, 4, 5, 6, 3, 9, 2 }, new[] { 2, 4, 5, 6, 3, 9 })]
    public void Main_dice_come_first_when_gains_are_equal(
        string main, string added, int[] rolled, int[] expected)
    {
        RollResult result = RollOne(
            new RollRequest { Dice = main, Added = new AddedDice([added], IncludeAdded: true), Reroll = new Reroll(3, Limit: 1) },
            rolled);

        Assert.Equal(expected, Faces(result));
    }

    [Fact]
    public void Added_groups_with_equal_gains_go_in_the_order_given()
    {
        // The d6 showing 1 and the d10 showing 3 both gain 2.5 on average.
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "1d8",
                Added = new AddedDice(["1d6", "1d10"], IncludeAdded: true),
                Reroll = new Reroll(3, Limit: 1),
            },
            8,
            1,
            3,
            6);

        Assert.Equal([8, 6, 3], Faces(result));
    }

    [Theory]
    [InlineData(1, new[] { 5, 9 })]
    [InlineData(2, new[] { 2, 9 })]
    public void A_die_above_its_average_is_rerolled_last(int limit, int[] expected)
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "1d6",
                Added = new AddedDice(["1d10"], IncludeAdded: true),
                Reroll = new Reroll(5, limit),
            },
            [5, 5, 9, .. limit == 2 ? [2] : Array.Empty<int>()]);

        Assert.Equal(expected, Faces(result));
    }

    [Fact]
    public void A_minimum_does_not_change_which_dice_are_rerolled()
    {
        // Both d6s would count as 3, but the lower one is still rerolled.
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "1d6",
                Added = new AddedDice(["1d6"], IncludeAdded: true),
                Reroll = new Reroll(2, Limit: 1),
                Minimum = 3,
            },
            2,
            1,
            6);

        Assert.Equal([2, 6], Faces(result));
        Assert.Equal(9, result.Total);
    }

    [Fact]
    public void A_die_that_is_later_dropped_uses_up_the_limit()
    {
        RollResult result = RollOne(
            new RollRequest
            {
                Dice = "2d10",
                Added = new AddedDice(["1d6"], IncludeAdded: true),
                Keep = new Keep(KeepWhich.Highest, 1),
                Reroll = new Reroll(1, Limit: 1),
            },
            1,
            9,
            1,
            2);

        Assert.Equal([2, 9, 1], Faces(result));
        Assert.True(result.Main[0].Dropped);
        Assert.Equal(10, result.Total);
    }

    [Fact]
    public void Each_repetition_has_its_own_limit()
    {
        RollRequest request = new()
        {
            Dice = "1d10",
            Added = new AddedDice(["1d6"], IncludeAdded: true),
            Reroll = new Reroll(1, Limit: 1),
            Times = 2,
        };

        Assert.Equal([[7, 1], [5, 4]], ScriptedDice.Roll(request, 1, 1, 7, 5, 1, 4).Select(Faces));
    }

    [Fact]
    public void Including_added_dice_needs_a_reroll_or_a_minimum() =>
        AssertRejected(
            "Added dice can be included only in a reroll or a minimum, and this roll has neither.",
            new RollRequest { Dice = "2d6", Added = new AddedDice(["1d8"], IncludeAdded: true) });

    [Fact]
    public void Including_added_dice_needs_some_added_dice()
    {
        const string message = "This roll has no added dice to include in the reroll or minimum.";
        RollRequest request = new() { Dice = "2d6", Minimum = 3, Added = new AddedDice([], IncludeAdded: true) };

        AssertRejected(message, request);
        AssertRejected(message, request with { Subtract = ["1d4"] });
    }

    [Theory]
    [InlineData(RollMode.Advantage)]
    [InlineData(RollMode.Disadvantage)]
    public void Added_dice_cannot_be_included_with_advantage_or_disadvantage(RollMode mode) =>
        AssertRejected(
            "Advantage and disadvantage cannot be used when the reroll or minimum includes added dice. "
                + "Roll the added dice separately.",
            new RollRequest
            {
                Dice = "1d20",
                Mode = mode,
                Added = new AddedDice(["1d4"], IncludeAdded: true),
                Reroll = new Reroll(1),
            });

    [Theory]
    [InlineData("2d4", new[] { "1d8" })]
    [InlineData("2d10", new[] { "1d8", "1d4" })]
    public void Values_must_suit_the_smallest_die(string dice, string[] add)
    {
        // The rules do not apply to the subtracted d2, so it does not limit them.
        RollRequest valid = new() { Dice = dice, Added = new AddedDice(add, IncludeAdded: true), Subtract = ["1d2"] };

        Assert.NotEmpty(new DiceRoller(sides => sides).Roll(valid with { Reroll = new Reroll(3), Minimum = 4 }));
        foreach (int value in new[] { 0, 4 })
        {
            AssertRejected(
                "The reroll value for a d4 must be from 1 to 3.", valid with { Reroll = new Reroll(value) });
        }

        foreach (int minimum in new[] { 0, 5 })
        {
            AssertRejected("The minimum for a d4 must be from 1 to 4.", valid with { Minimum = minimum });
        }
    }

    private static IEnumerable<int> Faces(RollResult result) =>
        result.Main.Concat(result.Added).Select(die => die.Face);

    private static void AssertPlain(DieResult die) =>
        Assert.Equal(new DieResult(die.Sides, die.Original, die.Original, die.Original, false, false, false), die);

    private static RollResult RollOne(RollRequest request, params int[] faces) =>
        Assert.Single(ScriptedDice.Roll(request, faces));

    // No faces are scripted, so rolling any dice would fail the test.
    private static void AssertRejected(string message, RollRequest request) =>
        Assert.Equal(
            message,
            Assert.Throws<InvalidRollException>(() => ScriptedDice.Roll(request)).Message);
}
