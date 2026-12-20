using Essentials.Calculator;

namespace Essentials.ErrorType;

/// <summary>
/// Represents a domain error. Occurs when taking the square root of a
/// negative number.
/// </summary>
public sealed record NegativeSquareRoot : Error;

/// <summary>
/// Represents a domain error. Occurs when taking a logarithm of zero or a
/// negative number.
/// </summary>
public sealed record LogarithmDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when raising zero to a negative power.
/// </summary>
public sealed record ZeroToNegativePower : Error;

/// <summary>
/// Represents a domain error. Occurs when raising a negative number to a
/// fractional power.
/// </summary>
public sealed record NegativeBaseWithFractionalPower : Error;

/// <summary>
/// Represents a domain error. Occurs when taking a factorial of a negative
/// or non-whole number.
/// </summary>
public sealed record FactorialDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when asin is applied to a value outside its domain.
/// </summary>
public sealed record AsinDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when acos is applied to a value outside its domain.
/// </summary>
public sealed record AcosDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when asec is applied to a value outside its domain.
/// </summary>
public sealed record AsecDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when acsc is applied to a value outside its domain.
/// </summary>
public sealed record AcscDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when coth is applied to a value outside its domain.
/// </summary>
public sealed record CothDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when csch is applied to a value outside its domain.
/// </summary>
public sealed record CschDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when acosh is applied to a value outside its domain.
/// </summary>
public sealed record AcoshDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when atanh is applied to a value outside its domain.
/// </summary>
public sealed record AtanhDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when acoth is applied to a value outside its domain.
/// </summary>
public sealed record AcothDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when asech is applied to a value outside its domain.
/// </summary>
public sealed record AsechDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when acsch is applied to a value outside its domain.
/// </summary>
public sealed record AcschDomainError : Error;

/// <summary>
/// Represents a domain error. Occurs when applying <paramref name="Operator"/>
/// at an angle where it is undefined.
/// </summary>
/// <param name="Operator">The trigonometric operator that was used.</param>
public sealed record UndefinedAtAngle(OperatorToken Operator) : Error;

/// <summary>
/// Represents a domain error. Occurs when a bitwise operation is applied to a
/// non-whole number.
/// </summary>
/// <param name="Operator">The bitwise operator that was used.</param>
public sealed record BitwiseDomainError(OperatorToken Operator) : Error;

/// <summary>
/// Represents a domain error. Occurs when a shift amount is invalid.
/// </summary>
/// <param name="Operator">The shift operator that was used.</param>
public sealed record ShiftDomainError(OperatorToken Operator) : Error;

/// <summary>
/// Represents a domain error. Occurs when a calculated date isn't between the
/// years 1 and 9999.
/// </summary>
public sealed record DateOutOfRange : Error;
