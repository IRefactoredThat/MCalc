using System.Buffers;
using System.Numerics;
using System.Text;

namespace Essentials.Numerics;

/// <summary>
/// Converts integer and fractional values between the supported numeral systems.
/// </summary>
public static class NumeralSystemConverter
{
    private const string Digits = "0123456789ABCDEF";

    /// <summary>
    /// Returns the base represented by <paramref name="numberBase"/>.
    /// </summary>
    public static int GetRadix(NumeralSystem numberBase) => (int)numberBase;

    /// <summary>
    /// Parses an input string into a rational value.
    /// </summary>
    public static bool TryParseRational(string input, NumeralSystem sourceBase,
        out Rational value) =>
        TryParseRational(input, sourceBase, '.', '\0', out value);

    /// <summary>
    /// Parses an input string with the specified display separators into a rational value.
    /// </summary>
    public static bool TryParseRational(string input, NumeralSystem sourceBase,
        char decimalSeparator, char thousandSeparator,
        out Rational value)
    {
        value = Rational.Zero;

        if (string.IsNullOrEmpty(input) || input == "-")
        {
            return true;
        }

        var normalizedInput = NormalizeSeparators(
            input, decimalSeparator, thousandSeparator);

        var isNegative = normalizedInput.StartsWith('-');
        var unsignedInput = isNegative
            ? normalizedInput.AsSpan(1)
            : normalizedInput.AsSpan();
        var separatorIndex = unsignedInput.IndexOf('.');

        var integerText = separatorIndex >= 0
            ? unsignedInput[..separatorIndex]
            : unsignedInput;
        var fractionText = separatorIndex >= 0
            ? unsignedInput[(separatorIndex + 1)..]
            : ReadOnlySpan<char>.Empty;

        var integerValue = ParseInteger(integerText, sourceBase);
        var numerator = isNegative ? -integerValue : integerValue;
        value = new Rational(numerator, BigInteger.One);

        if (fractionText.IsEmpty)
        {
            return true;
        }

        var sourceRadix = GetRadix(sourceBase);

        if (TryGetRepeatingParts(fractionText,
            out var prefixLength, out var cycleStart, out var cycleLength))
        {
            var (prefixValue, prefixCount) = ParseDigits(
                fractionText[..prefixLength], sourceBase);
            var (cycleValue, cycleCount) = ParseDigits(
                fractionText.Slice(cycleStart, cycleLength), sourceBase);

            if (cycleCount > 0)
            {
                var cycleBase = BigInteger.Pow(sourceRadix, cycleCount) - BigInteger.One;
                var prefixBase = BigInteger.Pow(sourceRadix, prefixCount);

                var cycleDenominator = prefixBase * cycleBase;
                value = new Rational(
                    numerator * cycleDenominator +
                    (isNegative ? -1 : 1) * (prefixValue * cycleBase + cycleValue),
                    cycleDenominator);

                return true;
            }
        }

        var (fractionValue, fractionCount) = ParseDigits(fractionText, sourceBase);
        var fractionDenominator = BigInteger.Pow(sourceRadix, fractionCount);

        value = new Rational(
            numerator * fractionDenominator + (isNegative ? -fractionValue : fractionValue),
            fractionDenominator);

        return true;
    }

    /// <summary>
    /// Formats a rational value for display in the converter. Two's complement and
    /// repeating groups in parentheses are converter display options: text written with
    /// them is not read back by <see cref="Number"/>. Expression numbers use
    /// <see cref="Number.ToString(NumeralSystem, char, char?, bool)"/> instead.
    /// </summary>
    /// <param name="value">The value to write.</param>
    /// <param name="targetBase">The numeral system to write the value in.</param>
    /// <param name="decimalPlaces">The most digits written after the decimal separator. A
    /// repeating group in parentheses is written in full.</param>
    /// <param name="useTwosComplement">Writes negative integers in two's complement.</param>
    /// <param name="useRepeatingParentheses">Writes a repeating fraction cycle in parentheses.</param>
    /// <param name="decimalSeparator">The character between the integer and the fraction.</param>
    /// <param name="thousandSeparator">The character between digit groups, or <c>null</c> for none.</param>
    public static string FormatRational(Rational value,
        NumeralSystem targetBase, int decimalPlaces, bool useTwosComplement,
        bool useRepeatingParentheses,
        char decimalSeparator, char? thousandSeparator)
    {
        var (numerator, denominator) = value;

        if (denominator.IsZero)
        {
            return "0";
        }

        if (denominator.Sign < 0)
        {
            numerator = -numerator;
            denominator = -denominator;
        }

        var isNegative = numerator.Sign < 0;
        var scaleFactor = BigIntegerExtensions.Pow10(decimalPlaces);
        var roundedMagnitude = (BigInteger.Abs(numerator) * scaleFactor)
            .DivideRounded(denominator);
        var integerPart = BigInteger.DivRem(
            roundedMagnitude, scaleFactor, out var fractionalPart);
        var signedInteger = isNegative ? -integerPart : integerPart;

        if (fractionalPart.IsZero)
        {
            var formattedInteger = useTwosComplement && targetBase is not NumeralSystem.Decimal &&
                signedInteger.Sign < 0
                ? FormatTwosComplement(signedInteger, targetBase)
                : FormatSignedMagnitude(signedInteger, targetBase);

            return ApplyGrouping(formattedInteger, thousandSeparator);
        }

        var formattedFraction = ConvertFractionRemainder(
            fractionalPart, scaleFactor, targetBase, decimalPlaces, useRepeatingParentheses);

        if (formattedFraction.Length == 0)
        {
            var formattedInteger = FormatSignedMagnitude(signedInteger, targetBase);

            return ApplyGrouping(formattedInteger, thousandSeparator);
        }

        var integerText = FormatSignedMagnitude(signedInteger, targetBase);
        var groupedInteger = ApplyGrouping(integerText, thousandSeparator);
        var signPrefix = isNegative && integerPart.IsZero ? "-" : string.Empty;

        return $"{signPrefix}{groupedInteger}{decimalSeparator}{formattedFraction}";
    }

