namespace CalculatorApp.PlatformShared.Services;

public interface IDatePickerDialog
{
    void ShowDatePicker(DateOnly initialDate, Action<DateOnly> onDateSelected);
}
