using System.Globalization;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Shared.History.Converters;

public class NumeralSystemNameConverter : IValueConverter
{
    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is NumeralSystem numeralSystem ? numeralSystem.Abbreviation : string.Empty;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
