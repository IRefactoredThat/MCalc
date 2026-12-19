using Essentials.Dates;
using Essentials.ResultType;

namespace Tests.Dates;

[TestFixture]
public class DateCalculatorTests
{
    private static DateTime? Add(string date, DatePeriod period)
    {
        DateTime? endDate = null;
        DateCalculator.Add(DateTime.Parse(date), period)
            .Switch(value => endDate = value, _ => { });

        return endDate;
    }

    [TestCase("2026-12-18", 0, 0, 90, PeriodOperation.Add, "2027-03-18")]
    [TestCase("2026-12-18", 0, 0, 90, PeriodOperation.Subtract, "2026-09-19")]
    [TestCase("2026-12-18", 1, 2, 3, PeriodOperation.Add, "2028-02-21")]
    [TestCase("2026-01-31", 0, 1, 0, PeriodOperation.Add, "2026-02-28")]
    [TestCase("2024-02-29", 1, 0, 0, PeriodOperation.Add, "2025-02-28")]
    [TestCase("2024-03-31", 0, 1, 1, PeriodOperation.Subtract, "2024-02-28")]
    public void PeriodIsAddedToDate(string date, int years, int months, int days,
        PeriodOperation operation, string expected) =>
        Assert.That(Add(date, new DatePeriod(years, months, days / 7, days % 7, Operation: operation)),
            Is.EqualTo(DateTime.Parse(expected)));

    [TestCase("9999-12-31", 0, 0, 1, PeriodOperation.Add)]
    [TestCase("9999-12-01", 0, 1, 0, PeriodOperation.Add)]
    [TestCase("0001-01-01", 0, 0, 1, PeriodOperation.Subtract)]
    [TestCase("2026-12-18", 9999, 9999, 99999, PeriodOperation.Add)]
    [TestCase("2026-12-18", 9999, 9999, 99999, PeriodOperation.Subtract)]
    public void DateOutsideTheCalendarIsAnError(string date, int years, int months,
        int days, PeriodOperation operation) =>
        Assert.That(Add(date, new DatePeriod(years, months, days / 7, days % 7, Operation: operation)), Is.Null);

    [TestCase("2026-12-18", "2026-12-18", 0, 0, 0, PeriodOperation.Add)]
    [TestCase("2026-12-18", "2027-12-18", 1, 0, 0, PeriodOperation.Add)]
    [TestCase("2026-12-18", "2027-12-17", 0, 11, 29, PeriodOperation.Add)]
    [TestCase("2026-12-18", "2025-11-17", 1, 1, 1, PeriodOperation.Subtract)]
    [TestCase("2026-01-31", "2026-02-28", 0, 1, 0, PeriodOperation.Add)]
    [TestCase("2024-02-28", "2024-03-01", 0, 0, 2, PeriodOperation.Add)]
    [TestCase("0001-01-01", "9999-12-31", 9998, 11, 30, PeriodOperation.Add)]
    [TestCase("9999-12-31", "0001-01-01", 9998, 11, 30, PeriodOperation.Subtract)]
    public void PeriodBetweenDatesIsFound(string startDate, string endDate, int years,
        int months, int days, PeriodOperation operation) =>
        Assert.That(DateCalculator.GetPeriod(DateTime.Parse(startDate), DateTime.Parse(endDate)),
            Is.EqualTo(new DatePeriod(years, months, days / 7, days % 7, Operation: operation)));

