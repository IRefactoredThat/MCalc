using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using CalculatorApp.Pages.Settings.Backup;

namespace CalculatorApp.Pages.Shared.History.Storage;

[JsonSerializable(typeof(HistoryItem))]
[JsonSerializable(typeof(ObservableCollection<HistoryItem>))]
internal sealed partial class HistoryJsonContext : JsonSerializerContext { }

public class HistoryStorage(string fileName) : IStorage<ObservableCollection<HistoryItem>>
{
    public const string CalculatorFileName = "history.json";
    public const string ProgrammerFileName = "programmer_history.json";

    private static readonly HistoryJsonContext Context = HistoryJsonContext.Default;
    private readonly string _historyPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

    public ObservableCollection<HistoryItem> Get()
    {
        if (!File.Exists(_historyPath))
        {
            return [];
        }

        try
        {
            using var stream = File.OpenRead(_historyPath);
            return JsonSerializer.Deserialize(stream, Context.ObservableCollectionHistoryItem)!;
        }
        catch (JsonException)
        {
            File.Delete(_historyPath);
            return [];
        }
    }

    public async Task SaveAsync(ObservableCollection<HistoryItem> items)
    {
        var json = JsonSerializer.Serialize(items,
            Context.ObservableCollectionHistoryItem);
        await File.WriteAllTextAsync(_historyPath, json);
    }

    public void Save(ObservableCollection<HistoryItem> items)
    {
        var json = JsonSerializer.Serialize(items,
            Context.ObservableCollectionHistoryItem);
        File.WriteAllText(_historyPath, json);
    }
}
