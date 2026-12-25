using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace RollModel.Desktop;

/// <summary>Says why the app could not open. Uses nothing from Avalonia, which may be what failed.</summary>
internal static class StartupFailure
{
    private const string Title = "Roll Model";
    private const uint ErrorIcon = 0x10;

    public static void Report(Exception exception)
    {
        // The outer exceptions say only that something failed to load. The innermost says what.
        string message =
            $"Roll Model could not open. {exception.GetBaseException().Message.Trim()}\n\n"
                + "Extract the whole download again, and keep all of its files together.";
        Console.Error.WriteLine(message);

        if (OperatingSystem.IsWindows())
        {
            _ = MessageBox(0, message, Title, ErrorIcon);
        }
        else
        {
            ShowWithZenity(message);
        }
    }

    private static void ShowWithZenity(string message)
    {
        // Without --no-markup, characters such as < in the message would be read as formatting.
        string[] arguments = ["--error", "--no-markup", $"--title={Title}", $"--text={message}"];
        try
        {
            using Process process = Process.Start("zenity", arguments);
            process.WaitForExit();
        }
        catch (Win32Exception)
        {
            // Zenity is not installed, so standard error has the only copy of the message.
        }
    }

    [DllImport("user32.dll", EntryPoint = "MessageBoxW", CharSet = CharSet.Unicode)]
    private static extern int MessageBox(nint owner, string text, string caption, uint type);
}
