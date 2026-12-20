using Calculator.Operators;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionModel;

/// <summary>
/// Represents a binary operator applied to two operands.
/// </summary>
public sealed class BinaryNode(
    BinaryOperatorDefinition definition, ExpressionNode left, ExpressionNode right) : ExpressionNode
{
    /// <summary>
    /// The operator applied by this node.
    /// </summary>
    public BinaryOperatorDefinition Definition { get; } = definition;

    /// <summary>
    /// The left operand.
    /// </summary>
    public ExpressionNode Left { get; } = left;

    /// <summary>
    /// The right operand.
    /// </summary>
    public ExpressionNode Right { get; } = right;

    /// <inheritdoc/>
    protected override Result<Number> EvaluateCore(EvaluationContext context)
    {
        var leftResult = Left.Evaluate(context);
        if (leftResult is not Number left)
        {
            return leftResult;
        }

        var rightResult = Right.Evaluate(context);
        if (rightResult is not Number right)
        {
            return rightResult;
        }

        return Definition.Apply(left, right);
    }
}
