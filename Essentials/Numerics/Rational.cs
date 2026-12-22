using System.Numerics;

namespace Essentials.Numerics;

/// <summary>
/// Represents an exact fraction, used where rounding to <see cref="Number.Precision"/>
/// has to wait until the value is shown.
/// </summary>
/// <remarks>
/// The fraction is not reduced, so equal values such as 1/2 and 2/4 are not equal records.
/// </remarks>
/// <param name="Numerator">The numerator of the value.</param>
/// <param name="Denominator">The denominator of the value.</param>
public readonly record struct Rational(BigInteger Numerator, BigInteger Denominator)
{
    /// <summary>
    /// The value 0, as 0/1.
    /// </summary>
    public static Rational Zero => new(BigInteger.Zero, BigInteger.One);
}
