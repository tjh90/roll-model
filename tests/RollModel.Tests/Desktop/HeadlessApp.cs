using Avalonia;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Styling;
using Avalonia.VisualTree;
using RollModel.Core;
using RollModel.Desktop;
using RollModel.Desktop.ViewModels;
using RollModel.Desktop.Views;
using Xunit;

namespace RollModel.Tests.Desktop;

/// <summary>Runs the real window without a display.</summary>
internal static class HeadlessApp
{
    private static readonly HeadlessUnitTestSession _session =
        HeadlessUnitTestSession.StartNew(typeof(HeadlessApp));

    /// <summary>Opens a window that uses the given dice, runs a test on it, and closes it.</summary>
    public static Task Run(
        DiceRoller roller, Action<MainWindow> test, bool isSystemDark = false, Func<string, Task>? copyText = null) =>
        _session.Dispatch(
            () =>
            {
                // Stands in for the system's setting, which the window inherits through the app.
                Application.Current!.RequestedThemeVariant =
                    isSystemDark ? ThemeVariant.Dark : ThemeVariant.Light;
                MainWindow window = new();
                window.DataContext = new RollSession(roller, copyText ?? window.CopyText);
                window.Show();
                try
                {
                    test(window);
                }
                finally
                {
                    window.Close();
                }
            },
            TestContext.Current.CancellationToken);

    /// <summary>Finds the only visible control with a name.</summary>
    public static T Find<T>(this MainWindow window, string name)
        where T : Control =>
        Assert.Single(window.FindAll<T>(name));

    /// <summary>Finds every visible control with a name, from top to bottom.</summary>
    public static IReadOnlyList<T> FindAll<T>(this MainWindow window, string name)
        where T : Control =>
        [.. window.Visible<T>().Where(control => GetName(control) == name)];

    public static IEnumerable<T> Visible<T>(this MainWindow window)
        where T : Control
    {
        window.UpdateLayout();
        return window.GetVisualDescendants().OfType<T>().Where(control => control.IsEffectivelyVisible);
    }

    /// <summary>Gets the name that screen readers announce.</summary>
    public static string? GetName(Control control) =>
        ControlAutomationPeer.CreatePeerForElement(control).GetName();

    /// <summary>Every listed total, newest first.</summary>
    public static IEnumerable<string?> Totals(this MainWindow window) =>
        window.Visible<TextBlock>()
            .Where(text => AutomationProperties.GetAutomationId(text) == "Total")
            .Select(text => text.Text);

    /// <summary>The latest result's dice, each as its first face and what then happened to it.</summary>
    public static IEnumerable<string> LatestDice(this MainWindow window) =>
        window.Visible<Panel>()
            .Where(panel => panel.Classes.Contains("die"))
            .Select(panel => string.Join(' ', panel.GetVisualParent()!.GetVisualDescendants().OfType<TextBlock>()
                .Where(text => text.IsEffectivelyVisible && !text.Classes.Contains("note"))
                .Select(text => text.Text)));

    /// <summary>Reads the headless platform's clipboard, which is separate from the system's.</summary>
    public static string? CopiedText(this MainWindow window)
    {
        Task<string?> text = window.Clipboard!.TryGetTextAsync();
        Assert.True(text.IsCompletedSuccessfully);
        return text.Result;
    }

    /// <summary>Presses and releases a key.</summary>
    public static void Press(this MainWindow window, PhysicalKey key)
    {
        window.KeyPressQwerty(key, RawInputModifiers.None);
        window.KeyReleaseQwerty(key, RawInputModifiers.None);
    }

    /// <summary>Moves to a control and presses Space, which chooses or presses it.</summary>
    public static void Choose(this MainWindow window, Control control)
    {
        Assert.True(control.Focus(NavigationMethod.Tab));
        window.Press(PhysicalKey.Space);
    }

    /// <summary>Checks that a control has the keyboard, and shows that it does.</summary>
    public static void AssertHasKeyboard(Control control)
    {
        Assert.True(control.IsFocused);
        Assert.Contains(":focus-visible", control.Classes);
    }

    /// <summary>Replaces the text in a field by typing.</summary>
    public static void Type(this MainWindow window, string field, string text)
    {
        TextBox box = window.Find<TextBox>(field);
        Assert.True(box.Focus());
        box.SelectAll();
        window.Press(PhysicalKey.Delete);
        window.KeyTextInput(text);
    }

    // The headless session finds this method by its name.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
