using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Settings.Backup;
using Essentials.Numerics;

namespace CalculatorApp.Pages.Settings.Converter;

public class ConverterSettings(IPreferences preferences) : INotifyPropertyChanged, IReload
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public const int MinDecimalPlaces = Number.MinPrecision;
    public const int MaxDecimalPlaces = Number.MaxPrecision;
    public const int DefaultDecimalPlaces = Number.DefaultPrecision;
    public const int DecimalPlacesStep = 1;

    public int DecimalPlaces
    {
        get;
        set
        {
            field = Math.Clamp(value, MinDecimalPlaces, MaxDecimalPlaces);
            preferences.Set(nameof(DecimalPlaces), field);
            OnPropertyChanged();
        }
    }

    public bool UseTwoComplement
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(UseTwoComplement), value);
            OnPropertyChanged();
        }
    }

    public bool UseRepeatingParentheses
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(UseRepeatingParentheses), value);
            OnPropertyChanged();
        }
    }

    public void Reload()
    {
        DecimalPlaces = preferences.Get(nameof(DecimalPlaces), DefaultDecimalPlaces);
        UseTwoComplement = preferences.Get(nameof(UseTwoComplement), true);
        UseRepeatingParentheses = preferences.Get(
            nameof(UseRepeatingParentheses), true);
    }
}
