using Calculator.Operators;
using Essentials.Numerics;
using Essentials.ResultType;

namespace Calculator.ExpressionModel;

/// <summary>
/// Represents a postfix operator applied to an operand.
/// </summary>
public sealed class PostfixNode(
    PostfixOperatorDefinition definition, ExpressionNode operand) : ExpressionNode
{
    /// <summary>
    /// The operator applied by this node.
    /// </summary>
    public PostfixOperatorDefinition Definition { get; } = definition;

    /// <summary>
    /// The operand the operator is applied to.
    /// </summary>
    public ExpressionNode Operand { get; } = operand;

    /// <inheritdoc/>
    protected override Result<Number> EvaluateCore(EvaluationContext context)
    {
        var operand = Operand.Evaluate(context);
        return operand is Number value ? Definition.Apply(value, context.Mode) : operand;
    }
}
