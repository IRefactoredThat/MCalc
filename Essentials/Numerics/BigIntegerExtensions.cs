using System.Numerics;
using System.Collections.Concurrent;

namespace Essentials.Numerics;

internal static class BigIntegerExtensions
{
    private const int CachedPowerCount =
        Number.MaxWholeDigits + Number.MaxPrecision + Number.WorkingGuardDigits + 1;
    private const int CachedConstantCount =
        Number.MaxWholeDigits + Number.MaxPrecision + Number.WorkingGuardDigits + 16;
    private const double Log2OfTen = 3.32192809488736234787;

    private static readonly ConcurrentDictionary<int, BigInteger> PowersOfTen = new();
    private static readonly ConcurrentDictionary<int, BigInteger> PiValues = new();
    private static readonly ConcurrentDictionary<int, BigInteger> Ln2Values = new();
    private static readonly ConcurrentDictionary<int, BigInteger> Ln10Values = new();

    public static BigInteger Pow10(int exponent)
    {
        return exponent switch
        {
            < 0 => throw new ArgumentOutOfRangeException(nameof(exponent)),
            >= CachedPowerCount => BigInteger.Pow(10, exponent),
            _ => PowersOfTen.GetOrAdd(exponent, static value => BigInteger.Pow(10, value))
        };
    }

    /// <summary>
    /// Returns the number of bits needed by any value with
    /// <see cref="Number.MaxWholeDigits"/> whole digits at <paramref name="scale"/>.
    /// </summary>
    public static long MaxBitsForScale(int scale) =>
        (long)Math.Ceiling((Number.MaxWholeDigits + scale) * Log2OfTen);

    internal static BigInteger Pi(int scale)
    {
        if (scale >= CachedConstantCount)
        {
            return BigInteger.Parse(Number.PiDigits.AsSpan(0, scale + 2))
                .Rescale(scale + 1, scale);
        }

        return PiValues.GetOrAdd(scale, static value =>
            BigInteger.Parse(Number.PiDigits.AsSpan(0, value + 2))
                .Rescale(value + 1, value));
    }

    private static BigInteger Ln2(int scale) =>
        Ln2Values.GetOrAdd(scale, static value =>
        {
            // ln 2 = 2 atanh(1/3)
            const int guard = 5;
            var workingScale = value + guard;
            var third = Pow10(workingScale).DivideRounded(3);

            return (2 * third.AtanhSeries(workingScale)).Rescale(workingScale, value);
        });

    internal static BigInteger Ln10(int scale)
    {
        if (scale >= CachedConstantCount)
        {
            return (10 * Pow10(scale)).Ln(scale);
        }

        return Ln10Values.GetOrAdd(scale, static value =>
            (10 * Pow10(value)).Ln(value));
    }

    extension(BigInteger scaled)
    {
        /// <summary>
        /// Approximates whether <paramref name="scaled"/> would have more than
        /// <see cref="Number.MaxWholeDigits"/> whole digits at <paramref name="scale"/>.
        /// </summary>
        /// <remarks>
        /// The bit length is only an approximation, so the exact power of ten is
        /// compared when the value is close to the boundary.
        /// </remarks>
        public bool ExceedsWholeDigitLimit(int scale)
        {
            if (scaled.IsZero)
            {
                return false;
            }

            var absolute = BigInteger.Abs(scaled);
            var bits = absolute.GetBitLength();
            var maxBits = MaxBitsForScale(scale);

            if (bits < maxBits)
            {
                return false;
            }

            if (bits > maxBits)
            {
                return true;
            }

            return absolute >= Pow10(Number.MaxWholeDigits + scale);
        }

        /// <summary>
        /// Raises e to <paramref name="scaled"/>, which is taken as exact. The result is
        /// accurate at <paramref name="scale"/> however large it is.
        /// </summary>
        public BigInteger Exp(int scale)
        {
            var wholeDigits = scaled / Ln10(scale);

            if (wholeDigits >= Number.MaxWholeDigits)
            {
                throw new OverflowException();
            }

            if (wholeDigits < -scale - 1)
            {
                return BigInteger.Zero;
            }

            const int guard = 5;
            var workingScale = scale + Math.Max(0, (int)wholeDigits) + guard;

            return scaled.Rescale(scale, workingScale)
                .ExpSeries(workingScale)
                .Rescale(workingScale, scale);
        }

