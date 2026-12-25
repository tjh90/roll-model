using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using RollModel.Desktop.ViewModels;

namespace RollModel.Desktop.Views;

internal sealed partial class RollFormView : UserControl
{
    public RollFormView() => InitializeComponent();

    /// <summary>Removes a row and moves the keyboard to what takes its place, which would otherwise be lost.</summary>
    private void OnRemoveBonusDiceClick(object? sender, RoutedEventArgs e)
    {
        if (sender is not Button { DataContext: BonusDiceForm row } || DataContext is not RollSession session)
        {
            return;
        }

        int index = session.Form.BonusDice.IndexOf(row);
        session.Form.BonusDice.RemoveAt(index);
        UpdateLayout();

        Control? next = session.Form.HasBonusDice ? AddBonusDiceButton : BonusDiceButton;
        if (index < session.Form.BonusDice.Count)
        {
            next = BonusRows.ContainerFromIndex(index)?.GetVisualDescendants().OfType<Button>().Last();
        }

        next?.Focus();
    }
}
