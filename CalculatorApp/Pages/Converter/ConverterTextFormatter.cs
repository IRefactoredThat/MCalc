using System.Text;

namespace CalculatorApp.Pages.Converter;

internal static class ConverterTextFormatter
{
    private const char CanonicalDecimalSeparator = '.';

    public static string Format(string value,
        char decimalSeparator, char thousandSeparator)
    {
        var decimalIndex = value.IndexOf(CanonicalDecimalSeparator);
        var integerEnd = decimalIndex >= 0 ? decimalIndex : value.Length;
        var signLength = value.StartsWith('-') ? 1 : 0;
        var integerLength = integerEnd - signLength;
        var separatorCount = thousandSeparator == '\0' || integerLength <= 3
            ? 0
            : (integerLength - 1) / 3;

        var builder = new StringBuilder(value.Length + separatorCount);
        builder.Append(value, 0, signLength);

        for (var index = signLength; index < integerEnd; index++)
        {
            if (thousandSeparator != '\0' &&
                integerLength > 3 &&
                index > signLength &&
                (integerEnd - index) % 3 == 0)
            {
                builder.Append(thousandSeparator);
            }

            builder.Append(value[index]);
        }

        if (decimalIndex >= 0)
        {
            builder.Append(decimalSeparator);
            builder.Append(value, decimalIndex + 1, value.Length - decimalIndex - 1);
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
