namespace Essentials.Dates;

/// <summary>
/// What a <see cref="DatePeriod"/> does to the date it is applied to.
/// </summary>
public enum PeriodOperation
{
    /// <summary>Moves the date forward in time.</summary>
    Add,

    /// <summary>Moves the date back in time.</summary>
    Subtract
}
