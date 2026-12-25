using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using RollModel.Desktop.ViewModels;

namespace RollModel.Desktop.Views;

internal sealed partial class RollFormView : UserControl
{
    public RollFormView() => InitializeComponent();

    /// <summary>Adds a row, and moves the keyboard to it if the button becomes unavailable.</summary>
    private void OnAddBonusDiceClick(object? sender, RoutedEventArgs e)
    {
        if (DataContext is not RollSession session)
        {
            return;
        }

        NavigationMethod method = AddBonusDiceButton.GetNavigationMethod();
        session.Form.AddBonusDiceCommand.Execute(null);
        e.Handled = true; // The button would otherwise run its command as well.
        UpdateLayout();

        if (!AddBonusDiceButton.IsEffectivelyEnabled)
        {
            BonusRows.ContainerFromIndex(session.Form.BonusDice.Count - 1)?
                .GetVisualDescendants().OfType<TextBox>().First().Focus(method);
        }
    }

    /// <summary>Removes a row and moves the keyboard to what takes its place, which would otherwise be lost.</summary>
    private void OnRemoveBonusDiceClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: BonusDiceForm row } button || DataContext is not RollSession session)
        {
            return;
        }

        NavigationMethod method = button.GetNavigationMethod();
        int index = session.Form.BonusDice.IndexOf(row);
        session.Form.BonusDice.RemoveAt(index);
        UpdateLayout();

        Control? next = session.Form.HasBonusDice ? AddBonusDiceButton : BonusDiceButton;
        if (index < session.Form.BonusDice.Count)
        {
            next = BonusRows.ContainerFromIndex(index)?.GetVisualDescendants().OfType<Button>().Last();
        }

        next?.Focus(method);
    }
}
