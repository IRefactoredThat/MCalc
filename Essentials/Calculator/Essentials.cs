namespace Essentials.Calculator;

/// <summary>
/// Represents a way angle values are interpreted in trigonometric functions.
/// </summary>
public enum AngleMode
{
    /// <summary>
    /// Angle values are in radians.
    /// </summary>
    RAD,
    /// <summary>
    /// Angle values are in degrees.
    /// </summary>
    DEG
}

/// <summary>
/// Separates digits on each thousand in <see cref="NumberToken"/>.
/// </summary>
public enum ThousandSeparator
{
    /// <summary>
    /// No separator; integer digits are not grouped.
    /// </summary>
    None = 0,
    /// <summary>
    /// Comma between digits.
    /// </summary>
    Comma = ',',
    /// <summary>
    /// Period between digits.
    /// </summary>
    Period = '.',
    /// <summary>
    /// Space between digits.
    /// </summary>
    Space = ' '
}

/// <summary>
/// Separates integer and fractional digits.
/// </summary>
public enum DecimalSeparator
{
    /// <summary>
    /// Comma between digits.
    /// </summary>
    Comma = ',',
    /// <summary>
    /// Period between digits.
    /// </summary>
    Period = '.'
}
