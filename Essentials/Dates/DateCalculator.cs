using Essentials.ErrorType;
using Essentials.ResultType;

namespace Essentials.Dates;

/// <summary>
/// Calculator for calendar dates and the periods between them.
/// </summary>
public static class DateCalculator
{
    public const int MonthsPerYear = 12;
    private const int DaysPerWeek = 7;

    /// <summary>
    /// Moves <paramref name="date"/> by <paramref name="period"/>. Years and months are
    /// applied first, and a day that the resulting month doesn't have becomes its last day.
    /// </summary>
    /// <param name="date">The date and time to start from.</param>
    /// <param name="period">The period to move by.</param>
    /// <returns>
    /// The resulting date and time, or <see cref="DateOutOfRange"/> if it isn't between the
    /// years 1 and 9999.
    /// </returns>
    public static Result<DateTime> Add(DateTime date, DatePeriod period)
    {
        var direction = period.Operation is PeriodOperation.Subtract ? -1 : 1;
        var movedDate = date
            .TryAddMonths(direction * (period.Years * MonthsPerYear + period.Months))
            .TryAddDays(direction * (period.Weeks * DaysPerWeek + period.Days))
            .TryAddHours(direction * period.Hours)
            .TryAddMinutes(direction * period.Minutes);

        return movedDate is { } endDate ? endDate : new DateOutOfRange();
    }

    /// <summary>
    /// Finds the period that leads from <paramref name="startDate"/> to
    /// <paramref name="endDate"/>, with as much as possible in the larger units.
    /// </summary>
    /// <param name="startDate">The date and time to start from.</param>
    /// <param name="endDate">
    /// The date and time to reach. It may be before <paramref name="startDate"/>.
    /// </param>
    /// <param name="units">
    /// The units to use. The amount of a unit left out is counted in the smaller ones.
    /// </param>
    /// <returns>
    /// The period that <see cref="Add"/> needs to get from <paramref name="startDate"/> to
    /// <paramref name="endDate"/>, without fractions of the smallest of the
    /// <paramref name="units"/>.
    /// </returns>
    public static DatePeriod GetPeriod(DateTime startDate, DateTime endDate,
        DateUnits units = DateUnits.All)
    {
        var operation = endDate < startDate ? PeriodOperation.Subtract : PeriodOperation.Add;
        var monthCount = startDate.GetWholeMonths(endDate);
        var years = units.AmountOrZero(DateUnits.Years, monthCount / MonthsPerYear);
        var months = units.AmountOrZero(DateUnits.Months, monthCount - years * MonthsPerYear);
        var remainingTime = startDate.GetRemainingTime(endDate, years * MonthsPerYear + months);

        var weeks = units.AmountOrZero(DateUnits.Weeks, remainingTime.Days / DaysPerWeek);
        remainingTime -= TimeSpan.FromDays(weeks * DaysPerWeek);

        var days = units.AmountOrZero(DateUnits.Days, remainingTime.Days);
        remainingTime -= TimeSpan.FromDays(days);

        var hours = units.AmountOrZero(DateUnits.Hours, (int)remainingTime.TotalHours);
        remainingTime -= TimeSpan.FromHours(hours);

        var minutes = units.AmountOrZero(DateUnits.Minutes, remainingTime.Ticks / TimeSpan.TicksPerMinute);

        return new DatePeriod(years, months, weeks, days, hours, minutes, operation);
    }
}
