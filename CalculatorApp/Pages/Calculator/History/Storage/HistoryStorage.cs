using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Calculator.History.Storage;

[JsonSerializable(typeof(HistoryItem))]
[JsonSerializable(typeof(ObservableCollection<HistoryItem>))]
internal sealed partial class HistoryJsonContext : JsonSerializerContext { }

public class HistoryStorage : IStorage<ObservableCollection<HistoryItem>>
{
    private static readonly HistoryJsonContext Context = HistoryJsonContext.Default;
    private static readonly string HistoryPath = Path.Combine(FileSystem.AppDataDirectory, "history.json");

    public ObservableCollection<HistoryItem> Get()
    {
        if (!File.Exists(HistoryPath))
        {
            return [];
        }

        try
        {
            using var stream = File.OpenRead(HistoryPath);
            return JsonSerializer.Deserialize(stream, Context.ObservableCollectionHistoryItem)!;
        }
        catch (JsonException)
        {
            File.Delete(HistoryPath);
            return [];
        }
    }

    public async Task SaveAsync(ObservableCollection<HistoryItem> items)
    {
        var json = JsonSerializer.Serialize(items,
            Context.ObservableCollectionHistoryItem);
        await File.WriteAllTextAsync(HistoryPath, json);
    }

    public void Save(ObservableCollection<HistoryItem> items)
    {
        var json = JsonSerializer.Serialize(items,
            Context.ObservableCollectionHistoryItem);
        File.WriteAllText(HistoryPath, json);
    }
}
