using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using FlaUI.Core;
using FlaUI.Core.AutomationElements;
using FlaUI.Core.Definitions;
using FlaUI.Core.Tools;
using FlaUI.UIA3;
using Xunit;

namespace RollModel.Desktop.Tests;

/// <summary>
/// Tests the app in <c>publish/desktop</c>, and its version against <c>publish/cli/dice.exe</c>. Both must be
/// published first. Copying a roll replaces what is on the clipboard.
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

            Find(window, $"Version {GetCliVersion()}", ControlType.Text);

            // These use the accessibility interface rather than real key presses, so the test does
            // not depend on which window has the keyboard.
            Find(window, "Number of dice", ControlType.Edit).Patterns.Value.Pattern.SetValue("2");
            Find(window, "Roll", ControlType.Button).AsButton().Invoke();

            AutomationElement? total = Retry.WhileNull(
                () => window.FindFirstDescendant(find => find.ByAutomationId("Total")), _timeout).Result;
            Assert.NotNull(total);

            // Nothing in the window can be read once the app has closed.
            string shownTotal = total.Name;
            Assert.InRange(int.Parse(shownTotal, CultureInfo.InvariantCulture), 2, 40);

            Find(window, "Copy as text", ControlType.Button).AsButton().Invoke();
            Find(window, "Copied", ControlType.Text);

            window.Close();
            Assert.True(process.WaitForExit(_timeout), "The app did not close.");
            Assert.Equal(0, process.ExitCode);

            // The copy must outlast the app, and its total must match its dice.
            string copied = ReadOutput("powershell.exe", "-NoProfile", "-Command", "Get-Clipboard -Raw");
            Assert.False(
                string.IsNullOrWhiteSpace(copied),
                "The clipboard is empty or cannot be read, which happens while the computer is locked.");
            Match copy = Regex.Match(
                copied.ReplaceLineEndings("\n"),
                @"^Total: (\d+)\n  Main: d20 \[(\d+)\] d20 \[(\d+)\]\n  Modifier: \+0\s*$");
            Assert.True(copy.Success, "The clipboard does not have the roll in the CLI's layout.");
            int[] numbers =
            [
                .. copy.Groups.Values.Skip(1)
                    .Select(group => int.Parse(group.Value, CultureInfo.InvariantCulture)),
            ];
            Assert.Equal(numbers[0], numbers[1] + numbers[2]);
            Assert.Equal(shownTotal, copy.Groups[1].Value);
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

    private static string GetCliVersion() => ReadOutput(PublishedPath("cli/dice.exe"), "--version").Trim();

    private static string ReadOutput(string program, params string[] arguments)
    {
        ProcessStartInfo start = new(program, arguments) { RedirectStandardOutput = true };
        using Process process = Process.Start(start)!;
        return process.StandardOutput.ReadToEnd();
    }

    // A field and its label have the same name, so the type is needed to tell them apart.
    private static AutomationElement Find(Window window, string name, ControlType type)
    {
        AutomationElement? element = Retry.WhileNull(
            () => window.FindFirstDescendant(find => find.ByName(name).And(find.ByControlType(type))), _timeout).Result;
        Assert.True(element is not null, $"The window has no {type} named '{name}'.");
        return element;
    }

    private static string PublishedPath(string file, [CallerFilePath] string sourceFile = "") =>
        Path.GetFullPath(Path.Combine(sourceFile, "../../../publish", file));
}
