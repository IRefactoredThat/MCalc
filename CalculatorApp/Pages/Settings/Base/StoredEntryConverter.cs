using System.Text.Json;
using System.Text.Json.Serialization;

namespace CalculatorApp.Pages.Settings.Base;

public sealed class StoredEntryConverter : JsonConverter<StoredEntry>
{
    /// <summary>
    /// The number that a backup file stores for the type of a value. Keep the order.
    /// </summary>
    private enum StoredValueType { String, Int, Bool, Long, Double, Float, DateTime, DateTimeOffset }

    private const string KeyProperty = "Key";
    private const string TypeProperty = "Type";
    private const string ValueProperty = "Value";

    public override StoredEntry Read(ref Utf8JsonReader reader, Type _, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        var root = document.RootElement;
        var key = root.GetProperty(KeyProperty).GetString()!;
        var type = (StoredValueType)root.GetProperty(TypeProperty).GetInt32();
        var element = root.GetProperty(ValueProperty);
        StoredValue value = type switch
        {
            StoredValueType.String => element.GetString()!,
            StoredValueType.Int => element.GetInt32(),
            StoredValueType.Bool => element.GetBoolean(),
            StoredValueType.Long => element.GetInt64(),
            StoredValueType.Double => element.GetDouble(),
            StoredValueType.Float => element.GetSingle(),
            StoredValueType.DateTime => element.GetDateTime(),
            StoredValueType.DateTimeOffset => element.GetDateTimeOffset(),
            _ => throw new JsonException("Unknown stored value type")
        };
        return new StoredEntry(key, value);
    }

    public override void Write(Utf8JsonWriter writer, StoredEntry entry, JsonSerializerOptions options)
    {
        writer.WriteStartObject();
        writer.WriteString(KeyProperty, entry.Key);
        writer.WriteNumber(TypeProperty, (int)GetValueType(entry.Value));
        writer.WritePropertyName(ValueProperty);
        switch (entry.Value)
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

    private static StoredValueType GetValueType(StoredValue value) => value switch
    {
        string => StoredValueType.String,
        int => StoredValueType.Int,
        bool => StoredValueType.Bool,
        long => StoredValueType.Long,
        double => StoredValueType.Double,
        float => StoredValueType.Float,
        DateTime => StoredValueType.DateTime,
        DateTimeOffset => StoredValueType.DateTimeOffset,
    };
}
