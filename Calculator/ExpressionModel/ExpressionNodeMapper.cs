using Calculator.Operators;
using Essentials.Numerics;

namespace Calculator.ExpressionModel;

/// <summary>
/// Reuses structurally identical expression nodes within a bounded window.
/// </summary>
internal sealed class ExpressionNodeMapper
{
    /// <summary>
    /// The default number of nodes kept for reuse before the table is reset.
    /// </summary>
    internal const int DefaultCapacity = 1_024;

    private readonly int _capacity;
    private readonly Dictionary<Number, NumberNode> _numbers = [];
    private readonly Dictionary<(PrefixOperatorDefinition Definition, ExpressionNode Operand), PrefixNode> _prefixes = [];
    private readonly Dictionary<(PostfixOperatorDefinition Definition, ExpressionNode Operand), PostfixNode> _postfixes = [];
    private readonly Dictionary<(BinaryOperatorDefinition Definition, ExpressionNode Left, ExpressionNode Right), BinaryNode> _binaries = [];

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionNodeMapper"/> class.
    /// </summary>
    /// <param name="capacity">
    /// The number of nodes kept for reuse before the table is reset.
    /// </param>
    public ExpressionNodeMapper(int capacity)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(capacity, 1);
        _capacity = capacity;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ExpressionNodeMapper"/> class with <see cref="DefaultCapacity"/>.
    /// </summary>
    public ExpressionNodeMapper() : this(DefaultCapacity) { }

    /// <summary>
    /// The number of nodes currently kept for reuse.
    /// </summary>
    internal int Count { get; private set; }

    public NumberNode Number(Number value)
    {
        if (_numbers.TryGetValue(value, out var node))
        {
            return node;
        }

        Reserve();
        node = new NumberNode(value);
        _numbers[value] = node;
        Count++;
        return node;
    }

    public PrefixNode Prefix(PrefixOperatorDefinition definition, ExpressionNode operand)
    {
        var key = (definition, operand);
        if (_prefixes.TryGetValue(key, out var node))
        {
            return node;
        }

        Reserve();
        node = new PrefixNode(definition, operand);
        _prefixes[key] = node;
        Count++;
        return node;
    }

    public PostfixNode Postfix(PostfixOperatorDefinition definition, ExpressionNode operand)
    {
        var key = (definition, operand);
        if (_postfixes.TryGetValue(key, out var node))
        {
            return node;
        }

        Reserve();
        node = new PostfixNode(definition, operand);
        _postfixes[key] = node;
        Count++;
        return node;
    }

    public BinaryNode Binary(BinaryOperatorDefinition definition, ExpressionNode left, ExpressionNode right)
    {
        var key = (definition, left, right);
        if (_binaries.TryGetValue(key, out var node))
        {
            return node;
        }

        Reserve();
        node = new BinaryNode(definition, left, right);
        _binaries[key] = node;
        Count++;
        return node;
    }

    /// <summary>
    /// Discards every node kept for reuse.
    /// </summary>
    /// <remarks>
    /// Nodes that are still part of a live tree keep their cached results.
    /// </remarks>
    public void Clear()
    {
        _numbers.Clear();
        _prefixes.Clear();
        _postfixes.Clear();
        _binaries.Clear();
        Count = 0;
    }

    private void Reserve()
    {
        if (Count < _capacity)
        {
            return;
        }

        // Wholesale reset keeps the memory bound deterministic. Nodes referenced by
        // the parser's live tree survive; only the reuse table is dropped.
        Clear();
    }
}
