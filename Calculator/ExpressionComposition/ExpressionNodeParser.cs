using System.Globalization;
using Calculator.ExpressionModel;
using Calculator.Operators;
using Essentials.Calculator;
using Essentials.ErrorType;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionComposition;

/// <summary>
/// Parses tokens into an expression node tree.
/// </summary>
internal sealed class ExpressionNodeParser
{
    private readonly IReadOnlyList<IToken> _tokens;
    private readonly NumberFormatInfo _info;
    private readonly ExpressionNodeMapper _mapper;
    private readonly List<TopLevelStep> _steps;
    private readonly NumeralSystem _numeralSystem;
    private int _index;
    private Error? _error;

    private ExpressionNodeParser(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, ExpressionNodeMapper mapper,
        List<TopLevelStep> steps, NumeralSystem numeralSystem)
    {
        _tokens = tokens;
        _info = info;
        _mapper = mapper;
        _steps = steps;
        _numeralSystem = numeralSystem;
    }

    public static Result<ExpressionNode> Parse(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, ExpressionNodeMapper mapper,
        List<TopLevelStep> steps, NumeralSystem numeralSystem = NumeralSystem.Decimal)
    {
        if (tokens.Count == 0 || tokens is [NumberToken])
        {
            return new EmptyExpression();
        }

        var parser = new ExpressionNodeParser(tokens, info, mapper, steps, numeralSystem);
        var node = parser.ParseExpression(0, recordSteps: true);

        return parser.Complete(node);
    }

    public static Result<ExpressionNode> ResumeAfterStep(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, ExpressionNodeMapper mapper,
        TopLevelStep step, List<TopLevelStep> steps, NumeralSystem numeralSystem = NumeralSystem.Decimal)
    {
        var parser = new ExpressionNodeParser(tokens, info, mapper, steps, numeralSystem)
        {
            _index = step.RightStart
        };

        // Keep the boundary as a resume anchor even when the suffix fails.
        parser._steps.Add(step);

        var right = parser.ParseExpression(step.RightMinBindingPower);
        if (parser._error is not null)
        {
            return parser._error;
        }

        if (right is null)
        {
            return new InvalidExpressionEnd();
        }

        var combined = mapper.Binary(step.Operator, step.LeftBefore, right);

        return parser.Complete(parser.ParseContinuation(combined, 0, recordSteps: true));
    }

    private Result<ExpressionNode> Complete(ExpressionNode? node)
    {
        if (_error is not null)
        {
            return _error;
        }

        if (node is null)
        {
            return HasUnconsumedTokens() ? new ExpressionNotEvaluated() : new EmptyExpression();
        }

        if (!HasUnconsumedTokens())
        {
            return node;
        }

        if (Peek() is not ClosedBracketToken)
        {
            return new ExpressionNotEvaluated();
        }

        _index++;
        while (Peek() is ClosedBracketToken)
        {
            _index++;
        }

        return _index == _tokens.Count ? node : new ExpressionNotEvaluated();
    }

    private ExpressionNode? ParseExpression(int minBindingPower, bool recordSteps = false)
    {
        var left = ParsePrefix();

        return left is null ? null : ParseContinuation(left, minBindingPower, recordSteps);
    }

    private ExpressionNode? ParseContinuation(
        ExpressionNode left, int minBindingPower, bool recordSteps)
    {
        while (_error is null)
        {
            if (TryParsePostfix(ref left))
            {
                continue;
            }

            if (TryParseBinaryOrImplicit(minBindingPower, ref left, recordSteps))
            {
                continue;
            }

            break;
        }

        return _error is null ? left : null;
    }

    private ExpressionNode? ParsePrefix()
    {
        if (_error is not null)
        {
            return null;
        }

        var token = Peek();
        switch (token)
        {
            case null:
                _error = new InvalidExpressionEnd();
                return null;

            case NumberToken numberToken:
                _index++;
                return ParseNumber(numberToken);

            case PiToken:
                _index++;
                return _mapper.Number(Number.Pi);

            case EToken:
                _index++;
                return _mapper.Number(Number.E);

            case OpenBracketToken:
                return ParseGrouping();

            case ClosedBracketToken:
                _error = _index == 0 ?
                    new ExpressionNotEvaluated() : new InvalidGroupingEndOperatorUse();
                return null;

            case OperatorToken operatorToken when OperatorCatalog
                .PrefixByToken.TryGetValue(operatorToken, out var prefix):
                _index++;
                var operand = ParseExpression(prefix.BindingPower);
                if (_error is not null)
                {
                    return null;
                }

                if (operand is null)
                {
                    _error = new InvalidExpressionEnd();
                    return null;
                }

                return _mapper.Prefix(prefix, operand);

            case OperatorToken operatorToken when OperatorCatalog
                .BinaryByToken.ContainsKey(operatorToken):
                _error = new InvalidBinaryOperatorUse(operatorToken);
                return null;

            case OperatorToken operatorToken when OperatorCatalog
                .PostfixByToken.ContainsKey(operatorToken):
                _error = new InvalidRightSideUnaryOperatorUse(operatorToken);
                return null;

            default:
                _error = new InvalidExpressionEnd();
                return null;
        }
    }

