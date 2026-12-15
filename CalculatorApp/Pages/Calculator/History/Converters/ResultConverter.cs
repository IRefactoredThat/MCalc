using System.Globalization;
using System.Text;
using CalculatorApp.Pages.Settings.Formatting;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Calculator.History.Converters;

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
        if (number is ['-', .. var unsignedNumber])
        {
            builder.Append('-');
            number = unsignedNumber;
        }

        var integerLength = number.IndexOfAny(
            (char)DecimalSeparator.Period, (char)DecimalSeparator.Comma, 'E');
        if (integerLength < 0)
        {
            integerLength = number.Length;
        }

        var firstGroup = integerLength % 3;
        if (firstGroup == 0)
        {
            firstGroup = 3;
        }

        for (var offset = 0; offset < integerLength; offset++)
        {
            builder.Append(number[offset]);

            var isGroupEnd =
                offset + 1 < integerLength &&
                ((offset + 1 == firstGroup) ||
                 ((offset + 1 > firstGroup) &&
                  ((offset + 1 - firstGroup) % 3 == 0)));

            if (isGroupEnd)
            {
                builder.Append((char)formattingSettings.ThousandSeparator);
            }
        }

        if (integerLength < number.Length)
        {
            builder.Append(number[integerLength] == 'E'
                ? 'E'
                : (char)formattingSettings.DecimalSeparator);
        }

        var startIndex = integerLength + 1;

        if (startIndex < number.Length)
        {
            builder.Append(number[startIndex..]);
        }

        return builder;
    }

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
