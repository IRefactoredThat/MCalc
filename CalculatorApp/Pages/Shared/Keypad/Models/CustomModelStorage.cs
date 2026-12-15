using System.Text.Json;
using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Keypad.Parts;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.Pages.Settings.Layout;

namespace CalculatorApp.Pages.Shared.Keypad.Models;

public class CustomModelStorage : IStorage<CustomGridViewModel>
{
    private static readonly string CustomModelPath = Path.Combine(
        FileSystem.AppDataDirectory, "custom_model.json");
    private readonly CustomGridViewModelJsonContext _context;

    public IBaseButtonViewModel[] Pool { get; }

    public CustomModelStorage(DecimalSeparatorButtonViewModel decimalSeparator)
    {
        Pool = LayoutExtensions.Create(decimalSeparator);
        _context = new CustomGridViewModelJsonContext(new JsonSerializerOptions
        {
            Converters = { new GridPartJsonConverter(Pool) },
        });
    }

    public CustomGridViewModel Get()
    {
        if (!File.Exists(CustomModelPath))
        {
            return new CustomGridViewModel();
        }

        try
        {
            var modelText = File.ReadAllText(CustomModelPath);
            return JsonSerializer.Deserialize<CustomGridViewModel>(
                modelText, _context.CustomGridViewModel) ?? new CustomGridViewModel();
        }
        catch (JsonException)
        {
            Delete();
            return new CustomGridViewModel();
        }
    }

    public async Task SaveAsync(CustomGridViewModel model)
    {
        var customModel = JsonSerializer.Serialize<CustomGridViewModel>(model,
            _context.CustomGridViewModel);
        await File.WriteAllTextAsync(CustomModelPath, customModel);
    }

    public void Save(CustomGridViewModel model)
    {
        var customModel = JsonSerializer.Serialize<CustomGridViewModel>(model,
            _context.CustomGridViewModel);
        File.WriteAllText(CustomModelPath, customModel);
    }

    public void Delete() => File.Delete(CustomModelPath);
}
