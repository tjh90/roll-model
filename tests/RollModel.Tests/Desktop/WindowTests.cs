using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Styling;
using RollModel.Core;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

public class WindowTests
{
    [Fact]
    public Task The_window_opens_maximised_with_an_icon() =>
        HeadlessApp.Run(new ScriptedDice().Roller, window =>
        {
            Assert.Equal(WindowState.Maximized, window.WindowState);
            Assert.NotNull(window.Icon);
        });

    [Theory]
    [InlineData(PhysicalKey.Enter)]
    [InlineData(PhysicalKey.Space)]
    public async Task A_key_rolls_as_soon_as_the_window_opens(PhysicalKey key)
    {
        ScriptedDice dice = new(17);

        await HeadlessApp.Run(dice.Roller, window =>
        {
            Assert.True(window.Find<Button>("Roll").IsFocused);

            window.Press(key);

            Assert.Equal(["17"], window.Totals());
        });

        dice.AssertAllUsed();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task The_window_opens_in_the_systems_theme_and_can_switch(bool isSystemDark) =>
        HeadlessApp.Run(
            new ScriptedDice(17).Roller,
            window =>
            {
                ToggleSwitch darkMode = window.Find<ToggleSwitch>("Dark mode");
                Assert.Equal(isSystemDark, darkMode.IsChecked);
                window.Type("Modifier", "3");
                window.Press(PhysicalKey.Enter);

                window.Choose(darkMode);

                Assert.Equal(!isSystemDark, window.ActualThemeVariant == ThemeVariant.Dark);
                Assert.Equal(!isSystemDark, darkMode.IsChecked);
                Assert.Equal("3", window.Find<TextBox>("Modifier").Text);
                Assert.Equal(["20"], window.Totals());
            },
            isSystemDark);

    [Fact]
    public Task Every_control_has_a_name() =>
        HeadlessApp.Run(new DiceRoller(), window =>
        {
            FillWindow(window);

            Assert.All(
                window.Visible<Control>().Where(control => control is Button or TextBox),
                control => Assert.False(
                    string.IsNullOrWhiteSpace(HeadlessApp.GetName(control)), $"{control} has no name."));
        });

    [Theory]
    [InlineData(400)]
    [InlineData(899)]
    [InlineData(900)]
    [InlineData(1920)]
    public Task Nothing_needs_sideways_scrolling(int width) =>
        HeadlessApp.Run(new DiceRoller(), window =>
        {
            window.Width = width;
            FillWindow(window);

            Assert.All(
                window.Visible<Control>().Where(control => control is Button or TextBox or TextBlock),
                control =>
                {
                    double left = control.TranslatePoint(default, window)!.Value.X;
                    Assert.InRange(left, 0, width);
                    Assert.InRange(left + control.Bounds.Width, 0, width);
                });
        });

    [Theory]
    [InlineData(400)]
    [InlineData(1920)]
    public Task Explanations_are_not_cut_off(int width) =>
        HeadlessApp.Run(new DiceRoller(), window =>
        {
            window.Width = width;
            FillWindow(window);
            window.Find<CheckBox>("Apply reroll and minimum to added dice");

            Assert.All(
                window.Visible<TextBlock>().Where(text => text.Classes.Contains("note")),
                text => Assert.True(
                    text.TextLayout.Width <= text.Bounds.Width + 1, $"'{text.Text}' is cut off."));
        });

    [Fact]
    public Task Roll_stays_in_view_in_a_wide_window_and_can_be_scrolled_to_in_a_narrow_one() =>
        HeadlessApp.Run(new DiceRoller(), window =>
        {
            window.Height = 300;
            FillWindow(window);
            Button roll = window.Find<Button>("Roll");
            Assert.InRange(Bottom(roll), 0, 300);

            window.Width = 400;
            roll = window.Find<Button>("Roll");
            roll.BringIntoView();
            Assert.InRange(Bottom(roll), 0, 300);

            double Bottom(Control control)
            {
                window.UpdateLayout();
                return control.TranslatePoint(new Point(0, control.Bounds.Height), window)!.Value.Y;
            }
        });

    [Theory]
    [InlineData(1240)]
    [InlineData(400)]
    public Task A_new_result_is_scrolled_into_view(int width) =>
        HeadlessApp.Run(new DiceRoller(), window =>
        {
            window.Width = width;
            window.Height = 500;
            for (int roll = 0; roll < 10; roll++)
            {
                window.Press(PhysicalKey.Enter);
            }

            Button oldest = window.FindAll<Button>("Roll again")[9];
            oldest.BringIntoView();
            window.UpdateLayout();
            Assert.InRange(Top(oldest), 0, 500);

            window.Choose(oldest);

            Assert.InRange(Top(window.Find<TextBlock>("Roll 11 · Latest")), 0, 500);
            double Top(Control control)
            {
                window.UpdateLayout();
                return control.TranslatePoint(default, window)!.Value.Y;
            }
        });

    /// <summary>Shows the optional controls, a large result, an earlier one, and an error.</summary>
    private static void FillWindow(MainWindow window)
    {
        window.Choose(window.Find<RadioButton>("Other"));
        foreach (string rule in (string[])["Bonus dice", "Keep some dice", "Reroll low dice", "Minimum value", "Multiply", "Repeat", "Label"])
        {
            window.Choose(window.Find<ToggleButton>(rule));
        }

        window.Choose(window.Find<CheckBox>("Limit rerolls"));
        window.Type("Number of dice", "100");
        window.Press(PhysicalKey.Enter);
        window.Press(PhysicalKey.Enter);
        window.Type("Number of dice", "1000");
        window.Press(PhysicalKey.Enter);
        Assert.Equal(2, window.FindAll<Button>("Roll again").Count);
    }
}
