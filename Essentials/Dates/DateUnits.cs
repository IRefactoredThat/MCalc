namespace Essentials.Dates;

/// <summary>
/// The units that a <see cref="DatePeriod"/> consists of, from the largest to the smallest.
/// </summary>
[Flags]
public enum DateUnits
{
    /// <summary>No unit.</summary>
    None = 0,

    /// <summary>Calendar years.</summary>
    Years = 1,

    /// <summary>Calendar months.</summary>
    Months = 2,

    /// <summary>Weeks of seven days.</summary>
    Weeks = 4,

    /// <summary>Days.</summary>
    Days = 8,

    /// <summary>Hours.</summary>
    Hours = 16,

    /// <summary>Minutes.</summary>
    Minutes = 32,

    /// <summary>The units of the time of day.</summary>
    Time = Hours | Minutes,

    /// <summary>Every unit.</summary>
    All = Years | Months | Weeks | Days | Time
}
