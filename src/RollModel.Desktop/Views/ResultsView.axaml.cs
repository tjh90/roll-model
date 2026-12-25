using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using RollModel.Desktop.ViewModels;

namespace RollModel.Desktop.Views;

internal sealed partial class ResultsView : UserControl
{
    public ResultsView() => InitializeComponent();

    /// <summary>Scrolls up to each new result, which appears at the top of the list.</summary>
    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);
        if (DataContext is RollSession session)
        {
            session.PropertyChanged += (_, change) =>
            {
                if (change.PropertyName == nameof(RollSession.Latest))
                {
                    LatestResult.BringIntoView();
                }
            };
        }
    }

    /// <summary>Clears the list and moves the keyboard to Roll, because this button disappears.</summary>
    private void OnClearResultsClick(object? sender, RoutedEventArgs e)
    {
        NavigationMethod method = ClearResultsButton.GetNavigationMethod();
        (DataContext as RollSession)?.ClearResultsCommand.Execute(null);
        (TopLevel.GetTopLevel(this) as MainWindow)?.FormView.RollButton.Focus(method);
    }
}
