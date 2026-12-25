using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using RollModel.Cli;
using RollModel.Core;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>The acceptance scenarios of User Story 5.</summary>
public class CopyTests
{
    private const string Failure = "The result could not be copied.";

    [Theory]
    [InlineData("Copy as text")]
    [InlineData("Copy as JSON")]
    public Task The_copy_is_exactly_what_the_CLI_prints(string button) =>
        HeadlessApp.Run(new ScriptedDice(8, 20, 3, 12, 9, 1).Roller, window =>
        {
            window.Type("Modifier", "5");
            window.Choose(window.Find<RadioButton>("Advantage"));
            window.Choose(window.Find<ToggleButton>("Bonus dice"));
            window.Choose(window.Find<ToggleButton>("Repeat"));
            window.Type("Times to roll", "2");
            window.Choose(window.Find<ToggleButton>("Label"));
            window.Type("Label", "Goblin attack");
            window.Choose(window.Find<Button>("Roll"));

            window.Choose(window.Find<Button>(button));

            window.Find<TextBlock>("Copied");
            StringWriter printed = new();
            string[] args = ["1d20+5", "--advantage", "--add", "1d4", "--times", "2", "--label", "Goblin attack"];
            CliApp.Run(
                button == "Copy as JSON" ? [.. args, "--json"] : args,
                new ScriptedDice(8, 20, 3, 12, 9, 1).Roller,
                printed,
                TextWriter.Null);
            Assert.NotEmpty(printed.ToString());
            Assert.Equal(printed.ToString(), window.CopiedText());
        });

    [Fact]
    public Task Any_listed_result_can_be_copied_and_the_message_is_beside_it() =>
        HeadlessApp.Run(new ScriptedDice(5, 12, 7).Roller, window =>
        {
            window.Choose(window.Find<Button>("Roll"));
            window.Choose(window.Find<Button>("Roll"));
            IReadOnlyList<Button> buttons = window.FindAll<Button>("Copy as text");

            window.Choose(buttons[1]);
            Assert.StartsWith("Total: 5\n", window.CopiedText());
            Assert.Same(buttons[1].Parent, window.Find<TextBlock>("Copied").Parent);
            Assert.True(buttons[1].IsFocused);

            // Copying another result moves the message, and rolling removes it.
            window.Choose(buttons[0]);
            Assert.StartsWith("Total: 12\n", window.CopiedText());
            Assert.Same(buttons[0].Parent, window.Find<TextBlock>("Copied").Parent);
            window.Choose(window.Find<Button>("Roll"));
            Assert.Empty(window.FindAll<TextBlock>("Copied"));
        });

    [Fact]
    public Task A_failure_is_reported_beside_the_button() =>
        HeadlessApp.Run(
            new ScriptedDice(5).Roller,
            window =>
            {
                window.Choose(window.Find<Button>("Roll"));
                Button button = window.Find<Button>("Copy as JSON");
                window.Choose(button);
                Assert.Same(button.Parent, window.Find<TextBlock>(Failure).Parent);
                Assert.Equal(["5"], window.Totals());
            },
            copyText: _ => Task.FromException(new InvalidOperationException()));

    /// <summary>The published app's smoke test on Linux relies on this order.</summary>
    [Fact]
    public Task The_copy_button_is_three_tabs_after_Roll() =>
        HeadlessApp.Run(new ScriptedDice(5).Roller, window =>
        {
            window.Press(PhysicalKey.Enter);
            window.UpdateLayout();
            window.Press(PhysicalKey.Tab);
            window.Press(PhysicalKey.Tab);
            window.Press(PhysicalKey.Tab);

            Assert.True(window.Find<Button>("Copy as text").IsFocused);
        });
}
