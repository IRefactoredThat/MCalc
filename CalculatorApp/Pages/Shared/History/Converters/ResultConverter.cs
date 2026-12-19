using System.Globalization;
using System.Text;
using CalculatorApp.Pages.Settings.Formatting;
using CalculatorApp.Pages.Shared.Formatting;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Shared.History.Converters;

public class ResultConverter : BindableObject, IValueConverter
{
    public static readonly BindableProperty FormattingSettingsProperty =
        BindableProperty.Create(
            nameof(FormattingSettings),
            typeof(FormattingSettings),
            typeof(ResultConverter));

    public FormattingSettings FormattingSettings
    {
        get => (FormattingSettings)GetValue(FormattingSettingsProperty);
        set => SetValue(FormattingSettingsProperty, value);
    }

    private readonly StringBuilder _buffer = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string number)
        {
            return string.Empty;
        }

        var result = FormatNumber(number, FormattingSettings, _buffer).ToString();
        _buffer.Clear();
        return result;
    }

    public static StringBuilder FormatNumber(ReadOnlySpan<char> number,
        FormattingSettings formattingSettings, StringBuilder builder)
    {
        var integerLength = GetIntegerLength(number);

        builder.AppendGroupedInteger(number[..integerLength],
            formattingSettings.ThousandSeparator.Character);

        if (integerLength < number.Length)
        {
            builder.Append(number[integerLength] == 'E'
                ? 'E'
                : (char)formattingSettings.DecimalSeparator);
            builder.Append(number[(integerLength + 1)..]);
        }

        return builder;
    }

    private static int GetIntegerLength(ReadOnlySpan<char> number)
    {
        for (var i = 0; i < number.Length; i++)
        {
            if (number[i] is (char)DecimalSeparator.Period or (char)DecimalSeparator.Comma ||
                number[i] == 'E' && i + 1 < number.Length && number[i + 1] is '+' or '-')
            {
                return i;
            }
        }

        return number.Length;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
