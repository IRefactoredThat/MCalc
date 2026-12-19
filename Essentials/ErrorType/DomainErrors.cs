using Essentials.Calculator;

namespace Essentials.ErrorType;

/// <summary>
/// Represents a domain error. Occurs when a value falls outside the domain
/// of a mathematical operation.
/// </summary>
public abstract record DomainError(string Message) : Error(Message);

/// <summary>
/// Represents a domain error. Occurs when taking the square root of a
/// negative number.
/// </summary>
public record NegativeSquareRoot() : DomainError(
    "Sqrt needs a non-negative number.");

/// <summary>
/// Represents a domain error. Occurs when taking a logarithm of zero or a
/// negative number.
/// </summary>
public record LogarithmDomainError() : DomainError(
    "Log needs a positive number.");

/// <summary>
/// Represents a domain error. Occurs when raising zero to a negative power.
/// </summary>
public record ZeroToNegativePower() : DomainError(
    "Pow can't raise zero to a negative number.");

/// <summary>
/// Represents a domain error. Occurs when raising a negative number to a
/// fractional power.
/// </summary>
public record NegativeBaseWithFractionalPower() : DomainError(
    "Pow can't raise a negative number to a fractional number.");

/// <summary>
/// Represents a domain error. Occurs when taking a factorial of a negative
/// or non-whole number.
/// </summary>
public record FactorialDomainError() : DomainError(
    "Factorial needs a non-negative whole number.");

/// <summary>
/// Represents a domain error. Occurs when applying <paramref name="Operator"/>
/// to a value outside its domain.
/// </summary>
/// <param name="Operator">The inverse trigonometric operator that was used.</param>
public record InverseTrigonometricDomainError(OperatorToken Operator) : DomainError(
    Operator switch
    {
        AsinToken or AcosToken =>
            $"{Operator} needs a value from -1 to 1.",
        AsecToken or AcscToken =>
            $"{Operator} needs a value up to -1 or from 1.",
        _ => $"{Operator} doesn't accept that value.",
    });

/// <summary>
/// Represents a domain error. Occurs when applying <paramref name="Operator"/>
/// to a value outside its domain.
/// </summary>
/// <param name="Operator">The hyperbolic operator that was used.</param>
public record HyperbolicDomainError(OperatorToken Operator) : DomainError(
    Operator switch
    {
        CothToken or CschToken => $"{Operator} isn't defined at zero.",
        AcoshToken => $"{Operator} needs a value of 1 or more.",
        AtanhToken => $"{Operator} needs a value between -1 and 1.",
        AcothToken =>
            $"{Operator} needs a value below -1 or above 1.",
        AsechToken =>
            $"{Operator} needs a value above 0 and up to 1.",
        AcschToken => $"{Operator} isn't defined at zero.",
        _ => $"{Operator} doesn't accept that value.",
    });

/// <summary>
/// Represents a domain error. Occurs when applying <paramref name="Operator"/>
/// at an angle where it is undefined.
/// </summary>
/// <param name="Operator">The trigonometric operator that was used.</param>
public record UndefinedAtAngle(OperatorToken Operator) : DomainError(
    Operator switch
    {
        TanToken or SecToken =>
            $"{Operator} isn't defined at odd multiples of 90° (π/2).",
        CotToken or CscToken =>
            $"{Operator} isn't defined at multiples of 180° (π).",
        _ => $"{Operator} isn't defined at that angle.",
    });

/// <summary>
/// Represents a domain error. Occurs when a bitwise operation is applied to a
/// non-whole number.
/// </summary>
/// <param name="Operator">The bitwise operator that was used.</param>
public record BitwiseDomainError(OperatorToken Operator) : DomainError(
    $"{Operator} needs a whole number.");

/// <summary>
/// Represents a domain error. Occurs when a shift amount is invalid.
/// </summary>
/// <param name="Operator">The shift operator that was used.</param>
public record ShiftDomainError(OperatorToken Operator) : DomainError(
    $"{Operator} needs a non-negative whole number shift amount.");

/// <summary>
/// Represents a domain error. Occurs when a calculated date isn't between the
/// years 1 and 9999.
/// </summary>
public record DateOutOfRange() : DomainError("Date is out of range.");
