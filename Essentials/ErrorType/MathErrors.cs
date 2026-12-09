using Essentials.Calculator;

namespace Essentials.ErrorType;

/// <summary>
/// Represents a math error. Occurs when applying <see cref="Operator"/> to operand
/// resulted in an overflow.
/// </summary>
/// <param name="Operator">The operator whose result was too large.</param>
public record NumberOverflow(OperatorToken Operator) : Error(
    $"The result of {Operator} is too large.");

/// <summary>
/// Represents a math error. Occurs when applying <see cref="Operator"/> to operand
/// was not possible because argument was invalid.
/// </summary>
/// <param name="Operator">The operator that received an invalid value.</param>
public record InvalidOperation(OperatorToken Operator) : Error(
    $"{Operator} doesn't accept that value.");

/// <summary>
/// Represents a math error. Occurs when trying to divide by zero.
/// </summary>
public record ZeroDivision() : Error("Division by zero isn't defined.");
