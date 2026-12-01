using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionModel;

/// <summary>
/// Represents a numeric leaf of an expression tree.
/// </summary>
public sealed class NumberNode(Number value) : ExpressionNode
{
    /// <summary>
    /// The number represented by this node.
    /// </summary>
    public Number Value { get; } = value;

    /// <inheritdoc/>
    protected override Result<Number> EvaluateCore(EvaluationContext context) => Value.ToResult();
}