    private bool TryParsePostfix(ref ExpressionNode left)
    {
        if (Peek() is not OperatorToken operatorToken)
        {
            return false;
        }

        if (!OperatorCatalog.PostfixByToken.TryGetValue(operatorToken, out var postfix))
        {
            return false;
        }

        _index++;
        left = _mapper.Postfix(postfix, left);
        return true;
    }

    private bool TryParseBinaryOrImplicit(
        int minBindingPower, ref ExpressionNode left, bool recordSteps)
    {
        var token = Peek();
        if (token is null)
        {
            return false;
        }

        var multiplication = OperatorCatalog.BinaryByToken[TimesToken.Instance];

        if (token is ClosedBracketToken)
        {
            var operandIndex = _index + 1;
            while (operandIndex < _tokens.Count && _tokens[operandIndex] is ClosedBracketToken)
            {
                operandIndex++;
            }

            if (operandIndex == _tokens.Count ||
                !CanStartOperand(_tokens[operandIndex]) ||
                _tokens[operandIndex] is OperatorToken nextOperator &&
                OperatorCatalog.BinaryByToken.ContainsKey(nextOperator) ||
                multiplication.Precedence < minBindingPower)
            {
                return false;
            }

            _index = operandIndex;
        }
        else if (token is OperatorToken operatorToken &&
                 OperatorCatalog.BinaryByToken.TryGetValue(operatorToken, out var binary))
        {
            if (binary.Precedence < minBindingPower)
            {
                return false;
            }

            _index++;
            var nextMinBindingPower = binary.IsRightAssociative
                ? binary.Precedence : binary.Precedence + 1;
            var rightStart = _index;
            var leftBefore = left;

            if (recordSteps)
            {
                _steps.Add(new TopLevelStep(
                    leftBefore, binary, rightStart, nextMinBindingPower, IsImplicit: false));
            }

            var right = ParseExpression(nextMinBindingPower);
            if (_error is not null)
            {
                return false;
            }

            if (right is null)
            {
                _error = new InvalidExpressionEnd();
                return false;
            }

            left = _mapper.Binary(binary, leftBefore, right);
            return true;
        }

        if (!CanStartOperand(Peek()!) || multiplication.Precedence < minBindingPower)
        {
            return false;
        }

        var rightMinBindingPower = multiplication.Precedence + 1;
        var implicitRightStart = _index;
        var implicitLeftBefore = left;

        if (recordSteps)
        {
            _steps.Add(new TopLevelStep(
                implicitLeftBefore, multiplication, implicitRightStart, rightMinBindingPower,
                IsImplicit: true));
        }

        var rightOperand = ParseExpression(rightMinBindingPower);
        if (_error is not null)
        {
            return false;
        }

        if (rightOperand is null)
        {
            _error = new InvalidExpressionEnd();
            return false;
        }

        left = _mapper.Binary(multiplication, implicitLeftBefore, rightOperand);
        return true;
    }

    private ExpressionNode? ParseGrouping()
    {
        _index++;

        if (Peek() is ClosedBracketToken)
        {
            _error = new ExpressionContainsEmptyGrouping();
            return null;
        }

        if (Peek() is null)
        {
            _error = new InvalidExpressionEnd();
            return null;
        }

        var inner = ParseExpression(0);
        if (_error is not null)
        {
            return null;
        }

        if (inner is null)
        {
            _error = new InvalidExpressionEnd();
            return null;
        }

        if (Peek() is ClosedBracketToken)
        {
            _index++;
        }
        // Missing closing bracket is accepted.

        return inner;
    }

    private NumberNode? ParseNumber(NumberToken token)
    {
        if (_numeralSystem == NumeralSystem.Decimal)
        {
            if (Number.TryParse(token.Value,
                    NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent |
                    NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign,
                    _info, out var value))
            {
                return _mapper.Number(value);
            }
        }
        else if (Number.TryParse(token.Value, _numeralSystem,
                     _info.NumberDecimalSeparator[0], out var value))
        {
            return _mapper.Number(value);
        }

        _error = new NumberFormatError();
        return null;
    }

    private static bool CanStartOperand(IToken token) => token switch
    {
        NumberToken or PiToken or EToken or OpenBracketToken => true,
        OperatorToken operatorToken => OperatorCatalog
            .PrefixByToken.ContainsKey(operatorToken),
        _ => false
    };

    private IToken? Peek() => _index < _tokens.Count ? _tokens[_index] : null;

    private bool HasUnconsumedTokens() => _index < _tokens.Count;
}
