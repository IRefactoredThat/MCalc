using Calculator.ExpressionModel;
using Calculator.Operators;

namespace Calculator.ExpressionComposition;

/// <summary>
/// Represents a binary operator applied by the top-level Pratt loop.
/// </summary>
/// <param name="LeftBefore">The expression accumulated before the operator.</param>
/// <param name="Operator">The binary operator applied.</param>
/// <param name="RightStart">The token index where the right operand starts.</param>
/// <param name="RightMinBindingPower">The binding power used to parse the right operand.</param>
/// <param name="IsImplicit">Whether the operator is implicit.</param>
internal readonly record struct TopLevelStep(
    ExpressionNode LeftBefore,
    BinaryOperatorDefinition Operator,
    int RightStart,
    int RightMinBindingPower,
    bool IsImplicit);
