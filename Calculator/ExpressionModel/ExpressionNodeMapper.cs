using Calculator.Operators;
using Essentials.Numerics;

namespace Calculator.ExpressionModel;

/// <summary>
/// Reuses structurally identical expression nodes.
/// </summary>
internal sealed class ExpressionNodeMapper
{
    private readonly Dictionary<Number, NumberNode> _numbers = [];
    private readonly Dictionary<(PrefixOperatorDefinition Definition, ExpressionNode Operand), PrefixNode> _prefixes = [];
    private readonly Dictionary<(PostfixOperatorDefinition Definition, ExpressionNode Operand), PostfixNode> _postfixes = [];
    private readonly Dictionary<(BinaryOperatorDefinition Definition, ExpressionNode Left, ExpressionNode Right), BinaryNode> _binaries = [];

    public NumberNode Number(Number value)
    {
        if (_numbers.TryGetValue(value, out var node))
        {
            return node;
        }

        node = new NumberNode(value);
        _numbers[value] = node;
        return node;
    }

    public PrefixNode Prefix(PrefixOperatorDefinition definition, ExpressionNode operand)
    {
        var key = (definition, operand);
        if (_prefixes.TryGetValue(key, out var node))
        {
            return node;
        }

        node = new PrefixNode(definition, operand);
        _prefixes[key] = node;
        return node;
    }

    public PostfixNode Postfix(PostfixOperatorDefinition definition, ExpressionNode operand)
    {
        var key = (definition, operand);
        if (_postfixes.TryGetValue(key, out var node))
        {
            return node;
        }

        node = new PostfixNode(definition, operand);
        _postfixes[key] = node;
        return node;
    }

    public BinaryNode Binary(BinaryOperatorDefinition definition, ExpressionNode left, ExpressionNode right)
    {
        var key = (definition, left, right);
        if (_binaries.TryGetValue(key, out var node))
        {
            return node;
        }

        node = new BinaryNode(definition, left, right);
        _binaries[key] = node;
        return node;
    }
}
