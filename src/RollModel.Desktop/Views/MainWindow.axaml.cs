using Avalonia.Controls;

namespace RollModel.Desktop.Views;

internal sealed partial class MainWindow : Window
{
    public MainWindow() => InitializeComponent();

    /// <summary>Focuses Roll, so that Enter or Space rolls as soon as the app opens.</summary>
    protected override void OnOpened(EventArgs e)
    {
        base.OnOpened(e);
        RollButton.Focus();
    }
}
