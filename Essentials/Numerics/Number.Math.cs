using System.Numerics;
using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.ResultType;

namespace Essentials.Numerics;

public readonly partial struct Number
{
    internal const int WorkingGuardDigits = 20;
    private const int PowerGuardDigits = 5;

    private static int WorkingScale => Precision + WorkingGuardDigits;

    private static int ResidueScale => Precision + WorkingGuardDigits / 2;

    private static Result<Number> FromArithmetic(BigInteger scaled, OperatorToken token) =>
        FromArithmetic(scaled, token, Precision);

    private static Result<Number> FromArithmetic(
        BigInteger scaled, OperatorToken token, int scale)
    {
        if (scaled.ExceedsWholeDigitLimit(scale))
        {
            return new NumberOverflow(token);
        }
        return FromScaled(scaled, scale);
    }

    public Result<Number> AddTo(Number other)
    {
        if (_scale == Precision && other._scale == Precision)
        {
            return FromArithmetic(_scaled + other._scaled, PlusToken.Instance);
        }

        var scale = Math.Min(WorkingScale, Math.Max(Precision, Math.Max(_scale, other._scale)));
        var result = ToScaled(scale) + other.ToScaled(scale);

        return FromArithmetic(result, PlusToken.Instance, scale);
    }

    public Result<Number> SubtractFrom(Number other)
    {
        if (_scale == Precision && other._scale == Precision)
        {
            return FromArithmetic(_scaled - other._scaled, MinusToken.Instance);
        }

        var scale = Math.Min(WorkingScale, Math.Max(Precision, Math.Max(_scale, other._scale)));
        var result = ToScaled(scale) - other.ToScaled(scale);

        return FromArithmetic(result, MinusToken.Instance, scale);
    }

    public Result<Number> MultiplyWith(Number other)
    {
        var scale = WorkingScale;

        var product = ToScaled(scale) * other.ToScaled(scale);

        return FromArithmetic(product.Rescale(scale * 2, scale), TimesToken.Instance, scale);
    }

    public Result<Number> DivideWith(Number other)
    {
        if (other.IsZero())
        {
            return new ZeroDivision();
        }

        var scale = WorkingScale;

        var dividend = ToScaled(scale) * BigIntegerExtensions.Pow10(scale);

        return FromArithmetic(
            dividend.DivideRounded(other.ToScaled(scale)), DivToken.Instance, scale);
    }

    public Result<Number> ModuloWith(Number other)
    {
        if (other.IsZero())
        {
            return new ZeroDivision();
        }

        if (_scale == Precision && other._scale == Precision)
        {
            return FromArithmetic(_scaled.FlooredRemainder(other._scaled), PercentToken.Instance);
        }

        var scale = Math.Min(WorkingScale, Math.Max(Precision, Math.Max(_scale, other._scale)));

        var remainder = ToScaled(scale)
            .FlooredRemainder(other.ToScaled(scale));

        return FromArithmetic(remainder, PercentToken.Instance, scale);
    }

    public Number Negate() => FromScaled(-_scaled, _scale);

    public Number Abs() => _scaled.Sign < 0 ? Negate() : this;

    public Result<Number> Ln()
    {
        if (CompareExactTo(Zero) <= 0)
        {
            return new LogarithmDomainError();
        }

        var scale = WorkingScale;

        return FromWorking(ToScaled(scale).Ln(scale), scale);
    }

    public Result<Number> Log()
    {
        if (CompareExactTo(Zero) <= 0)
        {
            return new LogarithmDomainError();
        }

        var scale = WorkingScale;
        var logarithm = ToScaled(scale).Ln(scale);
        var ln10 = BigIntegerExtensions.Ln10(scale);

        return FromWorking((logarithm * BigIntegerExtensions.Pow10(scale))
            .DivideRounded(ln10), scale);
    }

    public Result<Number> PowWith(Number other)
    {
        if (IsZero())
        {
            if (other.IsZero())
            {
                return One;
            }

            if (other.CompareExactTo(Zero) < 0)
            {
                return new ZeroToNegativePower();
            }

            return Zero;
        }

        if (other.IsInteger())
        {
            return PowInteger(other.ToBigInteger());
        }

        if (CompareExactTo(Zero) < 0)
        {
            return new NegativeBaseWithFractionalPower();
        }

        var scale = WorkingScale;
        var exponent = other.ToScaled(scale);
        var wholeDigits = ToScaled(scale).Ln(scale) * exponent /
            (BigIntegerExtensions.Ln10(scale) * BigIntegerExtensions.Pow10(scale));

        if (wholeDigits >= MaxWholeDigits)
        {
            throw new OverflowException();
        }

        if (wholeDigits < -scale - 1)
        {
            return Zero;
        }

        var powerScale = scale + PowerGuardDigits + Math.Max(0, (int)wholeDigits) +
            Math.Max(0, exponent.IntegerDigits() - scale);
        var product = (ToScaled(powerScale).Ln(powerScale) * other.ToScaled(powerScale))
            .DivideRounded(BigIntegerExtensions.Pow10(powerScale));

        return FromWorking(
            product.ExpSeries(powerScale).Rescale(powerScale, scale), scale);
    }

    public Number PowInteger(BigInteger exponent)
    {
        if (exponent.IsZero)
        {
            return One;
        }

        var magnitude = Abs();

        if (magnitude.CompareExactTo(One) == 0)
        {
            return CompareExactTo(Zero) < 0 && !exponent.IsEven ? NegativeOne : One;
        }

        var scale = WorkingScale;
        var wholeDigits = (double)exponent * magnitude.EstimateLog10();

        if (wholeDigits > MaxWholeDigits + 1)
        {
            throw new OverflowException();
        }

        if (wholeDigits < -scale - 1)
        {
            return Zero;
        }

        var remaining = BigInteger.Abs(exponent);

        var powerScale = scale + PowerGuardDigits + Math.Max(0, (int)wholeDigits) +
            (int)BigInteger.Log10(remaining);
        var scaleFactor = BigIntegerExtensions.Pow10(powerScale);
        var result = scaleFactor;
        var factor = ToScaled(powerScale);

        if (exponent.Sign < 0)
        {
            factor = (scaleFactor * scaleFactor).DivideRounded(factor);
        }

        while (true)
        {
            if (!remaining.IsEven)
            {
                result = (result * factor).DivideRounded(scaleFactor);
            }

            remaining >>= 1;

            if (remaining.IsZero)
            {
                break;
            }

            factor = (factor * factor).DivideRounded(scaleFactor);
        }

        result = result.Rescale(powerScale, scale);

        if (result.ExceedsWholeDigitLimit(scale))
        {
            throw new OverflowException();
        }

        return FromWorking(result, scale);
    }

    private double EstimateLog10()
    {
        var difference = _scaled - BigIntegerExtensions.Pow10(_scale);
        var logarithm = BigInteger.Log10(BigInteger.Abs(difference)) - _scale;

        if (logarithm > -5)
        {
            return BigInteger.Log10(_scaled) - _scale;
        }

        var ratio = difference.Sign * Math.Pow(10, logarithm);

        return (ratio - ratio * ratio / 2) / Math.Log(10);
    }

    public Result<Number> Sqrt()
    {
        if (CompareExactTo(Zero) < 0)
        {
            return new NegativeSquareRoot();
        }

        var scale = WorkingScale;

        return FromWorking(ToScaled(scale).Sqrt(scale), scale);
    }

    public Number Cbrt()
    {
        var scale = WorkingScale;
        return FromWorking(ToScaled(scale).RootN(3, scale), scale);
    }

    private static BigInteger DegreesToRadians(BigInteger scaledDegrees, int scale)
    {
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var fullCircle = 360 * scaleFactor;
        var halfCircle = 180 * scaleFactor;
        var reduced = scaledDegrees.FlooredRemainder(fullCircle);
        if (reduced > halfCircle)
        {
            reduced -= fullCircle;
        }

        return (reduced * BigIntegerExtensions.Pi(scale)).DivideRounded(halfCircle);
    }

    private static BigInteger RadiansToDegrees(BigInteger radians, int scale)
    {
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        return (radians * 180 * scaleFactor).DivideRounded(BigIntegerExtensions.Pi(scale));
    }

    private static bool TryQuadrantAngle(BigInteger scaledDegrees, int scale, out int quadrant)
    {
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var fullCircle = 360 * scaleFactor;
        var reduced = scaledDegrees.FlooredRemainder(fullCircle);
        var quadrantStep = 90 * scaleFactor;
        var rem = reduced.FlooredRemainder(quadrantStep);
        if (rem.IsZero)
        {
            quadrant = (int)(reduced / quadrantStep);
            return true;
        }

        quadrant = -1;
        return false;
    }

    public Number Sin(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);

        if (mode is AngleMode.DEG)
        {
            if (TryQuadrantAngle(value, scale, out var quadrant))
            {
                return quadrant switch
                {
                    1 => One,
                    3 => NegativeOne,
                    _ => Zero
                };
            }

            value = DegreesToRadians(value, scale);
        }

        return FromWorking(value.Sin(scale), scale);
    }

    public Number Cos(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);

        if (mode is AngleMode.DEG)
        {
            if (TryQuadrantAngle(value, scale, out var quadrant))
            {
                return quadrant switch
                {
                    0 => One,
                    2 => NegativeOne,
                    _ => Zero
                };
            }

            value = DegreesToRadians(value, scale);
        }

        return FromWorking(value.Cos(scale), scale);
    }

    private static Number FromAngleQuotient(BigInteger quotient, int scale)
    {
        if (BigInteger.Abs(quotient) > BigIntegerExtensions.Pow10(scale + ResidueScale))
        {
            throw new DivideByZeroException();
        }

        return FromWorking(quotient, scale);
    }

    public Number Tan(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);

        if (mode is AngleMode.DEG)
        {
            if (TryQuadrantAngle(value, scale, out var quadrant))
            {
                return quadrant switch
                {
                    0 or 2 => Zero,
                    _ => throw new DivideByZeroException()
                };
            }

            value = DegreesToRadians(value, scale);
        }

        return FromAngleQuotient(value.Tan(scale), scale);
    }

    public Result<Number> Asin(AngleMode mode = AngleMode.RAD)
    {
        if (CompareExactTo(NegativeOne) < 0 || CompareExactTo(One) > 0)
        {
            return new AsinDomainError();
        }

        var scale = WorkingScale;
        var value = ToScaled(scale);
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var root = (scaleFactor * scaleFactor - value * value)
            .DivideRounded(scaleFactor).Sqrt(scale);
        var angle = value.Atan2(root, scale);

        if (mode is AngleMode.DEG)
        {
            angle = RadiansToDegrees(angle, scale);
        }

        return FromWorking(angle, scale);
    }

    public Result<Number> Acos(AngleMode mode = AngleMode.RAD)
    {
        if (CompareExactTo(NegativeOne) < 0 || CompareExactTo(One) > 0)
        {
            return new AcosDomainError();
        }

        var scale = WorkingScale;
        var value = ToScaled(scale);
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var root = (scaleFactor * scaleFactor - value * value)
            .DivideRounded(scaleFactor).Sqrt(scale);
        var angle = root.Atan2(value, scale);

        if (mode is AngleMode.DEG)
        {
            angle = RadiansToDegrees(angle, scale);
        }

        return FromWorking(angle, scale);
    }

    public Number Atan(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var angle = ToScaled(scale).Atan(scale);

        if (mode is AngleMode.DEG)
        {
            angle = RadiansToDegrees(angle, scale);
        }

        return FromWorking(angle, scale);
    }

    private Number Atan2With(Number other, AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var angle = other.ToScaled(scale).Atan2(ToScaled(scale), scale);

        if (mode is AngleMode.DEG)
        {
            angle = RadiansToDegrees(angle, scale);
        }

        return FromWorking(angle, scale);
    }

    public Number Sinh()
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var exponential = BigInteger.Abs(value).Exp(scale);
        var inverse = (scaleFactor * scaleFactor).DivideRounded(exponential);
        var difference = value.Sign < 0
            ? inverse - exponential
            : exponential - inverse;

        return FromWorking(difference.DivideRounded(2), scale);
    }

    public Number Cosh()
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var exponential = BigInteger.Abs(value).Exp(scale);
        var inverse = (scaleFactor * scaleFactor).DivideRounded(exponential);
        var sum = exponential + inverse;

        return FromWorking(sum.DivideRounded(2), scale);
    }

    public Number Tanh()
    {
        var scale = WorkingScale;
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var value = 2 * ToScaled(scale);

        var limit = 3 * scale * scaleFactor;

        if (value > limit)
        {
            return One;
        }

        if (value < -limit)
        {
            return NegativeOne;
        }

        var exponential = value.Exp(scale);
        var numerator = exponential - scaleFactor;
        var denominator = exponential + scaleFactor;

        return FromWorking((numerator * scaleFactor).DivideRounded(denominator), scale);
    }

    public Number Asinh()
    {
        if (CompareExactTo(Zero) < 0)
        {
            return Negate().Asinh().Negate();
        }

        var scale = WorkingScale;
        var value = ToScaled(scale);
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var root = (value * value + scaleFactor * scaleFactor)
            .DivideRounded(scaleFactor).Sqrt(scale);
        var logarithm = (value + root).Ln(scale);

        return FromWorking(logarithm, scale);
    }

    public Result<Number> Acosh()
    {
        if (CompareExactTo(One) < 0)
        {
            return new AcoshDomainError();
        }

        var scale = WorkingScale;
        var value = ToScaled(scale);
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var root = (value * value - scaleFactor * scaleFactor)
            .DivideRounded(scaleFactor).Sqrt(scale);
        var logarithm = (value + root).Ln(scale);

        return FromWorking(logarithm, scale);
    }

    public Result<Number> Atanh()
    {
        if (CompareExactTo(NegativeOne) <= 0 || CompareExactTo(One) >= 0)
        {
            return new AtanhDomainError();
        }

        var scale = WorkingScale;

        return FromWorking(ToScaled(scale).Atanh(scale), scale);
    }

    public Number Cot(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);

        if (mode is AngleMode.DEG)
        {
            if (TryQuadrantAngle(value, scale, out var quadrant))
            {
                return quadrant switch
                {
                    1 or 3 => Zero,
                    _ => throw new DivideByZeroException()
                };
            }

            value = DegreesToRadians(value, scale);
        }

        return FromAngleQuotient(value.Cot(scale), scale);
    }

    public Number Sec(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);

        if (mode is AngleMode.DEG)
        {
            if (TryQuadrantAngle(value, scale, out var quadrant))
            {
                return quadrant switch
                {
                    0 => One,
                    2 => NegativeOne,
                    _ => throw new DivideByZeroException()
                };
            }

            value = DegreesToRadians(value, scale);
        }

        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var cosine = value.Cos(scale);

        return FromAngleQuotient(
            (scaleFactor * scaleFactor).DivideRounded(cosine), scale);
    }

    public Number Csc(AngleMode mode = AngleMode.RAD)
    {
        var scale = WorkingScale;
        var value = ToScaled(scale);

        if (mode is AngleMode.DEG)
        {
            if (TryQuadrantAngle(value, scale, out var quadrant))
            {
                return quadrant switch
                {
                    1 => One,
                    3 => NegativeOne,
                    _ => throw new DivideByZeroException()
                };
            }

            value = DegreesToRadians(value, scale);
        }

        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var sine = value.Sin(scale);

        return FromAngleQuotient(
            (scaleFactor * scaleFactor).DivideRounded(sine), scale);
    }

    public Number Acot(AngleMode mode = AngleMode.RAD) => Atan2With(One, mode);

    public Result<Number> Asec(AngleMode mode = AngleMode.RAD)
    {
        if (Abs().CompareExactTo(One) < 0)
        {
            return new AsecDomainError();
        }

        var scale = WorkingScale;
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var value = (scaleFactor * scaleFactor).DivideRounded(ToScaled(scale));
        var root = (scaleFactor * scaleFactor - value * value)
            .DivideRounded(scaleFactor).Sqrt(scale);
        var angle = root.Atan2(value, scale);

        if (mode is AngleMode.DEG)
        {
            angle = RadiansToDegrees(angle, scale);
        }

        return FromWorking(angle, scale);
    }

    public Result<Number> Acsc(AngleMode mode = AngleMode.RAD)
    {
        if (Abs().CompareExactTo(One) < 0)
        {
            return new AcscDomainError();
        }

        var scale = WorkingScale;
        var scaleFactor = BigIntegerExtensions.Pow10(scale);
        var value = (scaleFactor * scaleFactor).DivideRounded(ToScaled(scale));
        var root = (scaleFactor * scaleFactor - value * value)
            .DivideRounded(scaleFactor).Sqrt(scale);
        var angle = value.Atan2(root, scale);

        if (mode is AngleMode.DEG)
        {
            angle = RadiansToDegrees(angle, scale);
        }

        return FromWorking(angle, scale);
    }

    public Result<Number> Coth()
    {
        if (IsZero())
        {
            return new CothDomainError();
        }

        return One.DivideWith(Tanh());
    }

    public Result<Number> Sech() => One.DivideWith(Cosh());

    public Result<Number> Csch()
    {
        if (IsZero())
        {
            return new CschDomainError();
        }

        return One.DivideWith(Sinh());
    }

    public Result<Number> Acoth()
    {
        if (Abs().CompareExactTo(One) <= 0)
        {
            return new AcothDomainError();
        }

        var reciprocal = One.DivideWith(this);
        return reciprocal is Number value ? value.Atanh() : reciprocal;
    }

    public Result<Number> Asech()
    {
        if (CompareExactTo(Zero) <= 0 || CompareExactTo(One) > 0)
        {
            return new AsechDomainError();
        }

        var reciprocal = One.DivideWith(this);
        return reciprocal is Number value ? value.Acosh() : reciprocal;
    }

    public Result<Number> Acsch()
    {
        if (IsZero())
        {
            return new AcschDomainError();
        }

        var reciprocal = One.DivideWith(this);
        return reciprocal is Number value ? value.Asinh() : reciprocal;
    }

    public Result<Number> Factorial()
    {
        var count = ToBigInteger();

        if (!IsInteger() || count.Sign < 0)
        {
            return new FactorialDomainError();
        }

        if (count > FactorialBound)
        {
            return new NumberOverflow(ExclamationMarkToken.Instance);
        }

        var result = BigInteger.One;

        for (BigInteger i = 2; i <= count; i++)
        {
            result *= i;
        }

        return CreateUnsafe(result);
    }
}
