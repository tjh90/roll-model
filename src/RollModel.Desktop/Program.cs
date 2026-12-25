using Avalonia;

namespace RollModel.Desktop;

internal static class Program
{
    // Windows needs a single-threaded apartment for the clipboard.
    [STAThread]
    public static int Main(string[] args) =>
        AppBuilder.Configure<App>().UsePlatformDetect().StartWithClassicDesktopLifetime(args);
}
