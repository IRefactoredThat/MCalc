using Essentials.Calculator;

namespace Essentials.ErrorType;
/// <summary>
/// Represents a validation error. Occurs when a number couldn't be parsed
/// due to improper format.
/// </summary>
public record NumberFormatError() : Error("Invalid number format.");
/// <summary>
/// Represents a validation error. Occurs when there is no expression to evaluate.
/// </summary>
public record EmptyExpression() : Error("No expression.");
/// <summary>
/// Represents a validation error. Occurs when an expression ends with an
/// invalid symbol.
/// </summary>
public record InvalidExpressionEnd() : Error("Invalid expression end.");
/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused <paramref name="Operator"/>.
/// </summary>
/// <param name="Operator">The operator that was misplaced or misused.</param>
public record InvalidBinaryOperatorUse(OperatorToken Operator) :
    Error($"Invalid use of {Operator.Value}.");
/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused <paramref name="Operator"/>.
/// </summary>
/// <param name="Operator">The operator that was misplaced or misused.</param>
public record InvalidRightSideUnaryOperatorUse(OperatorToken Operator) :
    Error($"Invalid use of {Operator.Value}.");
/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused closed parenthesis.
/// </summary>
public record InvalidGroupingEndOperatorUse() : Error("Invalid use of ).");
/// <summary>
/// Represents a validation error. Occurs when open parentheses was directly
/// followed by closed parentheses.
/// </summary>
public record ExpressionContainsEmptyGrouping() : Error("Empty pair ().");
