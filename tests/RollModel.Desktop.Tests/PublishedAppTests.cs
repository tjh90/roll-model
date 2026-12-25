using System.Diagnostics;
using System.Runtime.CompilerServices;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Xunit;

namespace RollModel.Desktop.Tests;

/// <summary>Tests the app in <c>publish/desktop</c>, which must be published first.</summary>
public class PublishedAppTests
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(20);

    [Fact]
    public void The_app_opens_rolls_and_closes()
    {
        // FlaUI cannot report the exit code, and disposes any process object it is given.
        using Process process = Process.Start(AppPath());
        using Application app = Application.Attach(process.Id);
        try
        {
            using UIA3Automation automation = new();
            Window? window = app.GetMainWindow(automation, _timeout);
            Assert.NotNull(window);
            Assert.Equal("Roll Model", window.Title);

            // These use the accessibility interface rather than real key presses, so the test does
            // not depend on which window has the keyboard.
            Find(window, "Number of dice").AsTextBox().Text = "2";
            Find(window, "Roll").AsButton().Invoke();

            AutomationElement? total = Retry.WhileNull(
                () => window.FindAllDescendants().FirstOrDefault(
                    element => element.Name?.StartsWith("Total: ", StringComparison.Ordinal) == true),
                _timeout).Result;
            Assert.NotNull(total);
            Assert.InRange(int.Parse(total.Name["Total: ".Length..], null), 2, 40);

            window.Close();
            Assert.True(process.WaitForExit(_timeout), "The app did not close.");
            Assert.Equal(0, process.ExitCode);
        }
        finally
        {
            process.Kill();
        }
    }

    private static AutomationElement Find(Window window, string name)
    {
        AutomationElement? element = Retry.WhileNull(
            () => window.FindFirstDescendant(find => find.ByName(name)), _timeout).Result;
        Assert.True(element is not null, $"Nothing in the window is named '{name}'.");
        return element;
    }

    private static string AppPath([CallerFilePath] string sourceFile = "") =>
        Path.GetFullPath(
            Path.Combine(sourceFile, "../../../publish/desktop/roll-model.exe"));
}
