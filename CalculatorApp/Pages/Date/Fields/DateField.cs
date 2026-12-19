using CalculatorApp.Pages.Settings.Date;
using Essentials.Dates;

namespace CalculatorApp.Pages.Date.Fields;

public enum DateSection { Start, End, Period }

/// <summary>
/// A part of the date display that the keypad can type into.
/// </summary>
public enum DateField
{
    StartYear, StartMonth, StartDay, StartHour, StartMinute,
    EndYear, EndMonth, EndDay, EndHour, EndMinute,
    PeriodYears, PeriodMonths, PeriodWeeks, PeriodDays, PeriodHours, PeriodMinutes
}

public static class DateFieldExtensions
{
    private static readonly DateUnits[] DatePartUnits =
    [
        DateUnits.Years,
        DateUnits.Months,
        DateUnits.Days,
        DateUnits.Hours,
        DateUnits.Minutes,
    ];

    extension(DateField dateField)
    {
        public DateSection Section => dateField switch
        {
            < DateField.EndYear => DateSection.Start,
            < DateField.PeriodYears => DateSection.End,
            _ => DateSection.Period
        };

        public DateUnits Unit => dateField.Section is DateSection.Period
            ? (DateUnits)(1 << (dateField - DateField.PeriodYears))
            : DatePartUnits[(int)dateField % DatePartUnits.Length];

        public bool IsTime => dateField.Unit is DateUnits.Hours or DateUnits.Minutes;

        public int GetPosition(DateOrder dateOrder)
        {
            if (dateField.Section is DateSection.Period)
            {
                return dateField - DateField.PeriodYears;
            }

            return (dateField.Unit, dateOrder) switch
            {
                (DateUnits.Hours, _) => 3,
                (DateUnits.Minutes, _) => 4,
                (DateUnits.Years, DateOrder.YearMonthDay) => 0,
                (DateUnits.Years, _) => 2,
                (DateUnits.Months, DateOrder.MonthDayYear) => 0,
                (DateUnits.Months, _) => 1,
                (_, DateOrder.YearMonthDay) => 2,
                (_, DateOrder.DayMonthYear) => 0,
                _ => 1
            };
        }
    }
}
