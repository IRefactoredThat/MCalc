using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.ResultType;

namespace Essentials.Numerics;

public readonly partial struct Number
{
    public Result<Number> BitwiseAnd(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic((ToBigInteger() & other.ToBigInteger()) * ScaleFactor, token);
    }

    public Result<Number> BitwiseOr(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic((ToBigInteger() | other.ToBigInteger()) * ScaleFactor, token);
    }

    public Result<Number> BitwiseXor(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic((ToBigInteger() ^ other.ToBigInteger()) * ScaleFactor, token);
    }

    public Result<Number> BitwiseNot(OperatorToken token)
    {
        if (!IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic(~ToBigInteger() * ScaleFactor, token);
    }

    public Result<Number> BitwiseNand(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic(~(ToBigInteger() & other.ToBigInteger()) * ScaleFactor, token);
    }

    public Result<Number> BitwiseNor(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic(~(ToBigInteger() | other.ToBigInteger()) * ScaleFactor, token);
    }

    public Result<Number> BitwiseXnor(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        return FromArithmetic(~(ToBigInteger() ^ other.ToBigInteger()) * ScaleFactor, token);
    }

    public Result<Number> ShiftLeft(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        var shift = other.ToBigInteger();
        var maxShift = MaxWholeDigits * 4;

        if (shift.Sign < 0 || shift > maxShift)
        {
            return new ShiftDomainError(token);
        }

        var value = ToBigInteger();
        if (value.IsZero)
        {
            return Zero;
        }

        var amount = (int)shift;
        return FromArithmetic((value << amount) * ScaleFactor, token);
    }

    public Result<Number> ShiftRight(Number other, OperatorToken token)
    {
        if (!IsInteger() || !other.IsInteger())
        {
            return new BitwiseDomainError(token);
        }

        var shift = other.ToBigInteger();
        const int maxShift = MaxWholeDigits * 4;

        if (shift.Sign < 0 || shift > maxShift)
        {
            return new ShiftDomainError(token);
        }

        var amount = (int)shift;
        return FromArithmetic((ToBigInteger() >> amount) * ScaleFactor, token);
    }
}
