using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using RollModel.Cli;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>The acceptance scenarios of User Story 3 in specs/005-multiply-roll.</summary>
public class MultiplierScreenTests
{
    private const string Description = "6d6, multiply by 10";

    [Fact]
    public Task The_multiplier_is_shown_with_the_roll_and_its_result() =>
        HeadlessApp.Run(new ScriptedDice(1, 2, 3, 4, 5, 6, 1).Roller, window =>
        {
            ChooseMultipliedRoll(window);
            window.Find<TextBlock>(Description);

            window.Choose(window.Find<Button>("Roll"));

            Assert.Equal(["210"], window.Totals());
            Assert.Equal(2, window.FindAll<TextBlock>(Description).Count);
            window.Find<TextBlock>("Multiplier");
            window.Find<TextBlock>("x10");

            // A plain roll does not mention a multiplier, and the earlier result still does, as a line of text.
            window.Choose(window.Find<Button>("Reset choices"));
            window.Choose(window.Find<Button>("Roll"));
            Assert.Equal(["1", "210"], window.Totals());
            Assert.Empty(window.FindAll<TextBlock>("Multiplier"));
            Assert.Single(window.Visible<TextBlock>(), text => text.Inlines?.Text == "Multiplier: x10");
        });

    [Fact]
    public Task A_modifier_is_rejected_unless_it_is_zero() =>
        HeadlessApp.Run(new ScriptedDice(1, 2, 3, 4, 5, 6).Roller, window =>
        {
            ChooseMultipliedRoll(window);
            window.Type("Modifier", "5");

            window.Choose(window.Find<Button>("Roll"));

            window.Find<TextBlock>(
                "A roll with a modifier cannot be multiplied, because rules differ on whether the modifier is "
                    + "multiplied too. Leave out the modifier.");
            Assert.Empty(window.Totals());
            window.Find<TextBlock>("6d6+5, multiply by 10");

            window.Type("Modifier", "0");
            window.Choose(window.Find<Button>("Roll"));
            Assert.Equal(["210"], window.Totals());
        });

    [Theory]
    [InlineData("Copy as text")]
    [InlineData("Copy as JSON")]
    public Task The_copy_is_exactly_what_the_CLI_prints(string button) =>
        HeadlessApp.Run(new ScriptedDice(1, 2, 3, 4, 5, 6).Roller, window =>
        {
            ChooseMultipliedRoll(window);
            window.Choose(window.Find<Button>("Roll"));

            window.Choose(window.Find<Button>(button));

            StringWriter printed = new();
            string[] args = ["6d6", "--multiply", "10"];
            CliApp.Run(
                button == "Copy as JSON" ? [.. args, "--json"] : args,
                new ScriptedDice(1, 2, 3, 4, 5, 6).Roller,
                printed,
                TextWriter.Null);
            Assert.NotEmpty(printed.ToString());
            Assert.Equal(printed.ToString(), window.CopiedText());
        });

    [Fact]
    public Task Roll_again_keeps_the_multiplier_after_the_rule_is_turned_off() =>
        HeadlessApp.Run(new ScriptedDice(1, 2, 3, 4, 5, 6, 1, 1, 1, 1, 1, 1, 2, 2, 2, 2, 2, 2).Roller, window =>
        {
            ChooseMultipliedRoll(window);
            window.Choose(window.Find<Button>("Roll"));
            window.Choose(window.Find<ToggleButton>("Multiply"));

            window.Choose(window.Find<Button>("Roll again"));
            Assert.Equal(["60", "210"], window.Totals());

            window.Choose(window.Find<Button>("Roll"));
            Assert.Equal(["12", "60", "210"], window.Totals());
        });

    private static void ChooseMultipliedRoll(MainWindow window)
    {
        window.Type("Number of dice", "6");
        window.Choose(window.Find<RadioButton>("d6"));
        window.Choose(window.Find<ToggleButton>("Multiply"));
        Assert.Equal("10", window.Find<TextBox>("Multiply by").Text);
    }
}
