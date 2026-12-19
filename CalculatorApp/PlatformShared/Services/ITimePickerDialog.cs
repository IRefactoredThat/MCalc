namespace CalculatorApp.PlatformShared.Services;

public interface ITimePickerDialog
{
    void ShowTimePicker(TimeOnly initialTime, Action<TimeOnly> onTimeSelected);
}
