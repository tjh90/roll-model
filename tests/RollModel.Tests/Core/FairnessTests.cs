using RollModel.Core;
using Xunit;

namespace RollModel.Tests.Core;

/// <summary>
/// Chi-squared tests on the real random source. The limits are the values that a fair die exceeds
/// with the stated probability, for one less degree of freedom than the die has sides.
/// </summary>
public class FairnessTests
{
    private const int Rolls = 100_000;
    private const int DicePerRoll = 100;

    // A fair die exceeds these once in 10 million runs, so failures in CI mean something is wrong.
    [Theory]
    [InlineData(4, 35.41)]
    [InlineData(6, 40.86)]
    [InlineData(8, 45.70)]
    [InlineData(10, 50.17)]
    [InlineData(12, 54.39)]
    [InlineData(20, 69.78)]
    [InlineData(100, 190.23)]
    public void Dice_are_not_obviously_unfair(int sides, double limit) =>
        Assert.InRange(MeasureChiSquared(sides), 0, limit);

    // A fair die exceeds these once in 1,000 runs, so this runs only on request.
    [Theory(Explicit = true)]
    [InlineData(4, 16.27)]
    [InlineData(6, 20.52)]
    [InlineData(8, 24.32)]
    [InlineData(10, 27.88)]
    [InlineData(12, 31.26)]
    [InlineData(20, 43.82)]
    [InlineData(100, 148.23)]
    public void Dice_are_fair_at_the_99_9_percent_level(int sides, double limit) =>
        Assert.InRange(MeasureChiSquared(sides), 0, limit);

    private static double MeasureChiSquared(int sides)
    {
        DiceRoller roller = new();
        RollRequest request = new() { Dice = $"{DicePerRoll}d{sides}" };
        int[] counts = new int[sides];
        for (int roll = 0; roll < Rolls / DicePerRoll; roll++)
        {
            foreach (DieResult die in roller.Roll(request)[0].Main)
            {
                counts[die.Face - 1]++;
            }
        }

        double expected = (double)Rolls / sides;
        return counts.Sum(count => (count - expected) * (count - expected) / expected);
    }
}
