using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>The acceptance scenarios of User Story 2.</summary>
public class RuleScreenTests
{
    [Fact]
    public Task Advantage_drops_the_lower_die_and_bonus_dice_are_added() =>
        HeadlessApp.Run(new ScriptedDice(8, 17, 3).Roller, window =>
        {
            window.Type("Modifier", "5");
            window.Choose(window.Find<RadioButton>("Advantage"));
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            window.Find<TextBlock>("1d20+5, advantage, add 1d4");

            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(["8 dropped", "17", "3"], window.LatestDice());
            window.Find<TextBlock>("Added");
            Assert.Equal(["25"], window.Totals());
        });

    [Fact]
    public Task Subtracted_dice_are_taken_from_the_total() =>
        HeadlessApp.Run(new ScriptedDice(10, 4).Roller, window =>
        {
            window.Type("Modifier", "3");
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            window.Choose(window.Find<RadioButton>("Subtract bonus dice 1"));

            window.Choose(window.Find<Button>("Roll"));

            window.Find<TextBlock>("Subtracted");
            Assert.Equal(["10", "4"], window.LatestDice());
            Assert.Equal(["9"], window.Totals());
        });

    [Fact]
    public Task Dice_below_the_minimum_are_shown_as_raised() =>
        HeadlessApp.Run(new ScriptedDice(1, 5).Roller, window =>
        {
            window.Type("Number of dice", "2");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Type("Modifier", "3");
            window.Choose(window.Find<ToggleButton>("Minimum value"));
            window.Type("Count lower dice as", "3");

            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(["1 raised to 3", "5"], window.LatestDice());
            Assert.Equal(["11"], window.Totals());
        });

    [Fact]
    public Task A_reroll_shows_both_values_and_uses_the_new_one() =>
        HeadlessApp.Run(new ScriptedDice(1, 14).Roller, window =>
        {
            window.Type("Modifier", "2");
            window.Choose(window.Find<ToggleButton>("Reroll low dice"));

            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(["1 rerolled to 14"], window.LatestDice());
            Assert.Equal(["16"], window.Totals());
        });

    [Fact]
    public Task A_reroll_limit_applies_to_the_lowest_dice() =>
        HeadlessApp.Run(new ScriptedDice(2, 1, 6, 2, 1, 5, 2, 4, 3, 3, 3).Roller, window =>
        {
            window.Type("Number of dice", "8");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Choose(window.Find<ToggleButton>("Reroll low dice"));
            window.Type("Reroll this value or lower", "2");
            Assert.Empty(window.FindAll<TextBox>("Most dice to reroll"));
            window.Choose(window.Find<CheckBox>("Limit rerolls"));
            window.Type("Most dice to reroll", "3");

            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(
                ["2 rerolled to 3", "1 rerolled to 3", "6", "2", "1 rerolled to 3", "5", "2", "4"],
                window.LatestDice());
        });

    [Fact]
    public Task Kept_dice_can_be_the_highest_or_lowest() =>
        HeadlessApp.Run(new ScriptedDice(5, 2, 6, 5, 2, 6).Roller, window =>
        {
            window.Type("Number of dice", "3");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Choose(window.Find<ToggleButton>("Keep some dice"));
            window.Type("Dice to keep", "2");
            window.Choose(window.Find<Button>("Roll"));
            Assert.Equal(["5", "2 dropped", "6"], window.LatestDice());

            window.Choose(window.Find<RadioButton>("Lowest"));
            window.Choose(window.Find<Button>("Roll"));

            Assert.False(window.Find<RadioButton>("Highest").IsChecked);
            Assert.Equal(["5", "2", "6 dropped"], window.LatestDice());

            // The earlier roll shows the same words, as a line of text.
            Assert.Contains(
                window.Visible<TextBlock>(),
                text => text.Inlines?.Text == "Main: d6 [5] d6 [2, dropped] d6 [6]");
        });

    [Fact]
    public Task Disadvantage_replaces_advantage() =>
        HeadlessApp.Run(new ScriptedDice(8, 17).Roller, window =>
        {
            window.Choose(window.Find<RadioButton>("Advantage"));
            window.Choose(window.Find<RadioButton>("Disadvantage"));

            Assert.False(window.Find<RadioButton>("Advantage").IsChecked);
            window.Choose(window.Find<Button>("Roll"));
            Assert.Equal(["8", "17 dropped"], window.LatestDice());
        });

    [Fact]
    public Task A_rule_that_cannot_apply_is_explained_and_not_rolled() =>
        HeadlessApp.Run(new ScriptedDice().Roller, window =>
        {
            window.Type("Number of dice", "2");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Choose(window.Find<RadioButton>("Advantage"));

            window.Choose(window.Find<Button>("Roll"));

            window.Find<TextBlock>(
                "Advantage and disadvantage need a single d20. Use 1d20; the second die is rolled automatically.");
            Assert.Empty(window.Totals());
        });

