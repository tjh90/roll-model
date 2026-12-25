using System.Globalization;
using Avalonia.Data;
using Avalonia.Data.Converters;

namespace RollModel.Desktop.Views;

/// <summary>Binds a set of radio buttons to one value. Each button's parameter is the value it stands for.</summary>
internal sealed class EqualsConverter : IValueConverter
{
    public static readonly EqualsConverter Instance = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        Equals(value, parameter);

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is true ? parameter : BindingOperations.DoNothing;
}
