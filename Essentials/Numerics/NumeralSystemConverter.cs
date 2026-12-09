using System.Numerics;
using System.Text;

namespace Essentials.Numerics;

/// <summary>
/// Converts integer and fractional values between the supported numeral systems.
/// </summary>
public static class NumeralSystemConverter
{
    /// <summary>
    /// Maximum number of digits accepted by the converter.
    /// </summary>
    public const int MaxDigits = Number.MaxWholeDigits;

    /// <summary>
    /// Maximum number of fractional digits shown after base conversion.
    /// </summary>
    public const int MaxFractionDigits = Number.MaxPrecision;

    private const string Digits = "0123456789ABCDEF";

    /// <summary>
    /// Returns the base represented by <paramref name="numberBase"/>.
    /// </summary>
    public static int GetRadix(NumeralSystem numberBase) => (int)numberBase;

    /// <summary>
    /// Formats <paramref name="value"/> in the requested numeral system.
    /// </summary>
    public static string Format(BigInteger value, NumeralSystem numberBase)
    {
        if (numberBase is NumeralSystem.Decimal || value.Sign >= 0)
        {
            return FormatSignedMagnitude(value, numberBase);
        }

        return FormatTwosComplement(value, numberBase);
    }

    /// <summary>
    /// Formats an input string from <paramref name="sourceBase"/> in <paramref name="targetBase"/>.
    /// </summary>
    public static string FormatInput(string input, NumeralSystem sourceBase,
        NumeralSystem targetBase) =>
        FormatInputCore(input, sourceBase, targetBase, useTwosComplement: true);

    /// <summary>
    /// Formats an input string from <paramref name="sourceBase"/> in
    /// <paramref name="targetBase"/> using a leading sign for negative integers.
    /// </summary>
    public static string FormatInputSigned(string input, NumeralSystem sourceBase,
        NumeralSystem targetBase) =>
        FormatInputCore(input, sourceBase, targetBase, useTwosComplement: false);

    /// <summary>
    /// Parses an input string into a rational value.
    /// </summary>
    public static bool TryParseRational(string input, NumeralSystem sourceBase,
        out BigInteger numerator, out BigInteger denominator) =>
        TryParseRational(input, sourceBase, '.', '\0',
            out numerator, out denominator);

    /// <summary>
    /// Parses an input string with the specified display separators into a rational value.
    /// </summary>
    public static bool TryParseRational(string input, NumeralSystem sourceBase,
        char decimalSeparator, char thousandSeparator,
        out BigInteger numerator, out BigInteger denominator)
    {
        numerator = BigInteger.Zero;
        denominator = BigInteger.One;

        if (string.IsNullOrEmpty(input) || input == "-")
        {
            return true;
        }

        var normalizedInput = NormalizeSeparators(
            input, decimalSeparator, thousandSeparator);

        var isNegative = normalizedInput.StartsWith('-');
        var unsignedInput = isNegative ? normalizedInput[1..] : normalizedInput;
        var separatorIndex = unsignedInput.IndexOf('.');

        var integerText = separatorIndex >= 0
            ? unsignedInput[..separatorIndex]
            : unsignedInput;
        var fractionText = separatorIndex >= 0
            ? unsignedInput[(separatorIndex + 1)..]
            : string.Empty;

        if (integerText.Length == 0)
        {
            integerText = "0";
        }

        var integerValue = ParseInteger(integerText, sourceBase);
        numerator = isNegative ? -integerValue : integerValue;
        denominator = BigInteger.One;

        if (fractionText.Length == 0)
        {
            return true;
        }

        var sourceRadix = GetRadix(sourceBase);
        var fractionNumerator = BigInteger.Zero;
        var fractionDenominator = BigInteger.One;

        foreach (var character in fractionText)
        {
            if (!TryGetDigit(character, sourceBase, out var digit))
            {
                continue;
            }

            fractionNumerator = fractionNumerator * sourceRadix + digit;
            fractionDenominator *= sourceRadix;
        }

        numerator = numerator * fractionDenominator + (isNegative ? -fractionNumerator : fractionNumerator);
        denominator = fractionDenominator;

        if (numerator.IsZero && isNegative)
        {
            // Preserve negative zero as a sign-only marker by returning zero; sign is
            // represented by the input text. Callers should use the text for this case.
        }

        return true;
    }

    /// <summary>
    /// Formats a rational value in the requested numeral system.
    /// </summary>
    public static string FormatRational(BigInteger numerator, BigInteger denominator,
        NumeralSystem targetBase, bool useTwosComplement = true) =>
        FormatRational(numerator, denominator, targetBase, useTwosComplement, '.', '\0');

