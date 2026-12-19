using Android.Content;
using Android.Provider;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Platforms.Android.Common;

public class CalendarEventCreator(IUserMessageDisplayer userMessageDisplayer) : ICalendarEventCreator
{
    public void CreateEvent(DateTime startTime) =>
        OpenCalendar(startTime - DateTime.UnixEpoch - TimeZoneInfo.Local.GetUtcOffset(startTime),
            isAllDay: false);

    // Android keeps the days of all-day events in UTC, whatever the time zone.
    public void CreateAllDayEvent(DateOnly date) =>
        OpenCalendar(date.ToDateTime(TimeOnly.MinValue) - DateTime.UnixEpoch, isAllDay: true);

    private void OpenCalendar(TimeSpan timeSinceEpoch, bool isAllDay)
    {
        var intent = new Intent(Intent.ActionInsert);
        intent.SetData(CalendarContract.Events.ContentUri);
        intent.PutExtra(CalendarContract.ExtraEventAllDay, isAllDay);
        intent.PutExtra(CalendarContract.ExtraEventBeginTime, (long)timeSinceEpoch.TotalMilliseconds);

        try
        {
            Platform.CurrentActivity?.StartActivity(intent);
        }
        catch (ActivityNotFoundException)
        {
            userMessageDisplayer.ShowMessage("No calendar app found", null);
        }
    }
}
