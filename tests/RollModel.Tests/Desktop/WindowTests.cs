using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Xunit;

namespace RollModel.Tests.Desktop;

public class WindowTests
{
    [Fact]
    public async Task Enter_rolls_as_soon_as_the_window_opens()
    {
        ScriptedDice dice = new(17);

        await HeadlessApp.Run(dice.Roller, window =>
        {
            Assert.True(window.Find<Button>("Roll").IsFocused);

            window.KeyPressQwerty(PhysicalKey.Enter, RawInputModifiers.None);
            window.KeyReleaseQwerty(PhysicalKey.Enter, RawInputModifiers.None);

            window.Find<TextBlock>("Total: 17");
        });

        dice.AssertAllUsed();
    }
}
