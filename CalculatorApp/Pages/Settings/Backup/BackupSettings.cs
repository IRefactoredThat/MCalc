using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Settings.Base;

namespace CalculatorApp.Pages.Settings.Backup;

public record BackupFile(
    [property: JsonPropertyName("Preferences")] StoredEntry[]? Preferences,
    CustomGridViewModel? CustomGridViewModel,
    ObservableCollection<HistoryItem>? HistoryItems,
    ObservableCollection<HistoryItem>? ProgrammerHistoryItems);

[JsonSerializable(typeof(BackupFile))]
internal sealed partial class BackupFileJsonContext : JsonSerializerContext { }

public class BackupSettings(SettingsPreferences preferences) :
    INotifyPropertyChanged, IReload
{
    public SettingsPreferences Preferences { get; } = preferences;

    public const string BackupName = "mcalc.mcbak";
    public static readonly string BackupCachedPath =
        Path.Combine(FileSystem.CacheDirectory, BackupName);

    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public bool BackupPreferences
    {
        get;
        set
        {
            field = value;
            Preferences.Set(nameof(BackupPreferences), value);
            OnPropertyChanged();
        }
    }

    public bool BackupHistory
    {
        get;
        set
        {
            field = value;
            Preferences.Set(nameof(BackupHistory), value);
            OnPropertyChanged();
        }
    }

    public bool BackupCustomModel
    {
        get;
        set
        {
            field = value;
            Preferences.Set(nameof(BackupCustomModel), value);
            OnPropertyChanged();
        }
    }

    public void Reload()
    {
        BackupPreferences = Preferences.Get(nameof(BackupPreferences), true);
        BackupHistory = Preferences.Get(nameof(BackupHistory), true);
        BackupCustomModel = Preferences.Get(nameof(BackupCustomModel), true);
    }
}