    /// <summary>
    /// Formats a rational value with the specified display separators.
    /// </summary>
    public static string FormatRational(BigInteger numerator, BigInteger denominator,
        NumeralSystem targetBase, bool useTwosComplement,
        char decimalSeparator, char thousandSeparator)
    {
        if (denominator.IsZero)
        {
            return "0";
        }

        if (denominator.Sign < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        (numerator, denominator) = RoundToPrecision(numerator, denominator);

        var integerPart = BigInteger.DivRem(numerator, denominator, out var remainder);
        if (remainder.Sign < 0)
        {
            remainder = -remainder;
        }

        var isNegative = numerator.Sign < 0;
        var absInteger = BigInteger.Abs(integerPart);
        var signedInteger = isNegative ? -absInteger : absInteger;

        if (remainder.IsZero)
        {
            var formattedInteger = useTwosComplement
                ? Format(signedInteger, targetBase)
                : FormatSignedMagnitude(signedInteger, targetBase);

            return ApplyGrouping(formattedInteger, thousandSeparator);
        }

        var formattedFraction = ConvertFractionRemainder(
            BigInteger.Abs(remainder), denominator, targetBase);

        if (formattedFraction.Length == 0)
        {
            var formattedInteger = FormatSignedMagnitude(signedInteger, targetBase);

            return ApplyGrouping(formattedInteger, thousandSeparator);
        }

        var integerText = FormatSignedMagnitude(signedInteger, targetBase);
        var groupedInteger = ApplyGrouping(integerText, thousandSeparator);
        var signPrefix = isNegative && absInteger.IsZero ? "-" : string.Empty;

        return $"{signPrefix}{groupedInteger}{decimalSeparator}{formattedFraction}";
    }

    private static string FormatInputCore(string input, NumeralSystem sourceBase,
        NumeralSystem targetBase, bool useTwosComplement)
    {
        if (string.IsNullOrEmpty(input) || input == "-")
        {
            return "0";
        }

        var isNegative = input.StartsWith('-');
        var unsignedInput = isNegative ? input[1..] : input;
        var separatorIndex = unsignedInput.IndexOf('.');

        var integerText = separatorIndex >= 0
            ? unsignedInput[..separatorIndex]
            : unsignedInput;
        var fractionText = separatorIndex >= 0
            ? unsignedInput[(separatorIndex + 1)..]
            : string.Empty;

        if (integerText.Length == 0)
        {
            integerText = "0";
        }

        var integerValue = ParseInteger(integerText, sourceBase);
        var signedInteger = isNegative ? -integerValue : integerValue;

        if (fractionText.Length == 0)
        {
            return useTwosComplement
                ? Format(signedInteger, targetBase)
                : FormatSignedMagnitude(signedInteger, targetBase);
        }

        var formattedFraction = ConvertFraction(fractionText, sourceBase, targetBase);

        if (formattedFraction.Length == 0)
        {
            return FormatSignedMagnitude(signedInteger, targetBase);
        }

        var formattedInteger = FormatSignedMagnitude(signedInteger, targetBase);
        var signPrefix = isNegative && integerValue.IsZero ? "-" : string.Empty;

        return $"{signPrefix}{formattedInteger}.{formattedFraction}";
    }

    /// <summary>
    /// Tries to read a single digit for <paramref name="numberBase"/>.
    /// </summary>
    public static bool TryGetDigit(char character,
        NumeralSystem numberBase, out int digit)
    {
        digit = character switch
        {
            >= '0' and <= '9' => character - '0',
            >= 'A' and <= 'F' => character - 'A' + 10,
            >= 'a' and <= 'f' => character - 'a' + 10,
            _ => -1,
        };

        if (digit >= 0 && digit < GetRadix(numberBase))
        {
            return true;
        }

        digit = -1;
        return false;

    }

    private static string NormalizeSeparators(string input,
        char decimalSeparator, char thousandSeparator)
    {
        var hasThousandSeparator =
            thousandSeparator != '\0' && thousandSeparator != decimalSeparator;
        var builder = new StringBuilder(input.Length);

        foreach (var character in input)
        {
            if (hasThousandSeparator && character == thousandSeparator)
            {
                continue;
            }

            builder.Append(character == decimalSeparator ? '.' : character);
        }

        return builder.ToString();
    }

    private static BigInteger ParseInteger(string text, NumeralSystem numberBase)
    {
        var radix = GetRadix(numberBase);
        var value = BigInteger.Zero;

        foreach (var character in text)
        {
            if (!TryGetDigit(character, numberBase, out var digit))
            {
                continue;
            }

            value = value * radix + digit;
        }

        return value;
    }

    private static string ConvertFraction(string fractionText,
        NumeralSystem sourceBase, NumeralSystem targetBase)
    {
        var sourceRadix = GetRadix(sourceBase);

        var numerator = BigInteger.Zero;
        var denominator = BigInteger.One;

        foreach (var character in fractionText)
        {
            if (!TryGetDigit(character, sourceBase, out var digit))
            {
                continue;
            }

            numerator = numerator * sourceRadix + digit;
            denominator *= sourceRadix;
        }

        return numerator.IsZero ? string.Empty :
            ConvertFractionRemainder(numerator, denominator, targetBase);
    }

    // Rounding to avoid precision errors
    private static (BigInteger Numerator, BigInteger Denominator) RoundToPrecision(
        BigInteger numerator, BigInteger denominator)
    {
        var scaleFactor = BigIntegerExtensions.Pow10(Number.Precision);
        var scaled = (numerator * scaleFactor).DivideRounded(denominator);

        return (scaled, scaleFactor);
    }

    private static string ConvertFractionRemainder(BigInteger numerator,
        BigInteger denominator, NumeralSystem targetBase)
    {
        if (numerator.IsZero)
        {
            return string.Empty;
        }

        var targetRadix = GetRadix(targetBase);
        var result = new StringBuilder();
        var remaining = numerator;

        for (var index = 0; index < MaxFractionDigits && !remaining.IsZero; index++)
        {
            remaining *= targetRadix;
            var digit = BigInteger.DivRem(remaining, denominator, out remaining);
            result.Append(Digits[(int)digit]);
        }

        return result.ToString().TrimEnd('0');
    }

    private static string ApplyGrouping(string value, char thousandSeparator)
    {
        if (thousandSeparator == '\0')
        {
            return value;
        }

        var startIndex = value.StartsWith('-') ? 1 : 0;
        var digitCount = value.Length - startIndex;

        if (digitCount <= 3)
        {
            return value;
        }

        var separatorCount = (digitCount - 1) / 3;
        var builder = new StringBuilder(value.Length + separatorCount);
        builder.Append(value, 0, startIndex);

        for (var index = startIndex; index < value.Length; index++)
        {
            if (index > startIndex && (value.Length - index) % 3 == 0)
            {
                builder.Append(thousandSeparator);
            }

            builder.Append(value[index]);
        }

        return builder.ToString();
    }

    private static string FormatSignedMagnitude(BigInteger value, NumeralSystem numberBase)
    {
        if (value.IsZero)
        {
            return "0";
        }

        var radix = GetRadix(numberBase);
        var remaining = BigInteger.Abs(value);
        var reversed = new StringBuilder();

        while (!remaining.IsZero)
        {
            var digit = (int)(remaining % radix);
            reversed.Append(Digits[digit]);
            remaining /= radix;
        }

        if (value.Sign < 0)
        {
            reversed.Append('-');
        }

        return Reverse(reversed);
    }

    private static string FormatTwosComplement(BigInteger value, NumeralSystem numberBase)
    {
        var groupBits = numberBase switch
        {
            NumeralSystem.Binary => 4,
            NumeralSystem.Octal => 3,
            NumeralSystem.Hexadecimal => 4,
            _ => 1,
        };

        var width = groupBits;
        while (true)
        {
            var min = -BigInteger.One << (width - 1);
            var max = (BigInteger.One << (width - 1)) - 1;
            if (value >= min && value <= max)
            {
                break;
            }

            width += groupBits;
        }

        var unsignedValue = (BigInteger.One << width) + value;
        var digits = numberBase switch
        {
            NumeralSystem.Binary => width,
            NumeralSystem.Octal => (width + 2) / 3,
            NumeralSystem.Hexadecimal => width / 4,
            _ => width,
        };

        var radix = GetRadix(numberBase);
        var remaining = unsignedValue;
        var reversed = new StringBuilder();

        for (var index = 0; index < digits; index++)
        {
            var digit = (int)(remaining % radix);
            reversed.Append(Digits[digit]);
            remaining /= radix;
        }

        return Reverse(reversed);
    }

    private static string Reverse(StringBuilder reversed)
    {
        var characters = new char[reversed.Length];

        for (var i = 0; i < reversed.Length; i++)
        {
            characters[i] = reversed[reversed.Length - 1 - i];
        }

        return new string(characters);
    }
}

