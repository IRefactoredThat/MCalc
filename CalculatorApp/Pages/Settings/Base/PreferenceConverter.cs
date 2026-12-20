using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalculatorApp.Pages.Settings.Base;

public sealed class PreferenceJsonConverter : JsonConverter<Preference>
{
    /// <summary>
    /// The number that a backup file stores for the type of a value. Keep the order.
    /// </summary>
    private enum PreferenceType { String, Int, Bool, Long, Double, Float, DateTime, DateTimeOffset }

    private const string TypeProperty = "Type";

    public override Preference Read(ref Utf8JsonReader reader, Type _, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        var key = root.GetProperty(nameof(Preference.Key)).GetString()!;
        var type = (PreferenceType)root.GetProperty(TypeProperty).GetInt32();
        var element = root.GetProperty(nameof(Preference.Value));
        PreferenceValue value = type switch
        {
            PreferenceType.String => element.GetString()!,
            PreferenceType.Int => element.GetInt32(),
            PreferenceType.Bool => element.GetBoolean(),
            PreferenceType.Long => element.GetInt64(),
            PreferenceType.Double => element.GetDouble(),
            PreferenceType.Float => element.GetSingle(),
            PreferenceType.DateTime => element.GetDateTime(),
            PreferenceType.DateTimeOffset => element.GetDateTimeOffset(),
            _ => throw new JsonException("Unknown preference type")
        };
        return new Preference(key, value);
    }

    public override void Write(Utf8JsonWriter writer, Preference preference, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString(nameof(Preference.Key), preference.Key);
        writer.WriteNumber(TypeProperty, (int)GetPreferenceType(preference.Value));
        writer.WritePropertyName(nameof(Preference.Value));
        switch (preference.Value)
        {
            case string text: writer.WriteStringValue(text); break;
            case int number: writer.WriteNumberValue(number); break;
            case bool flag: writer.WriteBooleanValue(flag); break;
            case long number: writer.WriteNumberValue(number); break;
            case double number: writer.WriteNumberValue(number); break;
            case float number: writer.WriteNumberValue(number); break;
            case DateTime date: writer.WriteStringValue(date); break;
            case DateTimeOffset date: writer.WriteStringValue(date); break;
        }
        writer.WriteEndObject();
    }

    private static PreferenceType GetPreferenceType(PreferenceValue value) => value switch
    {
        string => PreferenceType.String,
        int => PreferenceType.Int,
        bool => PreferenceType.Bool,
        long => PreferenceType.Long,
        double => PreferenceType.Double,
        float => PreferenceType.Float,
        DateTime => PreferenceType.DateTime,
        DateTimeOffset => PreferenceType.DateTimeOffset,
    };
}
