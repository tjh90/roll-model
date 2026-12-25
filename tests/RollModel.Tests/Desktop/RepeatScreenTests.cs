using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using RollModel.Core;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>The acceptance scenarios of User Story 4.</summary>
public class RepeatScreenTests
{
    [Fact]
    public Task Repetitions_are_numbered_and_have_their_own_totals_and_dice() =>
        HeadlessApp.Run(new DiceRoller(Cycle(1, 2, 3, 4)), window =>
        {
            window.Type("Number of dice", "4");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Choose(window.Find<ToggleButton>("Keep some dice"));
            window.Type("Dice to keep", "3");
            window.Choose(window.Find<ToggleButton>("Repeat"));
            window.Type("Times to roll", "6");
            window.Choose(window.Find<Button>("Roll"));

            // First as the latest result, then as an earlier one.
            AssertSixRepetitions(window);
            Assert.Equal(24, window.LatestDice().Count());

            window.Choose(window.Find<ToggleButton>("Repeat"));
            window.Choose(window.Find<Button>("Roll"));
            AssertSixRepetitions(window, "9");
        });

    [Theory]
    [InlineData("Goblin attack")]
    [InlineData("<b>Goblin</b> _attack_ {Binding}")]
    public Task Labels_are_shown_exactly_as_typed(string label) =>
        HeadlessApp.Run(new DiceRoller(Cycle(4)), window =>
        {
            window.Choose(window.Find<ToggleButton>("Label"));
            window.Type("Label", label);
            window.Choose(window.Find<Button>("Roll"));
            window.Find<TextBlock>(label);

            // It stays with its roll when that becomes an earlier one.
            window.Choose(window.Find<ToggleButton>("Label"));
            window.Choose(window.Find<Button>("Roll"));
            window.Find<TextBlock>(label);
        });

    [Fact]
    public Task The_largest_roll_creates_dice_only_when_asked() =>
        HeadlessApp.Run(new DiceRoller(Cycle(1)), window =>
        {
            window.Type("Number of dice", "100");
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            for (int row = 1; row <= 10; row++)
            {
                window.Type($"Bonus dice {row}, number of dice", "100");
                if (row < 10)
                {
                    window.Choose(window.Find<Button>("Add bonus dice"));
                }
            }

            window.Choose(window.Find<ToggleButton>("Repeat"));
            window.Type("Times to roll", "100");
            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(Enumerable.Repeat("1100", 100), window.Totals());
            Assert.Empty(window.LatestDice());

            ToggleButton second = window.FindAll<ToggleButton>("Show dice")[1];
            window.Choose(second);
            Assert.Equal(1100, window.LatestDice().Count());
            window.Choose(second);
            Assert.Empty(window.LatestDice());

            // The same applies once it is an earlier result.
            window.Choose(window.Find<ToggleButton>("Repeat"));
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            window.Type("Number of dice", "1");
            window.Choose(window.Find<Button>("Roll"));
            Assert.DoesNotContain(window.Visible<TextBlock>(), IsLineOfDice);
            window.Choose(window.FindAll<ToggleButton>("Show dice")[0]);
            Assert.Equal(2, window.Visible<TextBlock>().Count(IsLineOfDice));
        });

    [Theory]
    [InlineData("10", 1000)]
    [InlineData("11", 0)]
    public Task Dice_are_hidden_only_above_1000(string times, int shown) =>
        HeadlessApp.Run(new DiceRoller(Cycle(1)), window =>
        {
            window.Type("Number of dice", "100");
            window.Choose(window.Find<ToggleButton>("Repeat"));
            window.Type("Times to roll", times);
            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(shown, window.LatestDice().Count());
        });

    private static void AssertSixRepetitions(MainWindow window, params string[] otherTotals)
    {
        for (int number = 1; number <= 6; number++)
        {
            window.Find<TextBlock>($"{number} of 6");
        }

        Assert.Equal([.. otherTotals, .. Enumerable.Repeat("9", 6)], window.Totals());
    }

    private static bool IsLineOfDice(TextBlock text) =>
        text.Inlines?.Text is { } line && line.Contains("d20 [", StringComparison.Ordinal)
            || text.Inlines?.Text is { } bonus && bonus.Contains("d4 [", StringComparison.Ordinal);

    private static Func<int, int> Cycle(params int[] faces)
    {
        int next = 0;
        return _ => faces[next++ % faces.Length];
    }
}
