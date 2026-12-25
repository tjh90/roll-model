using Avalonia.Controls;
using Avalonia.Input;

namespace RollModel.Desktop.Views;

internal static class FocusExtensions
{
    /// <summary>
    /// How to focus the control that replaces this one, so that the outline shows only for keyboard users.
    /// </summary>
    public static NavigationMethod GetNavigationMethod(this Control control) =>
        control.Classes.Contains(":focus-visible") ? NavigationMethod.Tab : NavigationMethod.Unspecified;
}
