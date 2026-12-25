using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input.Platform;
using Avalonia.Interactivity;
using Avalonia.Styling;

namespace RollModel.Desktop.Views;

internal sealed partial class MainWindow : Window
{
    private const double NarrowWidth = 900;

    private bool? _isNarrow;

    public MainWindow()
    {
        InitializeComponent();
        Arrange(isNarrow: false);
        VersionText.Text = $"Version {GetVersion()}";
    }

    /// <summary>Puts text on the clipboard, where it stays after the app closes if the system allows it.</summary>
    /// <exception cref="InvalidOperationException">The system has no clipboard.</exception>
    public async Task CopyText(string text)
    {
        IClipboard clipboard = Clipboard ?? throw new InvalidOperationException("There is no clipboard.");
        await clipboard.SetTextAsync(text);
        await clipboard.FlushAsync();
    }

    /// <summary>Focuses Roll, so that Enter or Space rolls as soon as the app opens.</summary>
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        ShowTheme();
        FormView.RollButton.Focus();
    }

    protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
    {
        base.OnPropertyChanged(change);

        // Both properties can also change during construction, before there are any controls.
        if (change.Property == ActualThemeVariantProperty && DarkModeSwitch is not null)
        {
            ShowTheme();
        }
        else if (change.Property == ClientSizeProperty && Halves is not null)
        {
            Arrange(ClientSize.Width < NarrowWidth);
        }
    }

    private static string? GetVersion() =>
        typeof(MainWindow).Assembly
            .GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion;

    /// <summary>Puts the two halves side by side, or one above the other.</summary>
    private void Arrange(bool isNarrow)
    {
        if (_isNarrow == isNarrow)
        {
            return;
        }

        _isNarrow = isNarrow;
        Halves.ColumnDefinitions = new ColumnDefinitions(isNarrow ? "*" : "540,*");
        Halves.RowDefinitions = new RowDefinitions(isNarrow ? "Auto,Auto" : "*");
        Grid.SetColumn(ResultsHalf, isNarrow ? 0 : 1);
        Grid.SetRow(ResultsHalf, isNarrow ? 1 : 0);
        ResultsHalf.BorderThickness = isNarrow ? new Thickness(0, 1, 0, 0) : new Thickness(1, 0, 0, 0);
        Page.VerticalScrollBarVisibility =
            isNarrow ? ScrollBarVisibility.Auto : ScrollBarVisibility.Disabled;
    }

    // Until the switch is used, the window follows the system, even if that changes.
    private void ShowTheme() => DarkModeSwitch.IsChecked = ActualThemeVariant == ThemeVariant.Dark;

    private void OnDarkModeClick(object? sender, RoutedEventArgs e) =>
        RequestedThemeVariant =
            DarkModeSwitch.IsChecked == true ? ThemeVariant.Dark : ThemeVariant.Light;
}
