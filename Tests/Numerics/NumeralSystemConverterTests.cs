using System.Numerics;
using Essentials.Numerics;

namespace Tests.Numerics;

[TestFixture]
public class NumeralSystemConverterTests
{
    // Converter display: two's complement and repeating groups unless turned off.
    private static string FormatRational(BigInteger numerator, BigInteger denominator,
        NumeralSystem targetBase, bool useTwosComplement = true,
        bool useRepeatingParentheses = true, char decimalSeparator = '.',
        char? thousandSeparator = null) =>
        NumeralSystemConverter.FormatRational(numerator, denominator, targetBase,
            useTwosComplement, useRepeatingParentheses, decimalSeparator, thousandSeparator);

    private static string Format(BigInteger value, NumeralSystem numberBase) =>
        FormatRational(value, BigInteger.One, numberBase);

    private static string FormatInput(string input, NumeralSystem sourceBase,
        NumeralSystem targetBase, bool useRepeatingParentheses = true) =>
        FormatParsedInput(input, sourceBase, targetBase, useTwosComplement: true,
            useRepeatingParentheses);

    private static string FormatInputSigned(string input, NumeralSystem sourceBase,
        NumeralSystem targetBase, bool useRepeatingParentheses = true) =>
        FormatParsedInput(input, sourceBase, targetBase, useTwosComplement: false,
            useRepeatingParentheses);

    private static string FormatParsedInput(string input, NumeralSystem sourceBase,
        NumeralSystem targetBase, bool useTwosComplement, bool useRepeatingParentheses)
    {
        NumeralSystemConverter.TryParseRational(input, sourceBase,
            out var numerator, out var denominator);

        return FormatRational(numerator, denominator, targetBase,
            useTwosComplement, useRepeatingParentheses);
    }

