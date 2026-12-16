namespace Essentials.Numerics;

public readonly partial struct Number
{
    /// <summary>
    /// Tries to parse a value written in the specified numeral system using the current precision.
    /// </summary>
    public static bool TryParse(string? value, NumeralSystem numberBase, out Number result) =>
        TryParse(value, numberBase, '.', out result);

    /// <summary>
    /// Tries to parse a value written in the specified numeral system using the current
    /// precision.
    /// </summary>
    public static bool TryParse(string? value, NumeralSystem numberBase,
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
            decimalSeparator, '\0', out var numerator, out var denominator))
        {
            return false;
        }

        var scaled = (numerator * ScaleFactor).DivideRounded(denominator);

        if (scaled.ExceedsWholeDigitLimit(Precision))
        {
            return false;
        }

        result = FromScaled(scaled, Precision);
        return true;
    }

    /// <summary>
    /// Formats this value in the specified numeral system using the current precision.
    /// </summary>
    public string ToString(NumeralSystem numberBase,
        bool useTwosComplement, bool useRepeatingParentheses,
        char decimalSeparator, char thousandSeparator)
    {
        var scaleFactor = BigIntegerExtensions.Pow10(_scale);

        return NumeralSystemConverter.FormatRational(
            _scaled, scaleFactor, numberBase, useTwosComplement,
            useRepeatingParentheses, decimalSeparator, thousandSeparator);
    }
}
