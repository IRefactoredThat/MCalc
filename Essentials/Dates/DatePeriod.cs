namespace Essentials.Dates;

/// <summary>
/// Represents a calendar distance between two dates. The amounts are never negative;
/// <paramref name="Operation"/> gives the direction of all of them.
/// </summary>
/// <param name="Years">The number of years.</param>
/// <param name="Months">The number of months.</param>
/// <param name="Weeks">The number of weeks.</param>
/// <param name="Days">The number of days.</param>
/// <param name="Hours">The number of hours.</param>
/// <param name="Minutes">The number of minutes.</param>
/// <param name="Operation">Whether the period is added to a date or subtracted from it.</param>
public readonly record struct DatePeriod(int Years, int Months, int Weeks, int Days,
    int Hours = 0, long Minutes = 0, PeriodOperation Operation = PeriodOperation.Add);
