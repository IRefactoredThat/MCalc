using System.ComponentModel;
using System.Runtime.CompilerServices;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Settings.History;

public enum EntryOverflowBehavior { Overwrite, Keep }
public enum EntryDuplicationBehavior { Allow, Ignore, Move }

public class HistorySettings(IPreferences preferences) : INotifyPropertyChanged, IReload
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public bool HistoryEnabled
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(HistoryEnabled), value);
            OnPropertyChanged();
        }
    }

    public int MaxEntryCount
    {
        get;
        set
        {
            field = Math.Clamp(value, MinMaxEntryCount, MaxMaxEntryCount);
            preferences.Set(nameof(MaxEntryCount), field);
            OnPropertyChanged();
        }
    }

    public EntryOverflowBehavior OverflowBehavior
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(OverflowBehavior), value);
            OnPropertyChanged();
        }
    }

    public EntryDuplicationBehavior DuplicationBehavior
    {
        get;
        set
        {
            field = value;
            preferences.Set(nameof(DuplicationBehavior), value);
            OnPropertyChanged();
        }
    }

    public const int DefaultMaxEntryCount = 50, MinMaxEntryCount = 25,
        MaxMaxEntryCount = 100, EntryCountStep = 25;

    public void Reload()
    {
        HistoryEnabled = preferences.Get(nameof(HistoryEnabled), true);
        MaxEntryCount = preferences.Get(nameof(MaxEntryCount), DefaultMaxEntryCount);
        OverflowBehavior = preferences.Get(nameof(OverflowBehavior), EntryOverflowBehavior.Overwrite);
        DuplicationBehavior = preferences.Get(nameof(DuplicationBehavior), EntryDuplicationBehavior.Allow);
    }
}
