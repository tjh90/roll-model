using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Xunit;

namespace RollModel.Desktop.Tests;

/// <summary>
/// Tests the app in <c>publish/desktop</c>, and its version against <c>publish/dice.exe</c>. Both must be
/// published first.
/// </summary>
public class PublishedAppTests
{
    private static readonly TimeSpan _timeout = TimeSpan.FromSeconds(20);

    [Fact]
    public void The_app_opens_rolls_and_closes()
    {
        // FlaUI cannot report the exit code, and disposes any process object it is given.
        using Process process = Process.Start(PublishedPath("desktop/roll-model.exe"));
        using Application app = Application.Attach(process.Id);
        try
        {
            using UIA3Automation automation = new();
            Window? window = app.GetMainWindow(automation, _timeout);
            Assert.NotNull(window);
            Assert.Equal("Roll Model", window.Title);

            Find(window, $"Version {GetCliVersion()}");

            // These use the accessibility interface rather than real key presses, so the test does
            // not depend on which window has the keyboard.
            Find(window, "Number of dice").AsTextBox().Text = "2";
            Find(window, "Roll").AsButton().Invoke();

            AutomationElement? total = Retry.WhileNull(
                () => window.FindFirstDescendant(find => find.ByAutomationId("Total")), _timeout).Result;
            Assert.NotNull(total);
            Assert.InRange(int.Parse(total.Name, CultureInfo.InvariantCulture), 2, 40);

            window.Close();
            Assert.True(process.WaitForExit(_timeout), "The app did not close.");
            Assert.Equal(0, process.ExitCode);
        }
        finally
        {
            process.Kill();
        }
    }

    [Fact]
    public void A_missing_file_is_explained()
    {
        DirectoryInfo folder = Directory.CreateTempSubdirectory("roll-model-");
        string path = Path.Combine(folder.FullName, "roll-model.exe");
        File.Copy(PublishedPath("desktop/roll-model.exe"), path);

        // The app must not use another program's copy of a missing file, so this offers it one.
        ProcessStartInfo start = new(path) { RedirectStandardError = true };
        start.Environment["PATH"] = $"{PublishedPath("desktop")};{start.Environment["PATH"]}";
        try
        {
            using Process process = Process.Start(start)!;
            using Application app = Application.Attach(process.Id);
            try
            {
                using UIA3Automation automation = new();
                Window? message = app.GetMainWindow(automation, _timeout);
                Assert.NotNull(message);
                Assert.Equal("Roll Model", message.Title);
                AutomationElement? text = message.FindFirstDescendant(find => find.ByControlType(ControlType.Text));
                Assert.Contains("libSkiaSharp", text?.Name);
                Assert.Contains("Extract the whole download again", text?.Name);

                message.Close();
                Assert.Contains("libSkiaSharp", process.StandardError.ReadToEnd());
                Assert.True(process.WaitForExit(_timeout), "The app did not close.");
                Assert.Equal(1, process.ExitCode);
            }
            finally
            {
                process.Kill();
                process.WaitForExit();
            }
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }

    [Theory]
    [InlineData("LICENSE", "GNU GENERAL PUBLIC LICENSE")]
    [InlineData("THIRD-PARTY-NOTICES.txt", "Avalonia")]
    [InlineData("licences/ANGLE.txt", "The ANGLE Project Authors")]
    [InlineData("licences/dotnet.txt", ".NET Runtime")]
    [InlineData("licences/SkiaSharp.txt", "HarfBuzz")]
    public void Licences_are_included(string file, string text) =>
        Assert.Contains(text, File.ReadAllText(PublishedPath($"desktop/{file}")));

    private static string GetCliVersion()
    {
        ProcessStartInfo start = new(PublishedPath("dice.exe"), "--version") { RedirectStandardOutput = true };
        using Process process = Process.Start(start)!;
        return process.StandardOutput.ReadToEnd().Trim();
    }

    private static AutomationElement Find(Window window, string name)
    {
        AutomationElement? element = Retry.WhileNull(
            () => window.FindFirstDescendant(find => find.ByName(name)), _timeout).Result;
        Assert.True(element is not null, $"Nothing in the window is named '{name}'.");
        return element;
    }

    private static string PublishedPath(string file, [CallerFilePath] string sourceFile = "") =>
        Path.GetFullPath(Path.Combine(sourceFile, "../../../publish", file));
}
