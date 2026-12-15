using System.Text;
using CalculatorApp.Pages.Shared.Formatting;

namespace CalculatorApp.Pages.Converter;

internal static class ConverterTextFormatter
{
    private const char CanonicalDecimalSeparator = '.';

    public static string Format(string value,
        char decimalSeparator, char thousandSeparator)
    {
        var integerLength = value.IndexOf(CanonicalDecimalSeparator);
        if (integerLength < 0)
        {
            integerLength = value.Length;
        }

        var builder = new StringBuilder(value.Length + value.Length / 3);
        builder.AppendGroupedInteger(value.AsSpan(0, integerLength), thousandSeparator);

        if (integerLength < value.Length)
        {
            builder.Append(decimalSeparator);
            builder.Append(value, integerLength + 1, value.Length - integerLength - 1);
        }

        return builder.ToString();
    }

    public static string ToCanonical(string value,
        char decimalSeparator, char thousandSeparator)
    {
        var hasThousandSeparator =
            thousandSeparator != '\0' && thousandSeparator != decimalSeparator;
        var builder = new StringBuilder(value.Length);

        foreach (var character in value)
        {
            if (hasThousandSeparator && character == thousandSeparator)
            {
                continue;
            }

            builder.Append(character == decimalSeparator
                ? CanonicalDecimalSeparator
                : character);
        }

        return builder.ToString();
    }

    public static int ToCanonicalPosition(string value, int position,
        char thousandSeparator)
    {
        var clampedPosition = Math.Clamp(position, 0, value.Length);
        var canonicalPosition = 0;

        for (var index = 0; index < clampedPosition; index++)
        {
            if (thousandSeparator == '\0' || value[index] != thousandSeparator)
            {
                canonicalPosition++;
            }
        }

        return canonicalPosition;
    }

    public static int ToDisplayPosition(string value, int position,
        char thousandSeparator)
    {
        var clampedPosition = Math.Clamp(position, 0, value.Length);
        var canonicalPosition = 0;

        for (var index = 0; index < value.Length; index++)
        {
            if (canonicalPosition == clampedPosition)
            {
                return index;
            }

            if (thousandSeparator == '\0' || value[index] != thousandSeparator)
            {
                canonicalPosition++;
            }
        }

        return value.Length;
    }
}
