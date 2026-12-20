using Essentials.Calculator;

namespace Essentials.ErrorType;

/// <summary>
/// Represents a math error. Occurs when applying <see cref="Operator"/> to operand
/// resulted in an overflow.
/// </summary>
/// <param name="Operator">The operator whose result was too large.</param>
public sealed record NumberOverflow(OperatorToken Operator) : Error;

/// <summary>
/// Represents a math error. Occurs when applying <see cref="Operator"/> to operand
/// was not possible because argument was invalid.
/// </summary>
/// <param name="Operator">The operator that received an invalid value.</param>
public sealed record InvalidOperation(OperatorToken Operator) : Error;

/// <summary>
/// Represents a math error. Occurs when trying to divide by zero.
/// </summary>
public sealed record ZeroDivision : Error;
