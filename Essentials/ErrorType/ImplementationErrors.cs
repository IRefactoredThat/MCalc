namespace Essentials.ErrorType;

/// <summary>
/// Represents an implementation error.
/// Occurs when an expression was not evaluated.
/// </summary>
public record ExpressionNotEvaluated() : Error("Expression was not successfully evaluated.");
