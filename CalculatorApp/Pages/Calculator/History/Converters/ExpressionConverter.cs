using System.Globalization;
using System.Text;
using CalculatorApp.Pages.Settings.Formatting;

namespace CalculatorApp.Pages.Calculator.History.Converters;

public class ExpressionConverter : BindableObject, IValueConverter
{
    public static readonly BindableProperty FormattingSettingsProperty =
        BindableProperty.Create(
            nameof(FormattingSettings),
            typeof(FormattingSettings),
            typeof(ExpressionConverter));

    public FormattingSettings FormattingSettings
    {
        get => (FormattingSettings)GetValue(FormattingSettingsProperty);
        set => SetValue(FormattingSettingsProperty, value);
    }

    private readonly StringBuilder _buffer = new();

    public object Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is not string tokenText)
        {
            return string.Empty;
        }

        var text = tokenText.AsSpan();

        foreach (var tokenRange in text.Split(TokenTextExtensions.TokenSeparator))
        {
            var tokenValue = text[tokenRange];

            if (tokenValue.IsEmpty)
            {
                continue;
            }

            if (TokenTextExtensions.IsOperatorToken(tokenValue))
            {
                _buffer.Append(tokenValue);
            }
            else
            {
                ResultConverter.FormatNumber(tokenValue, FormattingSettings, _buffer);
            }
        }

        var expression = _buffer.ToString();
        _buffer.Clear();
        return expression;
    }

    public object ConvertBack(
        object? value,
        Type targetType,
        object? parameter,
        CultureInfo culture)
        => throw new NotSupportedException();
}
