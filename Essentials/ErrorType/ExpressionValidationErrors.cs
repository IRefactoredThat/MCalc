using Essentials.Calculator;

namespace Essentials.ErrorType;

/// <summary>
/// Represents a validation error. Occurs when a number couldn't be parsed
/// due to improper format.
/// </summary>
public sealed record NumberFormatError : Error;

/// <summary>
/// Represents a validation error. Occurs when there is no expression to evaluate.
/// </summary>
public sealed record EmptyExpression : Error;

/// <summary>
/// Represents a validation error. Occurs when an expression ends with an
/// invalid symbol.
/// </summary>
public sealed record InvalidExpressionEnd : Error;

/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused <paramref name="Operator"/>.
/// </summary>
/// <param name="Operator">The operator that was misplaced or misused.</param>
public sealed record InvalidBinaryOperatorUse(OperatorToken Operator) : Error;

/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused <paramref name="Operator"/>.
/// </summary>
/// <param name="Operator">The operator that was misplaced or misused.</param>
public sealed record InvalidRightSideUnaryOperatorUse(OperatorToken Operator) : Error;

/// <summary>
/// Represents a validation error. Occurs when an expression had
/// misplaced or misused closed parenthesis.
/// </summary>
public sealed record InvalidGroupingEndOperatorUse : Error;

/// <summary>
/// Represents a validation error. Occurs when open parentheses was directly
/// followed by closed parentheses.
/// </summary>
public sealed record ExpressionContainsEmptyGrouping : Error;
