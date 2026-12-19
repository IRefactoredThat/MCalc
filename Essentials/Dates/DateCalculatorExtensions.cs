namespace Essentials.Dates;

/// <summary>
/// Moves dates and measures the time between them in the chosen units.
/// </summary>
internal static class DateCalculatorExtensions
{
    private static readonly int MinMonthIndex = DateTime.MinValue.MonthIndex;
    private static readonly int MaxMonthIndex = DateTime.MaxValue.MonthIndex;

    extension(DateTime date)
    {
        /// <summary>
        /// The number of months from the start of year 0 to the month of the date.
        /// </summary>
        public int MonthIndex => date.Year * DateCalculator.MonthsPerYear + date.Month - 1;

        /// <summary>
        /// Adds months. A day that the resulting month doesn't have becomes its last day.
        /// </summary>
        /// <param name="months">The number of months, negative to go back in time.</param>
        public DateTime? TryAddMonths(int months)
        {
            var monthIndex = date.MonthIndex + months;

            return monthIndex >= MinMonthIndex && monthIndex <= MaxMonthIndex
                ? date.AddMonths(months)
                : null;
        }

        /// <summary>
        /// Counts the complete months between the date and <paramref name="endDate"/>.
        /// </summary>
        /// <param name="endDate">The date to reach. It may be before the date.</param>
        /// <returns>The number of months, never negative.</returns>
        public int GetWholeMonths(DateTime endDate)
        {
            var monthCount = Math.Abs(endDate.MonthIndex - date.MonthIndex);
            var isLastMonthComplete = date.GetRemainingTime(endDate, monthCount) >= TimeSpan.Zero;

            return isLastMonthComplete ? monthCount : monthCount - 1;
        }

        /// <summary>
        /// Gets the time that is left to <paramref name="endDate"/> after moving
        /// <paramref name="months"/> towards it.
        /// </summary>
        /// <param name="endDate">The date to reach. It may be before the date.</param>
        /// <param name="months">The number of months to move, never negative.</param>
        /// <returns>The time left, negative when the months lead past the end date.</returns>
        public TimeSpan GetRemainingTime(DateTime endDate, int months)
        {
            var direction = endDate < date ? -1 : 1;

            return direction * (endDate - date.AddMonths(direction * months));
        }
    }

    extension(DateTime? date)
    {
        /// <summary>Adds days.</summary>
        /// <param name="days">The number of days, negative to go back in time.</param>
        public DateTime? TryAddDays(int days) => date.TryAdd(TimeSpan.FromDays(days));

        /// <summary>Adds hours.</summary>
        /// <param name="hours">The number of hours, negative to go back in time.</param>
        public DateTime? TryAddHours(int hours) => date.TryAdd(TimeSpan.FromHours(hours));

        /// <summary>Adds minutes.</summary>
        /// <param name="minutes">The number of minutes, negative to go back in time.</param>
        public DateTime? TryAddMinutes(long minutes) => date.TryAdd(TimeSpan.FromMinutes(minutes));

        private DateTime? TryAdd(TimeSpan offset) =>
            date is { } value &&
            offset >= DateTime.MinValue - value &&
            offset <= DateTime.MaxValue - value
                ? value + offset
                : null;
    }

    extension(DateUnits units)
    {
        /// <summary>
        /// Gets <paramref name="amount"/> when <paramref name="unit"/> is one of the units,
        /// and zero when it is left out.
        /// </summary>
        /// <param name="unit">The single unit of the amount.</param>
        /// <param name="amount">The amount to use.</param>
        public T AmountOrZero<T>(DateUnits unit, T amount) where T : struct =>
            units.HasFlag(unit) ? amount : default;
    }
}
