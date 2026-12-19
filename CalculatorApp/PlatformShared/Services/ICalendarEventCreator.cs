namespace CalculatorApp.PlatformShared.Services;


public interface ICalendarEventCreator
{
    void CreateEvent(DateTime startTime);
    void CreateAllDayEvent(DateOnly date);
}