    internal static string FormatExpressionNumber(Rational value,
        NumeralSystem targetBase, bool roundFraction,
        char decimalSeparator, char? thousandSeparator)
    {
        var (numerator, denominator) = value;
        var radix = GetRadix(targetBase);
        var fractionDigits = roundFraction
            ? Number.Precision
            : Math.Max(Number.Precision, GetExactFractionDigits(radix));
        var scaleFactor = BigInteger.Pow(radix, fractionDigits);
        var roundedMagnitude = (BigInteger.Abs(numerator) * scaleFactor)
            .DivideRounded(denominator);
        var integerPart = BigInteger.DivRem(
            roundedMagnitude, scaleFactor, out var fractionalPart);

        var signPrefix = numerator.Sign < 0 && !roundedMagnitude.IsZero ? "-" : string.Empty;
        var integerText = ApplyGrouping(
            FormatSignedMagnitude(integerPart, targetBase), thousandSeparator);

        if (fractionalPart.IsZero)
        {
            return $"{signPrefix}{integerText}";
        }

        var fractionText = FormatSignedMagnitude(fractionalPart, targetBase)
            .PadLeft(fractionDigits, '0')
            .TrimEnd('0');

        return $"{signPrefix}{integerText}{decimalSeparator}{fractionText}";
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

        if (!hasThousandSeparator)
        {
            return decimalSeparator == '.' || !input.Contains(decimalSeparator)
                ? input
                : input.Replace(decimalSeparator, '.');
        }

        var builder = new StringBuilder(input.Length);

        foreach (var character in input)
        {
            if (character == thousandSeparator)
            {
                continue;
            }

            builder.Append(character == decimalSeparator ? '.' : character);
        }

        return builder.ToString();
    }

    private static BigInteger ParseInteger(ReadOnlySpan<char> text,
        NumeralSystem numberBase)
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

    private static (BigInteger Value, int Count) ParseDigits(
        ReadOnlySpan<char> text, NumeralSystem numberBase)
    {
        var radix = GetRadix(numberBase);
        var value = BigInteger.Zero;
        var count = 0;

        foreach (var character in text)
        {
            if (!TryGetDigit(character, numberBase, out var digit))
            {
                continue;
            }

            value = value * radix + digit;
            count++;
        }

        return (value, count);
    }

    private static bool TryGetRepeatingParts(ReadOnlySpan<char> fractionText,
        out int prefixLength, out int cycleStart, out int cycleLength)
    {
        prefixLength = 0;
        cycleStart = 0;
        cycleLength = 0;

        var openIndex = fractionText.IndexOf('(');

        if (openIndex < 0 ||
            fractionText[(openIndex + 1)..].IndexOf('(') >= 0)
        {
            return false;
        }

        var closeIndex = fractionText.IndexOf(')');

        if (closeIndex != fractionText.Length - 1 ||
            closeIndex <= openIndex)
        {
            return false;
        }

        prefixLength = openIndex;
        cycleStart = openIndex + 1;
        cycleLength = closeIndex - openIndex - 1;

        return true;
    }

