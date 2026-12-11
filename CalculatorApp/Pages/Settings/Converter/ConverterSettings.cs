using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Settings.Converter;

public class ConverterSettings(IPreferences preferences) : INotifyPropertyChanged, IReload
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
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
        UseTwoComplement = preferences.Get(nameof(UseTwoComplement), true);
        UseRepeatingParentheses = preferences.Get(
            nameof(UseRepeatingParentheses), true);
    }
}
