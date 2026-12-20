using System.Text.Json.Serialization;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Settings.Base;

public readonly union PreferenceValue(
    string, int, bool, long, double, float, DateTime, DateTimeOffset);

[JsonConverter(typeof(PreferenceJsonConverter))]
public readonly record struct Preference(string Key, PreferenceValue Value);

public class SettingsPreferences() :
    IPreferences, IStorage<Preference[]>
{
    private readonly Dictionary<string, object> _entries = [];
    private readonly IPreferences _preferences = Preferences.Default;

    public bool ContainsKey(string key, string? sharedName = null) =>
        _preferences.ContainsKey(key, sharedName);

    public void Remove(string key, string? sharedName = null)
    {
        _entries.Remove(key);
        _preferences.Remove(key, sharedName);
    }

    public void Clear(string? sharedName = null)
    {
        _entries.Clear();
        _preferences.Clear(sharedName);
    }

    public void Set<T>(string key, T value, string? sharedName = null)
    {
        if (value is null)
        {
            return;
        }

        if (value is Enum)
        {
            Set(key, Convert.ToInt32(value), sharedName);
            return;
        }

        if (value is Color color)
        {
            Set(key, color.ToInt(), sharedName);
            return;
        }

        _entries[key] = value;
        _preferences.Set(key, value, sharedName);
    }

    public T Get<T>(string key, T defaultValue, string? sharedName = null)
    {
        if (defaultValue is Enum)
        {
            var number = Get(key, Convert.ToInt32(defaultValue), sharedName);
            return (T)Enum.ToObject(typeof(T), number);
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
        _entries[key] = value;
        return value;
    }

    public Preference[] Get() =>
    [
        .. _entries.Select(entry => new Preference(entry.Key, CreateValue(entry.Value)))
    ];

    public void Save(Preference[] item)
    {
        foreach (var (key, value) in item)
        {
            switch (value)
            {
                case string text: Set(key, text); break;
                case int number: Set(key, number); break;
                case bool flag: Set(key, flag); break;
                case long number: Set(key, number); break;
                case double number: Set(key, number); break;
                case float number: Set(key, number); break;
                case DateTime date: Set(key, date); break;
                case DateTimeOffset date: Set(key, date); break;
            }
        }
    }

    public Task SaveAsync(Preference[] item)
    {
        Save(item);
        return Task.CompletedTask;
    }

    private static PreferenceValue CreateValue(object value) => value switch
    {
        string text => text,
        int number => number,
        bool flag => flag,
        long number => number,
        double number => number,
        float number => number,
        DateTime date => date,
        DateTimeOffset date => date,
        _ => throw new ArgumentOutOfRangeException(nameof(value), value, null)
    };
}
