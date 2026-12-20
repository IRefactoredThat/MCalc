using System.Text.Json.Serialization;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Settings.Base;

public readonly union StoredValue(
    string, int, bool, long, double, float, DateTime, DateTimeOffset);

[JsonConverter(typeof(StoredEntryConverter))]
public readonly record struct StoredEntry(string Key, StoredValue Value);

public class SettingsPreferences() :
    IPreferences, IStorage<StoredEntry[]>
{
    private readonly Dictionary<string, StoredValue> _storage = [];
    private readonly IPreferences _preferences = Preferences.Default;

    public bool ContainsKey(string key, string? sharedName = null) =>
        _preferences.ContainsKey(key, sharedName);

    public void Remove(string key, string? sharedName = null)
    {
        _storage.Remove(key);
        _preferences.Remove(key, sharedName);
    }

    public void Clear(string? sharedName = null)
    {
        _storage.Clear();
        _preferences.Clear(sharedName);
    }

    public void Set<T>(string key, T value, string? sharedName = null)
    {
        if (value is null)
        {
            return;
        }

        SetValue(key, CreateValue(value), sharedName);
    }

    public T Get<T>(string key, T defaultValue, string? sharedName = null)
    {
        if (defaultValue is Enum)
        {
            var number = Get(key, Convert.ToInt32(defaultValue), sharedName);
            return (T)Enum.ToObject(defaultValue.GetType(), number);
        }

        if (defaultValue is Color defaultColor)
        {
            var argb = Get(key, defaultColor.ToInt(), sharedName);
            return (T)(object)Color.FromInt(argb);
        }

        var value = _preferences.Get(key, defaultValue, sharedName);
        if (value is null)
        {
            return defaultValue;
        }
        _storage[key] = CreateValue(value);
        return value;
    }

    public void IncludeInBackup<T>(string key, T defaultValue) => Get(key, defaultValue);

    public StoredEntry[] Get() =>
    [
        .. _storage.Select(entry => new StoredEntry(entry.Key, entry.Value))
    ];

    public void Save(StoredEntry[] item)
    {
        foreach (var (key, value) in item)
        {
            SetValue(key, value);
        }
    }

    public Task SaveAsync(StoredEntry[] item)
    {
        Save(item);
        return Task.CompletedTask;
    }

    private void SetValue(string key, StoredValue value, string? sharedName = null)
    {
        switch (value)
        {
            case string text: _preferences.Set(key, text, sharedName); break;
            case int number: _preferences.Set(key, number, sharedName); break;
            case bool flag: _preferences.Set(key, flag, sharedName); break;
            case long number: _preferences.Set(key, number, sharedName); break;
            case double number: _preferences.Set(key, number, sharedName); break;
            case float number: _preferences.Set(key, number, sharedName); break;
            case DateTime date: _preferences.Set(key, date, sharedName); break;
            case DateTimeOffset date: _preferences.Set(key, date, sharedName); break;
            case null: return;
        }

        _storage[key] = value;
    }

    private static StoredValue CreateValue(object value) => value switch
    {
        string text => text,
        int number => number,
        bool flag => flag,
        long number => number,
        double number => number,
        float number => number,
        DateTime date => date,
        DateTimeOffset date => date,
        Enum member => Convert.ToInt32(member),
        Color color => color.ToInt(),
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
}