        /// <summary>
        /// Raises e to <paramref name="scaled"/>. The error is relative to the result, so the
        /// caller adds the whole digits it expects to <paramref name="scale"/>.
        /// </summary>
        public BigInteger ExpSeries(int scale)
        {
            var scaleFactor = Pow10(scale);

            if (scaled.IsZero)
            {
                return scaleFactor;
            }

            if (scaled.Sign < 0)
            {
                return (scaleFactor * scaleFactor).DivideRounded((-scaled).ExpSeries(scale));
            }

            var ln2 = Ln2(scale);
            var exponent = scaled.DivideRounded(ln2);
            var remainder = scaled - exponent * ln2;

            var term = scaleFactor;
            var sum = scaleFactor;

            for (var n = 1; ; n++)
            {
                term = (term * remainder).DivideRounded(scaleFactor);
                term = term.DivideRounded(n);

                if (term.IsZero)
                {
                    break;
                }

                sum += term;

                if (n > scale * 2 + 100)
                {
                    break;
                }
            }

            return sum << (int)exponent;
        }

        public BigInteger Ln(int scale)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(scaled);

            var scaleFactor = Pow10(scale);

            if (scaled == scaleFactor)
            {
                return BigInteger.Zero;
            }

            var bits = scaled.GetBitLength() - scaleFactor.GetBitLength();
            var exponent = (int)bits;

            if (exponent > 1_000_000)
            {
                throw new OverflowException();
            }

            var mantissa = exponent >= 0
                ? scaled.DivideRounded(BigInteger.One << exponent)
                : scaled << -exponent;

            while (mantissa < scaleFactor)
            {
                mantissa *= 2;
                exponent--;

                if (exponent < -1_000_000)
                {
                    throw new OverflowException();
                }
            }

            while (mantissa >= scaleFactor * 2)
            {
                mantissa = mantissa.DivideRounded(2);
                exponent++;

                if (exponent > 1_000_000)
                {
                    throw new OverflowException();
                }
            }

            // Bringing the mantissa into [0.75, 1.5) shrinks the series argument
            // below 0.2, so the atanh series converges faster
            if (mantissa + mantissa > scaleFactor * 3)
            {
                mantissa = mantissa.DivideRounded(2);
                exponent++;
            }

            var z = ((mantissa - scaleFactor) * scaleFactor).DivideRounded(mantissa + scaleFactor);
            var logarithm = 2 * z.AtanhSeries(scale);

            return logarithm + exponent *
                Ln2(scale);
        }

        private BigInteger AtanhSeries(int scale)
        {
            var scaleFactor = Pow10(scale);
            var squared = (scaled * scaled).DivideRounded(scaleFactor);
            var term = scaled;
            var sum = scaled;

            for (var n = 1; ; n++)
            {
                term = (term * squared).DivideRounded(scaleFactor);

                if (term.IsZero)
                {
                    break;
                }

                var addition = term.DivideRounded(2 * n + 1);

                if (addition.IsZero)
                {
                    break;
                }

                sum += addition;

                if (n > scale * 2 + 100)
                {
                    break;
                }
            }

            return sum;
        }

        public BigInteger Sqrt(int scale)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(scaled);

            if (scaled.IsZero)
            {
                return BigInteger.Zero;
            }

            const int guard = 4;
            var workingScale = scale + 2 * guard;
            var working = scaled * Pow10(2 * guard);
            var root = (working * Pow10(workingScale)).IntegerSqrt();

