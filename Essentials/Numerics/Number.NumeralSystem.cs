using System.Globalization;

namespace Essentials.Numerics;

public readonly partial struct Number
{
    private const NumberStyles DecimalNumberStyles =
        NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent |
        NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign;

    /// <summary>
    /// Tries to parse a value written in the specified numeral system using the current
    /// precision and <c>.</c> as the decimal separator.
    /// </summary>
    public static bool TryParse(string? value, NumeralSystem numberBase, out Number result) =>
        TryParseDigits(value, numberBase, '.', out result);

    /// <summary>
    /// Tries to parse an expression number written in the specified numeral system using
    /// the current precision. Decimal numbers may use digit grouping and an exponent; other
    /// numeral systems are plain digits with an optional sign and fraction.
    /// </summary>
    /// <param name="value">The text to parse.</param>
    /// <param name="numberBase">The numeral system the digits are written in.</param>
    /// <param name="info">Supplies the decimal and group separators.</param>
    /// <param name="result">The parsed value.</param>
    public static bool TryParse(string? value, NumeralSystem numberBase,
        NumberFormatInfo info, out Number result) =>
        numberBase == NumeralSystem.Decimal
            ? TryParse(value, DecimalNumberStyles, info, out result)
            : TryParseDigits(value, numberBase, info.NumberDecimalSeparator[0], out result);

    private static bool TryParseDigits(string? value, NumeralSystem numberBase,
        char decimalSeparator, out Number result)
    {
        result = default;

        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        var isNegative = value[0] == '-';
        var digitCount = 0;
        var separatorSeen = false;

        for (var i = isNegative ? 1 : 0; i < value.Length; i++)
        {
            var character = value[i];

            if (character == decimalSeparator && !separatorSeen)
            {
                separatorSeen = true;
                continue;
            }

            if (!NumeralSystemConverter.TryGetDigit(character, numberBase, out _))
            {
                return false;
            }

            digitCount++;
        }

        if (digitCount == 0)
        {
            return false;
        }

        if (!NumeralSystemConverter.TryParseRational(value, numberBase,
            decimalSeparator, '\0', out var parsedValue))
        {
            return false;
        }

        var scaled = (parsedValue.Numerator * ScaleFactor)
            .DivideRounded(parsedValue.Denominator);

        if (scaled.ExceedsWholeDigitLimit(Precision))
        {
            return false;
        }

        result = FromScaled(scaled, Precision);
        return true;
    }

    /// <summary>
    /// Formats this value as an expression number in the specified numeral system: signed,
    /// with the fraction written out to as many digits as the current precision needs, so
    /// <see cref="TryParse(string, NumeralSystem, NumberFormatInfo, out Number)"/> reads
    /// back the same value, unless <paramref name="roundFraction"/> is set.
    /// </summary>
    /// <param name="numberBase">The numeral system to write the value in.</param>
    /// <param name="decimalSeparator">The character between the integer and the fraction.</param>
    /// <param name="thousandSeparator">The character between digit groups, or <c>null</c> for none.</param>
    /// <param name="roundFraction">Rounds the fraction to as many digits as the current
    /// precision, for display only: the text may not read back as the same value.</param>
    public string ToString(NumeralSystem numberBase, char decimalSeparator,
        char? thousandSeparator, bool roundFraction = false)
    {
        var scale = Math.Min(_scale, Precision);

        return NumeralSystemConverter.FormatExpressionNumber(
            new Rational(_scaled.Rescale(_scale, scale), BigIntegerExtensions.Pow10(scale)),
            numberBase, roundFraction, decimalSeparator, thousandSeparator);
    }
}
