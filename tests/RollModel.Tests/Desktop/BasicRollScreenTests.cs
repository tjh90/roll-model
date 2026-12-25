using Avalonia.Controls;
using Avalonia.Input;
using RollModel.Core;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>The acceptance scenarios of User Story 1. WindowTests covers dark mode.</summary>
public class BasicRollScreenTests
{
    [Fact]
    public Task One_d20_is_rolled_if_nothing_is_changed() =>
        HeadlessApp.Run(new ScriptedDice(12).Roller, window =>
        {
            window.Find<TextBlock>("No rolls yet.");

            window.Press(PhysicalKey.Enter);

            window.Find<TextBlock>("Roll 1 · Latest");
            Assert.Equal(["12"], window.Totals());
            Assert.Equal(["12"], LatestDice(window));
            Assert.Empty(window.FindAll<TextBlock>("No rolls yet."));
        });

    [Fact]
    public Task The_chosen_dice_and_modifier_are_shown_with_the_total() =>
        HeadlessApp.Run(new ScriptedDice(2, 6).Roller, window =>
        {
            window.Type("Number of dice", "2");
            window.Choose(window.Find<RadioButton>("d6"));
            window.Type("Modifier", "3");
            window.Find<TextBlock>("2d6+3");

            window.Press(PhysicalKey.Enter);

            Assert.Equal(["11"], window.Totals());
            Assert.Equal(["2", "6"], LatestDice(window));
            window.Find<TextBlock>("+3");
        });

    [Fact]
    public Task Every_standard_die_can_be_chosen_directly() =>
        HeadlessApp.Run(new ScriptedDice().Roller, window =>
        {
            foreach (string die in (string[])["d4", "d6", "d8", "d10", "d12", "d20", "d100"])
            {
                window.Choose(window.Find<RadioButton>(die));
                window.Find<TextBlock>($"1{die}");
                Assert.Empty(window.FindAll<TextBox>("Sides"));
            }
        });

    [Fact]
    public Task Any_other_number_of_sides_can_be_typed() =>
        HeadlessApp.Run(new ScriptedDice(3).Roller, window =>
        {
            window.Choose(window.Find<RadioButton>("Other"));
            window.Type("Sides", "3");

            window.Press(PhysicalKey.Enter);

            Assert.Equal(["3"], window.Totals());
            Assert.True(window.Find<RadioButton>("Other").IsChecked);
        });

    [Theory]
    [InlineData(20, "Natural 20")]
    [InlineData(1, "Natural 1")]
    public Task Natural_20s_and_1s_are_marked_in_words(int face, string words) =>
        HeadlessApp.Run(new ScriptedDice(face, 10).Roller, window =>
        {
            window.Press(PhysicalKey.Enter);
            window.Find<TextBlock>(words);

            // An earlier roll keeps its mark, and the new one has none.
            window.Press(PhysicalKey.Enter);
            window.Find<TextBlock>(words);
        });

    [Fact]
    public Task Rolling_again_lists_the_new_result_first() =>
        HeadlessApp.Run(new ScriptedDice(4, 17).Roller, window =>
        {
            window.Press(PhysicalKey.Enter);
            window.Press(PhysicalKey.Enter);

            Assert.Equal(["17", "4"], window.Totals());
            window.Find<TextBlock>("Roll 2 · Latest");
            window.Find<TextBlock>("Earlier rolls");
            window.Find<TextBlock>("Roll 1");
        });

    [Fact]
    public Task Zero_dice_are_explained_and_not_rolled() =>
        HeadlessApp.Run(new ScriptedDice(4).Roller, window =>
        {
            window.Press(PhysicalKey.Enter);
            window.Type("Number of dice", "0");

            window.Press(PhysicalKey.Enter);

            window.Find<TextBlock>("The number of dice in '0d20' must be from 1 to 100.");
            Assert.Equal("0", window.Find<TextBox>("Number of dice").Text);
            Assert.Equal(["4"], window.Totals());
        });

    [Fact]
    public Task Clearing_the_results_keeps_the_chosen_roll() =>
        HeadlessApp.Run(new ScriptedDice(4, 17).Roller, window =>
        {
            window.Type("Modifier", "5");
            window.Press(PhysicalKey.Enter);
            window.Press(PhysicalKey.Enter);

            window.Choose(window.Find<Button>("Clear results"));

            window.Find<TextBlock>("No rolls yet.");
            Assert.Empty(window.Totals());
            Assert.Empty(window.FindAll<Button>("Clear results"));
            window.Find<TextBlock>("1d20+5");
        });

    [Fact]
    public async Task Reopening_the_app_starts_with_no_results()
    {
        await HeadlessApp.Run(new ScriptedDice(4).Roller, window => window.Press(PhysicalKey.Enter));

        await HeadlessApp.Run(
            new ScriptedDice().Roller, window => window.Find<TextBlock>("No rolls yet."));
    }

    [Fact]
    public Task An_earlier_roll_can_be_made_again() =>
        HeadlessApp.Run(new ScriptedDice(4, 17, 9, 2).Roller, window =>
        {
            window.Type("Modifier", "5");
            window.Press(PhysicalKey.Enter);
            window.Type("Modifier", "0");
            window.Press(PhysicalKey.Enter);

            window.Choose(window.FindAll<Button>("Roll again")[1]);

            Assert.Equal(["14", "17", "9"], window.Totals());
            Assert.Equal("0", window.Find<TextBox>("Modifier").Text);

            // The latest result's button keeps the keyboard, so that it can be pressed repeatedly.
            window.Choose(window.FindAll<Button>("Roll again")[0]);
            Assert.True(window.FindAll<Button>("Roll again")[0].IsFocused);
            Assert.Equal(["7", "14", "17", "9"], window.Totals());
        });

    /// <summary>The faces on the latest result's dice.</summary>
    private static IEnumerable<string?> LatestDice(MainWindow window) =>
        window.Visible<Border>().Where(border => border.Classes.Contains("die"))
            .Select(border => Assert.IsType<TextBlock>(border.Child).Text);
}