            return root.Rescale(workingScale, scale);
        }

        private BigInteger IntegerSqrt()
        {
            ArgumentOutOfRangeException.ThrowIfNegative(scaled);

            if (scaled.IsZero)
            {
                return BigInteger.Zero;
            }

            var bits = (int)scaled.GetBitLength();
            var estimate = BigInteger.One << ((bits + 1) / 2);

            while (true)
            {
                var next = (estimate + scaled / estimate) >> 1;

                if (next >= estimate)
                {
                    return estimate;
                }

                estimate = next;
            }
        }

        public BigInteger RootN(int root, int scale)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(root);

            if (root == 1)
            {
                return scaled;
            }

            if (scaled < 0)
            {
                if (root % 2 == 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(scaled));
                }

                return -(-scaled).RootN(root, scale);
            }

            if (scaled.IsZero)
            {
                return BigInteger.Zero;
            }

            const int guard = 4;
            var workingScale = scale + 2 * guard;
            var working = scaled * Pow10(2 * guard);

            var value = working * BigInteger.Pow(Pow10(workingScale), root - 1);
            var rootValue = value.IntegerRoot(root);

            return rootValue.Rescale(workingScale, scale);
        }

        private BigInteger IntegerRoot(int root)
        {
            var bits = (int)scaled.GetBitLength();
            var estimate = BigInteger.One << ((bits + root - 1) / root);

            while (true)
            {
                var power = BigInteger.Pow(estimate, root - 1);
                var next = ((root - 1) * estimate + scaled / power) / root;

                if (next >= estimate)
                {
                    return estimate;
                }

                estimate = next;
            }
        }
    }

    private static (BigInteger Reduced, int Quadrant) ReduceAngle(
        BigInteger scaled, int scale)
    {
        var integerDigits = scaled.IntegerDigits() - scale;
        var reductionScale = scale + Math.Max(0, integerDigits) + 5;
        var pi = Pi(reductionScale);
        var twoPi = 2 * pi;
        var widened = scaled * Pow10(reductionScale - scale);
        var reduced = widened.FlooredRemainder(twoPi);

        if (reduced > pi)
        {
            reduced -= twoPi;
        }

        // Fold the angle into [-pi/4, pi/4] around the nearest quarter turn.
        // The trigonometric series then need roughly half as many terms.
        var quadrant = (int)((2 * reduced).DivideRounded(pi));
        reduced -= quadrant * (pi / 2);

        var normalizedQuadrant = ((quadrant % 4) + 4) % 4;
        return (reduced.Rescale(reductionScale, scale), normalizedQuadrant);
    }

    extension(BigInteger reduced)
    {
        private BigInteger SinSeries(int scale)
        {
            var scaleFactor = Pow10(scale);
            var squared = (reduced * reduced).DivideRounded(scaleFactor);
            var sineTerm = reduced;
            var sineSum = reduced;

            for (var n = 1; ; n++)
            {
                sineTerm = -(sineTerm * squared).DivideRounded(scaleFactor);
                sineTerm = sineTerm.DivideRounded(
                    2 * n * (2 * n + 1));

                if (sineTerm.IsZero)
                {
                    break;
                }

                sineSum += sineTerm;

                if (n > scale * 2 + 100)
                {
                    break;
                }
            }

            return sineSum;
        }

        private BigInteger CosSeries(int scale)
        {
            var scaleFactor = Pow10(scale);
            var squared = (reduced * reduced).DivideRounded(scaleFactor);
            var cosineTerm = scaleFactor;
            var cosineSum = scaleFactor;

            for (var n = 1; ; n++)
            {
                cosineTerm = -(cosineTerm * squared).DivideRounded(scaleFactor);
                cosineTerm = cosineTerm.DivideRounded(
                    (2 * n - 1) * 2 * n);

                if (cosineTerm.IsZero)
                {
                    break;
                }

                cosineSum += cosineTerm;

                if (n > scale * 2 + 100)
                {
                    break;
                }
            }

            return cosineSum;
        }

        public BigInteger Sin(int scale)
        {
            if (reduced.IsZero)
            {
                return BigInteger.Zero;
            }

            var (reduced1, quadrant) = ReduceAngle(reduced, scale);

            return quadrant switch
            {
                0 => reduced1.SinSeries(scale),
                1 => reduced1.CosSeries(scale),
                2 => -reduced1.SinSeries(scale),
                _ => -reduced1.CosSeries(scale)
            };
        }

        public BigInteger Cos(int scale)
        {
            if (reduced.IsZero)
            {
                return Pow10(scale);
            }

            var (reduced1, quadrant) = ReduceAngle(reduced, scale);

            return quadrant switch
            {
                0 => reduced1.CosSeries(scale),
                1 => -reduced1.SinSeries(scale),
                2 => -reduced1.CosSeries(scale),
                _ => reduced1.SinSeries(scale)
            };
        }

        private (BigInteger Sine, BigInteger Cosine) SinCos(int scale)
        {
            if (reduced.IsZero)
            {
                return (BigInteger.Zero, Pow10(scale));
            }

            var (reduced1, quadrant) = ReduceAngle(reduced, scale);
            var scaleFactor = Pow10(scale);
            var squared = (reduced1 * reduced1).DivideRounded(scaleFactor);
            var sineTerm = reduced1;
            var sineSum = reduced1;
            var cosineTerm = scaleFactor;
            var cosineSum = scaleFactor;

            for (var n = 1; ; n++)
            {
                sineTerm = -(sineTerm * squared).DivideRounded(scaleFactor);
                sineTerm = sineTerm.DivideRounded(
                    2 * n * (2 * n + 1));

                cosineTerm = -(cosineTerm * squared).DivideRounded(scaleFactor);
                cosineTerm = cosineTerm.DivideRounded(
                    (2 * n - 1) * 2 * n);

                if (sineTerm.IsZero && cosineTerm.IsZero)
                {
                    break;
                }

                sineSum += sineTerm;
                cosineSum += cosineTerm;

                if (n > scale * 2 + 100)
                {
                    break;
                }
            }

            return quadrant switch
            {
                0 => (sineSum, cosineSum),
                1 => (cosineSum, -sineSum),
                2 => (-sineSum, -cosineSum),
                _ => (-cosineSum, sineSum)
            };
        }

        public BigInteger Tan(int scale)
        {
            var scaleFactor = Pow10(scale);
            var (sine, cosine) = reduced.SinCos(scale);

            return (sine * scaleFactor).DivideRounded(cosine);
        }

        public BigInteger Cot(int scale)
        {
            var scaleFactor = Pow10(scale);
            var (sine, cosine) = reduced.SinCos(scale);

            return (cosine * scaleFactor).DivideRounded(sine);
        }

        public BigInteger Atan(int scale)
        {
            var scaleFactor = Pow10(scale);

            if (reduced.IsZero)
            {
                return BigInteger.Zero;
            }

            var negative = reduced < 0;
            var value = BigInteger.Abs(reduced);
            var reciprocal = value > scaleFactor;

            if (reciprocal)
            {
                value = (scaleFactor * scaleFactor).DivideRounded(value);
            }

            var doublings = 0;
            var reductionThreshold = scaleFactor / 16;

            while (value > reductionThreshold)
            {
                var square = scaleFactor + (value * value).DivideRounded(scaleFactor);
                var root = square.Sqrt(scale);
                value = (value * scaleFactor).DivideRounded(scaleFactor + root);
                doublings++;
            }

            var squared = (value * value).DivideRounded(scaleFactor);
            var term = value;
            var sum = value;

            for (var n = 1; ; n++)
            {
                term = -(term * squared).DivideRounded(scaleFactor);
                var addition = term.DivideRounded(2 * n + 1);

                if (addition.IsZero)
                {
                    break;
                }

                sum += addition;

                if (n > scale * 2 + 100)
                {
                    break;
                }
            }

            sum <<= doublings;

            if (reciprocal)
            {
                sum = Pi(scale) / 2 - sum;
            }

            return negative ? -sum : sum;
        }

        public BigInteger Atan2(BigInteger x, int scale)
        {
            if (x.IsZero)
            {
                if (reduced.IsZero)
                {
                    return BigInteger.Zero;
                }

                return reduced > 0 ?
                    Pi(scale) / 2 :
                    -Pi(scale) / 2;
            }

            var quotient = (reduced * Pow10(scale)).DivideRounded(x);
            var result = quotient.Atan(scale);

            if (x < 0)
            {
                result += reduced >= 0 ?
                    Pi(scale) :
                    -Pi(scale);
            }

            return result;
        }

        public BigInteger Atanh(int scale)
        {
            var scaleFactor = Pow10(scale);

            if (BigInteger.Abs(reduced) >= scaleFactor)
            {
                throw new ArgumentOutOfRangeException(nameof(reduced));
            }

            var ratio = ((scaleFactor + reduced) * scaleFactor).DivideRounded(scaleFactor - reduced);

            return ratio.Ln(scale) / 2;
        }

        public int IntegerDigits()
        {
            if (reduced.IsZero)
            {
                return 1;
            }

            var absolute = BigInteger.Abs(reduced);
            var estimate = (int)((absolute.GetBitLength() * 30_103) / 100_000) + 1;
            var power = Pow10(estimate - 1);

            while (absolute < power)
            {
                estimate--;
                power /= 10;
            }

            while (absolute >= power * 10)
            {
                estimate++;
                power *= 10;
            }

            return estimate;
        }

        public BigInteger Rescale(int fromScale, int toScale)
        {
            if (fromScale == toScale)
            {
                return reduced;
            }

            if (fromScale < toScale)
            {
                return reduced * Pow10(toScale - fromScale);
            }

            return reduced.DivideRounded(Pow10(fromScale - toScale));
        }

        public BigInteger DivideRounded(BigInteger denominator)
        {
            if (denominator == 0)
            {
                throw new DivideByZeroException();
            }

            var quotient = BigInteger.DivRem(reduced, denominator, out var remainder);

            if (remainder == 0)
            {
                return quotient;
            }

            var isNegative = (reduced < 0) != (denominator < 0);

            if (isNegative)
            {
                return quotient - (BigInteger.Abs(remainder) * 2 >= BigInteger.Abs(denominator)
                    ? BigInteger.One
                    : BigInteger.Zero);
            }

            return quotient + (BigInteger.Abs(remainder) * 2 >= BigInteger.Abs(denominator)
                ? BigInteger.One
                : BigInteger.Zero);
        }

        public BigInteger FlooredRemainder(BigInteger right)
        {
            var remainder = BigInteger.Remainder(reduced, right);

            return !remainder.IsZero && remainder.Sign != right.Sign ?
                remainder + right : remainder;
        }
    }
}
