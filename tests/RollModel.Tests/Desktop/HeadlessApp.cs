using Avalonia;
using Avalonia.Automation.Peers;
using Avalonia.Controls;
using Avalonia.Headless;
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
    public static Task Run(DiceRoller roller, Action<MainWindow> test) =>
        _session.Dispatch(
            () =>
            {
                MainWindow window = new() { DataContext = new RollSession(roller) };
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

    /// <summary>Finds a control by the name that screen readers announce.</summary>
    public static T Find<T>(this MainWindow window, string name)
        where T : Control =>
        Assert.Single(
            window.GetVisualDescendants().OfType<T>(),
            control => ControlAutomationPeer.CreatePeerForElement(control).GetName() == name);

    // The headless session finds this method by its name.
    public static AppBuilder BuildAvaloniaApp() =>
        AppBuilder.Configure<App>().UseHeadless(new AvaloniaHeadlessPlatformOptions());
}