    [TestCase("2026-12-18 08:30:00", "2026-12-18 17:45:00", 0, 0, 9, 15, PeriodOperation.Add)]
    [TestCase("2026-12-18 22:00:00", "2026-12-19 01:00:00", 0, 0, 3, 0, PeriodOperation.Add)]
    [TestCase("2026-12-18 22:00:00", "2027-01-18 21:59:00", 0, 30, 23, 59, PeriodOperation.Add)]
    [TestCase("2026-12-18 08:00:00", "2026-11-17 07:00:00", 1, 1, 1, 0, PeriodOperation.Subtract)]
    public void PeriodIncludesTheTime(string startDate, string endDate, int months,
        int days, int hours, int minutes, PeriodOperation operation)
    {
        var period = new DatePeriod(0, months, days / 7, days % 7, hours, minutes, operation);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(DateCalculator.GetPeriod(DateTime.Parse(startDate), DateTime.Parse(endDate)),
                Is.EqualTo(period));
            Assert.That(Add(startDate, period), Is.EqualTo(DateTime.Parse(endDate)));
        }
    }

    [Test]
    public void WeeksAreAddedToTheDays() =>
        Assert.That(Add("2026-12-18", new DatePeriod(0, 0, Weeks: 2, Days: 3)),
            Is.EqualTo(DateTime.Parse("2027-01-04")));

    [Test]
    public void TimeLargerThanADayIsCarriedOver() =>
        Assert.That(Add("2026-12-18", new DatePeriod(0, 0, 0, 0, 25, 61)),
            Is.EqualTo(DateTime.Parse("2026-12-19 02:01:00")));

    [Test]
    public void StepOutsideTheCalendarStopsTheLaterOnes() =>
        Assert.That(Add("9999-12-31", new DatePeriod(0, 0, 0, Days: 1, Hours: 5)), Is.Null);

    [Test]
    public void LastMinuteOfTheCalendarCannotBePassed()
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(Add("9999-12-31", new DatePeriod(0, 0, 0, 0, 23, 59)), Is.Not.Null);
            Assert.That(Add("9999-12-31", new DatePeriod(0, 0, 0, 0, 24)), Is.Null);
        }
    }

    [TestCase("2024-01-15", "2026-03-20", DateUnits.Years, 2, 0, 0, 0, 0, 0)]
    [TestCase("2024-01-15", "2026-03-20", DateUnits.Months, 0, 26, 0, 0, 0, 0)]
    [TestCase("2024-01-15", "2026-03-20", DateUnits.Days, 0, 0, 0, 795, 0, 0)]
    [TestCase("2024-01-15", "2026-03-20", DateUnits.Years | DateUnits.Days, 2, 0, 0, 64, 0, 0)]
    [TestCase("2024-01-15", "2026-03-20", DateUnits.Weeks | DateUnits.Hours, 0, 0, 113, 0, 96, 0)]
    [TestCase("0001-01-01", "9999-12-31", DateUnits.Minutes, 0, 0, 0, 0, 0, 5258963520)]
    public void UnitLeftOutIsCountedInSmallerOnes(string startDate, string endDate,
        DateUnits units, int years, int months, int weeks, int days, int hours, long minutes) =>
        Assert.That(
            DateCalculator.GetPeriod(DateTime.Parse(startDate), DateTime.Parse(endDate), units),
            Is.EqualTo(new DatePeriod(years, months, weeks, days, hours, minutes)));

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void AddingThePeriodBetweenDatesReachesTheEndDate(int seed)
    {
        var random = new Random(seed);

        for (var i = 0; i < 10_000; i++)
        {
            var maxMinute = DateTime.MaxValue.Ticks / TimeSpan.TicksPerMinute;
            var startMinute = random.NextInt64(maxMinute);
            var endMinute = Math.Clamp(
                startMinute + random.Next(-3_000_000, 3_000_000), 0, maxMinute);
            var startDate = new DateTime(startMinute * TimeSpan.TicksPerMinute);
            var endDate = new DateTime(endMinute * TimeSpan.TicksPerMinute);
            var period = DateCalculator.GetPeriod(startDate, endDate);

            using (Assert.EnterMultipleScope())
            {
                Assert.That(period.Weeks, Is.InRange(0, 4), $"{startDate:O} to {endDate:O}");
                Assert.That(period.Days, Is.InRange(0, 6), $"{startDate:O} to {endDate:O}");
                Assert.That(Add(startDate.ToString("O"), period), Is.EqualTo(endDate));
            }
        }
    }
}
