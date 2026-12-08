using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.SettingsPage.Backup;

namespace CalculatorApp.SettingsPage.Converter;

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

    public void Reload()
    {
        UseTwoComplement = preferences.Get(nameof(UseTwoComplement), true);
    }
}
