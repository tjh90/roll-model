using System.Runtime.InteropServices;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;

namespace RollModel.Desktop;

internal static class Program
{
    private const int UnexpectedFailure = 1;
    private const uint AppAndSystemFolders = 0x1000;

    // Windows needs a single-threaded apartment for the clipboard.
    [STAThread]
    public static int Main(string[] args)
    {
        // By default, Windows also looks for libraries in the current folder and on the PATH, where
        // another program's version of a missing one could be used instead of reporting it.
        if (OperatingSystem.IsWindows())
        {
            _ = SetDefaultDllDirectories(AppAndSystemFolders);
        }

        try
        {
            return AppBuilder.Configure<App>()
                .UsePlatformDetect()
                .StartWithClassicDesktopLifetime(args);
        }
        catch (Exception exception) when (!HasOpened())
        {
            StartupFailure.Report(exception);
            return UnexpectedFailure;
        }
    }

    /// <summary>Whether the window opened, after which a problem is not about starting.</summary>
    private static bool HasOpened() =>
        Application.Current?.ApplicationLifetime
            is IClassicDesktopStyleApplicationLifetime { MainWindow.IsLoaded: true };

    [DllImport("kernel32.dll")]
    private static extern bool SetDefaultDllDirectories(uint folders);
}