    [Test]
    public void FormatZeroReturnsZeroForEverySystem()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Format(
                BigInteger.Zero, NumeralSystem.Binary), Is.EqualTo("0"));
            Assert.That(Format(
                BigInteger.Zero, NumeralSystem.Octal), Is.EqualTo("0"));
            Assert.That(Format(
                BigInteger.Zero, NumeralSystem.Decimal), Is.EqualTo("0"));
            Assert.That(Format(
                BigInteger.Zero, NumeralSystem.Hexadecimal), Is.EqualTo("0"));
        }
    }

    [TestCase(255, NumeralSystem.Binary, "11111111")]
    [TestCase(255, NumeralSystem.Octal, "377")]
    [TestCase(255, NumeralSystem.Decimal, "255")]
    [TestCase(255, NumeralSystem.Hexadecimal, "FF")]
    [TestCase(-255, NumeralSystem.Decimal, "-255")]
    public void FormatReturnsExpectedDigits(int value,
        NumeralSystem numberBase, string expected)
    {
        Assert.That(Format(new BigInteger(value), numberBase),
            Is.EqualTo(expected));
    }

    [Test]
    public void FormatUsesTwosComplementForNegativeNonDecimalValues()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Format(new BigInteger(-1), NumeralSystem.Binary),
                Is.EqualTo("1111"));
            Assert.That(Format(new BigInteger(-1), NumeralSystem.Octal),
                Is.EqualTo("7"));
            Assert.That(Format(new BigInteger(-1), NumeralSystem.Hexadecimal),
                Is.EqualTo("F"));
            Assert.That(Format(new BigInteger(-255), NumeralSystem.Binary),
                Is.EqualTo("111100000001"));
            Assert.That(Format(new BigInteger(-255), NumeralSystem.Octal),
                Is.EqualTo("401"));
            Assert.That(Format(new BigInteger(-255), NumeralSystem.Hexadecimal),
                Is.EqualTo("F01"));
        }
    }

    [Test]
    public void FormatSupportsValuesLargerThanNativeIntegers()
    {
        var value = BigInteger.Pow(2, 100);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(Format(
                value, NumeralSystem.Hexadecimal),
                Is.EqualTo("10000000000000000000000000"));
            Assert.That(Format(
                value, NumeralSystem.Binary),
                Is.EqualTo("1" + new string('0', 100)));
        }
    }

    [TestCase(NumeralSystem.Binary, 2)]
    [TestCase(NumeralSystem.Octal, 8)]
    [TestCase(NumeralSystem.Decimal, 10)]
    [TestCase(NumeralSystem.Hexadecimal, 16)]
    public void GetRadixReturnsTheBaseOfTheSystem(
        NumeralSystem numberBase, int expected)
    {
        Assert.That(NumeralSystemConverter.GetRadix(numberBase), Is.EqualTo(expected));
    }

    [TestCase('0', NumeralSystem.Binary, true, 0)]
    [TestCase('1', NumeralSystem.Binary, true, 1)]
    [TestCase('2', NumeralSystem.Binary, false, -1)]
    [TestCase('7', NumeralSystem.Octal, true, 7)]
    [TestCase('8', NumeralSystem.Octal, false, -1)]
    [TestCase('9', NumeralSystem.Decimal, true, 9)]
    [TestCase('A', NumeralSystem.Decimal, false, -1)]
    [TestCase('A', NumeralSystem.Hexadecimal, true, 10)]
    [TestCase('f', NumeralSystem.Hexadecimal, true, 15)]
    [TestCase('G', NumeralSystem.Hexadecimal, false, -1)]
    public void TryGetDigitReadsOnlyDigitsSupportedByTheSystem(
        char character, NumeralSystem numberBase,
        bool expectedResult, int expectedDigit)
    {
        var result = NumeralSystemConverter.TryGetDigit(
            character, numberBase, out var digit);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.EqualTo(expectedResult));
            Assert.That(digit, Is.EqualTo(expectedDigit));
        }
    }

    [Test]
    public void FormatInputConvertsFractionalValuesBetweenBases()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FormatInput(
                "10.5", NumeralSystem.Decimal, NumeralSystem.Binary),
                Is.EqualTo("1010.1"));
            Assert.That(FormatInput(
                "A.8", NumeralSystem.Hexadecimal, NumeralSystem.Decimal),
                Is.EqualTo("10.5"));
            Assert.That(FormatInput(
                "-10.5", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                Is.EqualTo("-A.8"));
            Assert.That(FormatInput(
                "-0.5", NumeralSystem.Decimal, NumeralSystem.Binary),
                Is.EqualTo("-0.1"));
            Assert.That(FormatInput(
                "-0.5", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                Is.EqualTo("-0.8"));
        }
    }

    [Test]
    public void FormatInputRoundsFractionsLikeFormatRational() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatInput(
                    "10.5", NumeralSystem.Decimal, NumeralSystem.Binary),
                    Is.EqualTo("1010.1"));
                Assert.That(FormatInputSigned(
                    "-0.5", NumeralSystem.Decimal, NumeralSystem.Binary),
                    Is.EqualTo("-0.1"));
                Assert.That(FormatInput(
                    "62.999999", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                    Is.EqualTo("3F"));
                Assert.That(FormatInputSigned(
                    "-62.999999", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                    Is.EqualTo("-3F"));
                Assert.That(FormatInput(
                    "-255.0", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                    Is.EqualTo("F01"));
            }
        });

    [Test]
    public void FormatInputRoundsAtTheDecimalPrecisionForEveryBase() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                // Five decimal digits stay below the precision threshold, so no
                // target base may carry into the integer part.
                Assert.That(FormatInput(
                    "98.99", NumeralSystem.Decimal, NumeralSystem.Binary),
                    Does.StartWith("1100010."));
                Assert.That(FormatInput(
                    "98.99999", NumeralSystem.Decimal, NumeralSystem.Octal),
                    Does.StartWith("142."));
                Assert.That(FormatInput(
                    "98.99999", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                    Does.StartWith("62."));

                // Past the fifth decimal digit all bases round up to 99.
                Assert.That(FormatInput(
                    "98.9999999", NumeralSystem.Decimal, NumeralSystem.Binary),
                    Is.EqualTo("1100011"));
                Assert.That(FormatInput(
                    "98.9999999", NumeralSystem.Decimal, NumeralSystem.Octal),
                    Is.EqualTo("143"));
                Assert.That(FormatInput(
                    "98.9999999", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                    Is.EqualTo("63"));
            }
        });

    [Test]
    public void FormatRationalKeepsFractionDigitsWithinPrecision() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatInput(
                    "75.666", NumeralSystem.Decimal, NumeralSystem.Binary),
                    Is.EqualTo("1001011.10101"));
                Assert.That(FormatInput(
                    "75.666", NumeralSystem.Decimal, NumeralSystem.Octal),
                    Is.EqualTo("113.52477"));
                Assert.That(FormatInput(
                    "75.666", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                    Is.EqualTo("4B.A(A7EF9DB22D0E5604189374BC6)"));
                Assert.That(FormatInput(
                    "75.666", NumeralSystem.Decimal, NumeralSystem.Decimal),
                    Is.EqualTo("75.666"));
            }
        });

    [Test]
    public void FormatRationalTrimsTrailingZeroDigits() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(3),
                    NumeralSystem.Binary), Is.EqualTo("0.0101"));
                Assert.That(FormatRational(
                    new BigInteger(7), new BigInteger(9),
                    NumeralSystem.Binary), Is.EqualTo("0.11"));
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(9),
                    NumeralSystem.Octal), Is.EqualTo("0.0707"));
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(13),
                    NumeralSystem.Hexadecimal), Is.EqualTo("0.13B1"));
            }
        });

    [Test]
    public void FormatRationalShowsCyclesLongerThanPrecision() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(25),
                    NumeralSystem.Binary),
                    Is.EqualTo("0.(00001010001111010111)"));
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(25),
                    NumeralSystem.Octal),
                    Is.EqualTo("0.(02436560507534121727)"));
            }
        });

    [Test]
    public void FormatRationalShowsRepeatingFractionDigits() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(10),
                    NumeralSystem.Binary), Is.EqualTo("0.0(0011)"));
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(10),
                    NumeralSystem.Octal), Is.EqualTo("0.0(6314)"));
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(10),
                    NumeralSystem.Decimal), Is.EqualTo("0.1"));
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(10),
                    NumeralSystem.Hexadecimal), Is.EqualTo("0.1(9)"));
            }
        });

    [Test]
    public void FormatRationalCanDisableRepeatingParentheses() =>
        AtPrecision(5, () =>
        {
            var truncated = "0.1" +
                new string('9', Number.MaxPrecision - 1);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    BigInteger.One, new BigInteger(10),
                    NumeralSystem.Hexadecimal,
                    useRepeatingParentheses: false),
                    Is.EqualTo(truncated));
                Assert.That(FormatInput(
                    "0.1", NumeralSystem.Decimal, NumeralSystem.Hexadecimal,
                    useRepeatingParentheses: false),
                    Is.EqualTo(truncated));
            }
        });

    [Test]
    public void FormatInputRoundTripsRepeatingFractionNotation() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatInput(
                    "0.0(0011)", NumeralSystem.Binary, NumeralSystem.Decimal),
                    Is.EqualTo("0.1"));
                Assert.That(FormatInput(
                    "0.0(6314)", NumeralSystem.Octal, NumeralSystem.Decimal),
                    Is.EqualTo("0.1"));
                Assert.That(FormatInput(
                    "0.1(9)", NumeralSystem.Hexadecimal, NumeralSystem.Decimal),
                    Is.EqualTo("0.1"));
            }
        });

    [Test]
    public void TryParseRationalReadsRepeatingFractionNotation()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.0(0011)", NumeralSystem.Binary,
                out var binaryNumerator, out var binaryDenominator), Is.True);
            Assert.That(binaryNumerator, Is.EqualTo(new BigInteger(3)));
            Assert.That(binaryDenominator, Is.EqualTo(new BigInteger(30)));

            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.0(6314)", NumeralSystem.Octal,
                out var octalNumerator, out var octalDenominator), Is.True);
            Assert.That(octalNumerator, Is.EqualTo(new BigInteger(3276)));
            Assert.That(octalDenominator, Is.EqualTo(new BigInteger(32760)));

            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.1(9)", NumeralSystem.Hexadecimal,
                out var hexadecimalNumerator,
                out var hexadecimalDenominator), Is.True);
            Assert.That(hexadecimalNumerator, Is.EqualTo(new BigInteger(24)));
            Assert.That(hexadecimalDenominator, Is.EqualTo(new BigInteger(240)));
        }
    }

    [Test]
    public void TryParseRationalTreatsInvalidParenthesesAsLiteralCharacters()
    {
        using (Assert.EnterMultipleScope())
        {
            // Missing either parenthesis no longer marks a repeating cycle.
            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.0(0011", NumeralSystem.Binary,
                out var missingCloseNumerator, out var missingCloseDenominator),
                Is.True);
            Assert.That(missingCloseNumerator, Is.EqualTo(new BigInteger(3)));
            Assert.That(missingCloseDenominator, Is.EqualTo(new BigInteger(32)));

            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.00011)", NumeralSystem.Binary,
                out var missingOpenNumerator, out var missingOpenDenominator),
                Is.True);
            Assert.That(missingOpenNumerator, Is.EqualTo(new BigInteger(3)));
            Assert.That(missingOpenDenominator, Is.EqualTo(new BigInteger(32)));

            // Only one trailing group is treated as repeating notation.
            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.1(9)(9)", NumeralSystem.Hexadecimal,
                out var multipleNumerator, out var multipleDenominator), Is.True);
            Assert.That(multipleNumerator, Is.EqualTo(new BigInteger(409)));
            Assert.That(multipleDenominator, Is.EqualTo(new BigInteger(4096)));

            Assert.That(NumeralSystemConverter.TryParseRational(
                "0.(9)1", NumeralSystem.Hexadecimal,
                out var trailingNumerator, out var trailingDenominator), Is.True);
            Assert.That(trailingNumerator, Is.EqualTo(new BigInteger(145)));
            Assert.That(trailingDenominator, Is.EqualTo(new BigInteger(256)));
        }
    }

    [Test]
    public void FormatInputSignedKeepsSignForNegativeIntegers()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FormatInputSigned(
                "-255", NumeralSystem.Decimal, NumeralSystem.Binary),
                Is.EqualTo("-11111111"));
            Assert.That(FormatInputSigned(
                "-255", NumeralSystem.Decimal, NumeralSystem.Octal),
                Is.EqualTo("-377"));
            Assert.That(FormatInputSigned(
                "-255", NumeralSystem.Decimal, NumeralSystem.Hexadecimal),
                Is.EqualTo("-FF"));
            Assert.That(FormatInputSigned(
                "-255", NumeralSystem.Decimal, NumeralSystem.Decimal),
                Is.EqualTo("-255"));
        }
    }

    [Test]
    public void FormatInputSignedRoundTripsNegativeIntegersAcrossBases()
    {
        var hexadecimal = FormatInputSigned(
            "-255", NumeralSystem.Decimal, NumeralSystem.Hexadecimal);
        var binary = FormatInputSigned(
            hexadecimal, NumeralSystem.Hexadecimal, NumeralSystem.Binary);
        var restored = FormatInputSigned(
            binary, NumeralSystem.Binary, NumeralSystem.Decimal);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(hexadecimal, Is.EqualTo("-FF"));
            Assert.That(binary, Is.EqualTo("-11111111"));
            Assert.That(restored, Is.EqualTo("-255"));
        }
    }

    [Test]
    public void FormatRationalUsesConfiguredSeparators()
    {
        var numerator = new BigInteger(1234567);
        var denominator = new BigInteger(100);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(FormatRational(
                numerator, denominator, NumeralSystem.Decimal, true,
                decimalSeparator: '.', thousandSeparator: ','),
                Is.EqualTo("12,345.67"));
            Assert.That(FormatRational(
                numerator, denominator, NumeralSystem.Decimal, true,
                decimalSeparator: ',', thousandSeparator: '.'),
                Is.EqualTo("12.345,67"));
            Assert.That(FormatRational(
                numerator, denominator, NumeralSystem.Decimal, true,
                decimalSeparator: '.', thousandSeparator: ' '),
                Is.EqualTo("12 345.67"));
        }
    }

    [Test]
    public void FormatRationalGroupsNegativeIntegers()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(FormatRational(
                new BigInteger(-1234567), BigInteger.One,
                NumeralSystem.Decimal, true,
                decimalSeparator: '.', thousandSeparator: ','),
                Is.EqualTo("-1,234,567"));
            Assert.That(FormatRational(
                new BigInteger(-1234567), new BigInteger(100),
                NumeralSystem.Decimal, true,
                decimalSeparator: '.', thousandSeparator: ','),
                Is.EqualTo("-12,345.67"));
        }
    }

    [Test]
    public void FormatRationalWithoutSeparatorsKeepsCanonicalOutput()
    {
        Assert.That(FormatRational(
            new BigInteger(1234567), new BigInteger(100), NumeralSystem.Decimal),
            Is.EqualTo("12345.67"));
    }

    [Test]
    public void TryParseRationalReadsConfiguredSeparators()
    {
        var result = NumeralSystemConverter.TryParseRational(
            "12.345,67", NumeralSystem.Decimal, ',', '.',
            out var numerator, out var denominator);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.True);
            Assert.That(numerator, Is.EqualTo(new BigInteger(1234567)));
            Assert.That(denominator, Is.EqualTo(new BigInteger(100)));
        }
    }

    [Test]
    public void TryParseRationalReadsSpaceThousandSeparator()
    {
        var result = NumeralSystemConverter.TryParseRational(
            "1 234.5", NumeralSystem.Decimal, '.', ' ',
            out var numerator, out var denominator);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(result, Is.True);
            Assert.That(numerator, Is.EqualTo(new BigInteger(12345)));
            Assert.That(denominator, Is.EqualTo(new BigInteger(10)));
        }
    }

    private static void AtPrecision(int precision, Action action)
    {
        var previous = Number.Precision;

        try
        {
            Number.Precision = precision;
            action();
        }
        finally
        {
            Number.Precision = previous;
        }
    }

    [Test]
    public void FormatRationalRoundsResultsToTheConfiguredPrecision() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    new BigInteger(0x3EFFFFFF), new BigInteger(0x1000000),
                    NumeralSystem.Decimal), Is.EqualTo("63"));
                Assert.That(FormatRational(
                    new BigInteger(0x3EFFFFFF), new BigInteger(0x1000000),
                    NumeralSystem.Octal), Is.EqualTo("77"));
                Assert.That(FormatRational(
                    new BigInteger(0x3EFFFFFF), new BigInteger(0x1000000),
                    NumeralSystem.Binary), Is.EqualTo("111111"));
                Assert.That(FormatRational(
                    new BigInteger(0x3EFFFFFF), new BigInteger(0x1000000),
                    NumeralSystem.Hexadecimal), Is.EqualTo("3F"));
                Assert.That(FormatRational(
                    new BigInteger(62999999), new BigInteger(1000000),
                    NumeralSystem.Decimal), Is.EqualTo("63"));
                Assert.That(FormatRational(
                    new BigInteger(62999999), new BigInteger(1000000),
                    NumeralSystem.Hexadecimal), Is.EqualTo("3F"));
            }
        });

    [Test]
    public void FormatRationalRoundsHalfAwayFromZero() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    new BigInteger(1234565), new BigInteger(1000000),
                    NumeralSystem.Decimal), Is.EqualTo("1.23457"));
                Assert.That(FormatRational(
                    new BigInteger(-1234565), new BigInteger(1000000),
                    NumeralSystem.Decimal), Is.EqualTo("-1.23457"));
                Assert.That(FormatRational(
                    new BigInteger(1234564), new BigInteger(1000000),
                    NumeralSystem.Decimal), Is.EqualTo("1.23456"));
            }
        });

    [Test]
    public void FormatRationalCarriesRoundedFractionsIntoTheIntegerPart() =>
        AtPrecision(5, () =>
        {
            using (Assert.EnterMultipleScope())
            {
                Assert.That(FormatRational(
                    new BigInteger(9999999), new BigInteger(1000000),
                    NumeralSystem.Decimal), Is.EqualTo("10"));
                Assert.That(FormatRational(
                    new BigInteger(-9999999), new BigInteger(1000000),
                    NumeralSystem.Decimal), Is.EqualTo("-10"));
            }
        });
}
