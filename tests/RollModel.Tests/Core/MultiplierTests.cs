using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

public class MultiplierTests
{
    private const string OutOfRange = "The multiplier must be from 2 to 1000.";

    private const string HasModifier =
        "A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is "
            + "multiplied too. Leave out the modifier.";

    [Fact]
    public void A_distance_is_multiplied()
    {
        RollResult result = RollOne(new RollRequest { Dice = "6d6", Multiplier = 10 }, 1, 2, 3, 4, 5, 6);

        Assert.Equal(210, result.Total);
        Assert.Equal(10, result.Multiplier);
        Assert.Equal(0, result.Modifier);
    }

    [Fact]
    public void Every_other_rule_applies_first_and_is_not_changed()
    {
        RollRequest request = new()
        {
            Dice = "3d6",
            Reroll = new Reroll(1),
            Minimum = 3,
            Keep = new Keep(KeepWhich.Highest, 2),
            Added = new AddedDice(["1d4"]),
            Subtract = ["1d6"],
        };
        int[] faces = [1, 2, 5, 6, 2, 3];

        RollResult plain = RollOne(request, faces);
        RollResult multiplied = RollOne(request with { Multiplier = 10 }, faces);

        Assert.Equal(10, plain.Total);
        Assert.Equal(1, plain.Multiplier);
        Assert.Equal(100, multiplied.Total);
        Assert.Equal(
            [
                new DieResult(6, 1, 6, 6, Rerolled: true, Raised: false, Dropped: false),
                new DieResult(6, 2, 2, 3, Rerolled: false, Raised: true, Dropped: true),
                new DieResult(6, 5, 5, 5, Rerolled: false, Raised: false, Dropped: false),
            ],
            multiplied.Main);
        Assert.Equal(plain.Main, multiplied.Main);
        Assert.Equal(plain.Added, multiplied.Added);
        Assert.Equal(plain.Subtracted, multiplied.Subtracted);
    }

    [Fact]
    public void Added_dice_can_follow_the_same_rules_and_are_multiplied()
    {
        RollRequest request = new()
        {
            Dice = "2d6",
            Added = new AddedDice(["1d8"], IncludeAdded: true),
            Minimum = 3,
            Multiplier = 10,
        };

        Assert.Equal(110, RollOne(request, 1, 5, 2).Total);
    }

    [Fact]
    public void Each_repetition_is_multiplied_separately()
    {
        IReadOnlyList<RollResult> results = ScriptedDice.Roll(
            new RollRequest { Dice = "2d6", Multiplier = 10, Times = 3 }, 1, 2, 3, 4, 5, 6);

        Assert.Equal([30, 70, 110], results.Select(result => result.Total));
        Assert.All(results, result => Assert.Equal(10, result.Multiplier));
    }

    [Fact]
    public void A_negative_subtotal_is_multiplied_without_adjustment() =>
        Assert.Equal(
            -40, RollOne(new RollRequest { Dice = "1d4", Subtract = ["1d6"], Multiplier = 10 }, 1, 5).Total);

    [Theory]
    [InlineData(20, Natural.Twenty)]
    [InlineData(1, Natural.One)]
    [InlineData(10, null)]
    public void Natural_flags_depend_only_on_the_die(int face, Natural? natural)
    {
        RollResult result = RollOne(new RollRequest { Dice = "1d20", Multiplier = 2 }, face);

        Assert.Equal(face * 2, result.Total);
        Assert.Equal(natural, result.Natural);
    }

    [Theory]
    [InlineData(RollMode.Advantage, 170)]
    [InlineData(RollMode.Disadvantage, 80)]
    public void Only_the_kept_die_is_multiplied(RollMode mode, int total) =>
        Assert.Equal(
            total, RollOne(new RollRequest { Dice = "1d20", Mode = mode, Multiplier = 10 }, 8, 17).Total);

    [Fact]
    public void The_largest_total_is_exact()
    {
        RollRequest largest = new()
        {
            Dice = "100d100",
            Added = new AddedDice([.. Enumerable.Repeat("100d100", 10)]),
            Multiplier = 1000,
        };

        Assert.Equal(110_000_000, Assert.Single(new DiceRoller(sides => sides).Roll(largest)).Total);
    }

    [Theory]
    [InlineData(2)]
    [InlineData(1000)]
    public void Multipliers_within_the_limits_are_used(int multiplier) =>
        Assert.Equal(
            multiplier * 3, RollOne(new RollRequest { Dice = "1d6", Multiplier = multiplier }, 3).Total);

    [Theory]
    [InlineData(-2)]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(1001)]
    public void Multipliers_out_of_range_are_rejected(int multiplier) =>
        AssertRejected(OutOfRange, new RollRequest { Dice = "1d6", Multiplier = multiplier });

    [Theory]
    [InlineData("1d10+500")]
    [InlineData("2d6-1")]
    [InlineData("6d6+0")]
    [InlineData("6d6-0")]
    public void A_roll_with_any_written_modifier_is_rejected(string dice)
    {
        AssertRejected(HasModifier, new RollRequest { Dice = dice, Multiplier = 10 });

        // The same dice are valid without a multiplier.
        Assert.Single(new DiceRoller(sides => sides).Roll(new RollRequest { Dice = dice }));
    }

    private static RollResult RollOne(RollRequest request, params int[] faces) =>
        Assert.Single(ScriptedDice.Roll(request, faces));

    // No faces are scripted, so rolling any dice would fail the test.
    private static void AssertRejected(string message, RollRequest request) =>
        Assert.Equal(
            message,
            Assert.Throws<InvalidRollException>(() => ScriptedDice.Roll(request)).Message);
}
