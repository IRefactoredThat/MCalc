using Essentials.Calculator;

namespace Essentials.ErrorType;

/// <summary>
/// Represents a validation error. Occurs when a number couldn't be parsed
/// due to improper format.
/// </summary>
public record NumberFormatError() : Error("This number format isn't valid.");

/// <summary>
/// Represents a validation error. Occurs when there is no expression to evaluate.
/// </summary>
public record EmptyExpression() : Error("There's no expression to calculate.");

/// <summary>
/// Represents a validation error. Occurs when an expression ends with an
/// invalid symbol.
/// </summary>
public record InvalidExpressionEnd() : Error("The expression is incomplete.");

/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused <paramref name="Operator"/>.
/// </summary>
/// <param name="Operator">The operator that was misplaced or misused.</param>
public record InvalidBinaryOperatorUse(OperatorToken Operator) : Error(
    $"{Operator.Value} needs a number on both sides.");

/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused <paramref name="Operator"/>.
/// </summary>
/// <param name="Operator">The operator that was misplaced or misused.</param>
public record InvalidRightSideUnaryOperatorUse(OperatorToken Operator) : Error(
    $"{Operator} needs a number before it.");

/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused closed parenthesis.
/// </summary>
public record InvalidGroupingEndOperatorUse() : Error(
    "')' has no matching '('.");

/// <summary>
/// Represents a validation error. Occurs when open parentheses was directly
/// followed by closed parentheses.
/// </summary>
public record ExpressionContainsEmptyGrouping() : Error(
    "Parentheses need a value inside.");
