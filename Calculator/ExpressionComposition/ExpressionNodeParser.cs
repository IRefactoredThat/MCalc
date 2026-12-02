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
    private int _index;
    private Error? _error;

    private ExpressionNodeParser(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, ExpressionNodeMapper mapper)
    {
        _tokens = tokens;
        _info = info;
        _mapper = mapper;
    }

    public static Result<ExpressionNode> Parse(
        IReadOnlyList<IToken> tokens, NumberFormatInfo info, ExpressionNodeMapper mapper)
    {
        if (tokens.Count == 0 || tokens is [NumberToken])
        {
            return new EmptyExpression();
        }

        var parser = new ExpressionNodeParser(tokens, info, mapper);
        var node = parser.ParseExpression(0);

        if (parser._error is not null)
        {
            return parser._error;
        }

        if (node is null)
        {
            return parser.HasUnconsumedTokens() ? new ExpressionNotEvaluated() : new EmptyExpression();
        }

        if (!parser.HasUnconsumedTokens())
        {
            return node;
        }
        if (parser.Peek() is not ClosedBracketToken)
        {
            return new ExpressionNotEvaluated();
        }
        parser._index++;
        while (parser.Peek() is ClosedBracketToken)
        {
            parser._index++;
        }

        return parser._index == parser._tokens.Count ? node : new ExpressionNotEvaluated();

    }

    private ExpressionNode? ParseExpression(int minBindingPower)
    {
        var left = ParsePrefix();

        while (left is not null && _error is null)
        {
            if (TryParsePostfix(ref left))
            {
                continue;
            }

            if (TryParseBinaryOrImplicit(minBindingPower, ref left))
            {
                continue;
            }

            break;
        }

        return left;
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

    private bool TryParseBinaryOrImplicit(int minBindingPower, ref ExpressionNode left)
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
            var nextMinBindingPower = binary.IsRightAssociative ? binary.Precedence : binary.Precedence + 1;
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

            left = _mapper.Binary(binary, left, right);
            return true;
        }

        if (!CanStartOperand(Peek()!) || multiplication.Precedence < minBindingPower)
        {
            return false;
        }

        var rightOperand = ParseExpression(multiplication.Precedence + 1);
        if (_error is not null)
        {
            return false;
        }

        if (rightOperand is null)
        {
            _error = new InvalidExpressionEnd();
            return false;
        }

        left = _mapper.Binary(multiplication, left, rightOperand);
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
        if (Number.TryParse(token.Value,
                NumberStyles.AllowDecimalPoint | NumberStyles.AllowExponent |
                NumberStyles.AllowThousands | NumberStyles.AllowLeadingSign,
                _info, out var value))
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