    private static string ConvertFractionRemainder(BigInteger numerator,
        BigInteger denominator, NumeralSystem targetBase, int decimalPlaces,
        bool useRepeatingParentheses)
    {
        if (numerator.IsZero)
        {
            return string.Empty;
        }

        return useRepeatingParentheses
            ? ConvertFractionRemainderWithCycles(
                numerator, denominator, targetBase, decimalPlaces)
            : ConvertFractionRemainderWithoutCycles(
                numerator, denominator, targetBase, decimalPlaces);
    }

    private static string ConvertFractionRemainderWithoutCycles(BigInteger numerator,
        BigInteger denominator, NumeralSystem targetBase, int decimalPlaces)
    {
        var targetRadix = GetRadix(targetBase);
        var digits = ArrayPool<char>.Shared.Rent(decimalPlaces);

        try
        {
            var digitCount = 0;
            var remaining = numerator;

            while (digitCount < decimalPlaces && !remaining.IsZero)
            {
                remaining *= targetRadix;
                var digit = BigInteger.DivRem(remaining, denominator, out remaining);
                digits[digitCount++] = Digits[(int)digit];
            }

            var length = digitCount;

            while (length > 0 && digits[length - 1] == '0')
            {
                length--;
            }

            return new string(digits, 0, length);
        }
        finally
        {
            ArrayPool<char>.Shared.Return(digits);
        }
    }

    private static int GetExactFractionDigits(int radix) =>
        (int)Math.Ceiling((Number.Precision * Math.Log2(10) + 1) / Math.Log2(radix));

    private static string ConvertFractionRemainderWithCycles(BigInteger numerator,
        BigInteger denominator, NumeralSystem targetBase, int decimalPlaces)
    {
        var targetRadix = GetRadix(targetBase);
        var digits = ArrayPool<char>.Shared.Rent(Number.MaxPrecision);
        var remainders = ArrayPool<BigInteger>.Shared.Rent(Number.MaxPrecision);

        try
        {
            var digitCount = 0;
            var remaining = numerator;

            while (!remaining.IsZero)
            {
                var cycleStart = FindCycleStart(remainders, digitCount, remaining);

                if (cycleStart >= 0)
                {
                    return FormatRepeatingFraction(digits, digitCount, cycleStart);
                }

                if (digitCount == Number.MaxPrecision)
                {
                    break;
                }

                remainders[digitCount] = remaining;
                remaining *= targetRadix;
                var digit = BigInteger.DivRem(remaining, denominator, out remaining);
                digits[digitCount++] = Digits[(int)digit];
            }

            // Keep only the configured decimal places, cycles are shown in full.
            var length = Math.Min(digitCount, decimalPlaces);

            while (length > 0 && digits[length - 1] == '0')
            {
                length--;
            }

            return new string(digits, 0, length);
        }
        finally
        {
            ArrayPool<char>.Shared.Return(digits);
            ArrayPool<BigInteger>.Shared.Return(remainders, clearArray: true);
        }
    }

    private static int FindCycleStart(BigInteger[] remainders, int digitCount,
        BigInteger remaining)
    {
        for (var index = 0; index < digitCount; index++)
        {
            if (remainders[index] == remaining)
            {
                return index;
            }
        }

        return -1;
    }

    private static string FormatRepeatingFraction(char[] digits,
        int digitCount, int cycleStart) =>
        string.Create(digitCount + 2,
            (Digits: digits, DigitCount: digitCount, CycleStart: cycleStart),
            static (span, state) =>
            {
                state.Digits.AsSpan(0, state.CycleStart).CopyTo(span);
                span[state.CycleStart] = '(';
                state.Digits.AsSpan(state.CycleStart,
                    state.DigitCount - state.CycleStart)
                    .CopyTo(span[(state.CycleStart + 1)..]);
                span[^1] = ')';
            });

    private static string ApplyGrouping(string value, char? thousandSeparator)
    {
        if (thousandSeparator is not { } separator)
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
                builder.Append(separator);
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
        var isNegative = value.Sign < 0;
        var reversed = new StringBuilder();

        while (!remaining.IsZero)
        {
            remaining = BigInteger.DivRem(remaining, radix, out var remainder);
            reversed.Append(Digits[(int)remainder]);
        }

        if (isNegative)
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

        var magnitude = BigInteger.Abs(value);
        var bitLength = (int)magnitude.GetBitLength();
        var isPowerOfTwo = (magnitude & (magnitude - BigInteger.One)).IsZero;
        var requiredWidth = isPowerOfTwo ? bitLength : bitLength + 1;
        var width = (requiredWidth + groupBits - 1) / groupBits * groupBits;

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
        var characters = new char[digits];

        for (var index = digits - 1; index >= 0; index--)
        {
            remaining = BigInteger.DivRem(remaining, radix, out var remainder);
            characters[index] = Digits[(int)remainder];
        }

        return new string(characters);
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