    [Fact]
    public Task A_minimum_can_include_added_dice() =>
        HeadlessApp.Run(new ScriptedDice(1, 5, 2).Roller, window =>
        {
            const string name = "Apply reroll and minimum to added dice";
            window.Type("Number of dice", "2");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Type("Modifier", "3");
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            window.Type("Bonus dice 1, sides", "8");
            Assert.Empty(window.FindAll<CheckBox>(name));

            window.Choose(window.Find<ToggleButton>("Minimum value"));
            window.Type("Count lower dice as", "3");
            window.Find<TextBlock>("2d6+3, add 1d8, minimum 3");
            window.Choose(window.Find<CheckBox>(name));
            window.Find<TextBlock>("2d6+3, add 1d8, minimum 3, include added dice");

            window.Choose(window.Find<Button>("Roll"));
            Assert.Equal(["1 raised to 3", "5", "2 raised to 3"], window.LatestDice());
            Assert.Equal(["14"], window.Totals());

            // A value that is too high for the smallest die is explained, and nothing is rolled.
            window.Type("Bonus dice 1, sides", "4");
            window.Type("Count lower dice as", "5");
            window.Choose(window.Find<Button>("Roll"));
            window.Find<TextBlock>("The minimum for a d4 must be from 1 to 4.");
            Assert.Equal(["14"], window.Totals());

            window.Choose(window.Find<RadioButton>("Subtract bonus dice 1"));
            Assert.Empty(window.FindAll<CheckBox>(name));
        });

    [Fact]
    public Task Resetting_restores_every_control() =>
        HeadlessApp.Run(new ScriptedDice().Roller, window =>
        {
            string before = Describe(window);
            window.Type("Number of dice", "3");
            window.Type("Modifier", "4");
            window.Choose(window.Find<RadioButton>("Other"));
            window.Choose(window.Find<RadioButton>("Advantage"));
            ToggleEveryRule(window);
            window.Choose(window.Find<CheckBox>("Limit rerolls"));
            Assert.NotEqual(before, Describe(window));

            window.Choose(window.Find<Button>("Reset choices"));
            Assert.Equal(before, Describe(window));

            // The rules' own fields go back to their first values too.
            ToggleEveryRule(window);
            window.Find<TextBlock>("1d20, add 1d4, keep highest 1, reroll 1, minimum 2, multiply by 10, 6 times");
        });

    [Fact]
    public Task Turning_a_rule_off_hides_its_controls_and_removes_it() =>
        HeadlessApp.Run(new ScriptedDice().Roller, window =>
        {
            int before = window.Visible<TextBox>().Count();
            ToggleEveryRule(window);
            Assert.Equal(before + 8, window.Visible<TextBox>().Count());

            ToggleEveryRule(window);

            Assert.Equal(before, window.Visible<TextBox>().Count());
            window.Find<TextBlock>("1d20");
        });

    [Fact]
    public Task Bonus_dice_rows_can_be_added_up_to_ten_and_removed_to_none() =>
        HeadlessApp.Run(new ScriptedDice().Roller, window =>
        {
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            for (int row = 2; row <= 9; row++)
            {
                window.Choose(window.Find<Button>("Add bonus dice"));
                HeadlessApp.AssertHasKeyboard(window.Find<Button>("Add bonus dice"));
                window.Type($"Bonus dice {row}, sides", $"{row}");
            }

            // The tenth row makes the button unavailable, so the keyboard moves to that row.
            window.Choose(window.Find<Button>("Add bonus dice"));
            HeadlessApp.AssertHasKeyboard(window.Find<TextBox>("Bonus dice 10, number of dice"));
            Assert.Empty(window.FindAll<TextBox>("Bonus dice 11, number of dice"));
            window.Type("Bonus dice 10, sides", "10");
            Assert.False(window.Find<Button>("Add bonus dice").IsEffectivelyEnabled);

            // Removing a row moves the keyboard to the row that takes its place.
            window.Choose(window.Find<Button>("Remove bonus dice 4"));
            HeadlessApp.AssertHasKeyboard(window.Find<Button>("Remove bonus dice 4"));
            Assert.Equal("5", window.Find<TextBox>("Bonus dice 4, sides").Text);
            Assert.True(window.Find<Button>("Add bonus dice").IsEffectivelyEnabled);

            // After the last row, it moves to the button that adds one.
            window.Choose(window.Find<Button>("Remove bonus dice 9"));
            HeadlessApp.AssertHasKeyboard(window.Find<Button>("Add bonus dice"));

            for (int row = 8; row >= 1; row--)
            {
                window.Choose(window.Find<Button>($"Remove bonus dice {row}"));
            }

            HeadlessApp.AssertHasKeyboard(window.Find<ToggleButton>("Bonus dice"));
            Assert.False(window.Find<ToggleButton>("Bonus dice").IsChecked);
            Assert.Empty(window.FindAll<Button>("Add bonus dice"));
        });

    /// <summary>Presses the button of every extra rule, which turns it off if it is on.</summary>
    private static void ToggleEveryRule(MainWindow window)
    {
        foreach (string rule in (string[])["Bonus dice", "Keep some dice", "Reroll low dice", "Minimum value", "Multiply", "Repeat", "Label"])
        {
            window.Choose(window.Find<ToggleButton>(rule));
        }
    }

    /// <summary>The state of every visible control that holds a choice.</summary>
    private static string Describe(MainWindow window) =>
        string.Join('\n', window.Visible<Control>().Select(control => control switch
        {
            TextBox box => $"{HeadlessApp.GetName(box)}: {box.Text}",
            ToggleButton button => $"{HeadlessApp.GetName(button)}: {button.IsChecked}",
            _ => null,
        }).OfType<string>());
}
