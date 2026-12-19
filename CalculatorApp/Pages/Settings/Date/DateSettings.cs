using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Settings.Backup;
using Essentials.Dates;

namespace CalculatorApp.Pages.Settings.Date;

public enum DateOrder { YearMonthDay, DayMonthYear, MonthDayYear }

public class DateSettings(IPreferences preferences) : INotifyPropertyChanged, IReload
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private const bool DefaultPadWithZeros = false;
    private const DateUnits DefaultAmountUnits = DateUnits.All;

    public DateOrder DateOrder
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(DateOrder), (int)value);
            OnPropertyChanged();
        }
    }

    public bool PadWithZeros
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(PadWithZeros), value);
            OnPropertyChanged();
        }
    }

    public DateUnits AmountUnits
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(AmountUnits), (int)value);
            OnPropertyChanged();
        }
    }

    public void Reload()
    {
        DateOrder = (DateOrder)preferences.Get(nameof(DateOrder), 0);
        PadWithZeros = preferences.Get(nameof(PadWithZeros), DefaultPadWithZeros);
        AmountUnits = (DateUnits)preferences.Get(nameof(AmountUnits), (int)DefaultAmountUnits);
    }
}
