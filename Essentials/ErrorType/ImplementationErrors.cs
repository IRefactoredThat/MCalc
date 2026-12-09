namespace Essentials.ErrorType;

/// <summary>
/// Represents an implementation error.
/// Occurs when an expression was not evaluated.
/// </summary>
public record ExpressionNotEvaluated() : Error(
    "This expression couldn't be calculated.");
