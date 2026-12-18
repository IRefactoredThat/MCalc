using System.Text.Json;
using System.Windows.Input;
using CalculatorApp.Pages.Calculator;
using CalculatorApp.Pages.Programmer;
using CalculatorApp.Pages.Shared.History.Storage;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Keypad.Parts;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.PlatformShared.Services;
using CommunityToolkit.Maui.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace CalculatorApp.Pages.Settings.Backup;

public class BackupViewModel
{
    private readonly IReadOnlyList<IReload> _reloadableSettings;
    private readonly IUserMessageDisplayer _userMessageDisplayer;
    private readonly HistoryStorage _historyStorage;
    private readonly HistoryStorage _programmerHistoryStorage;
    private readonly CustomModelStorage _modelStorage;
    private readonly AppearanceSettings _appearanceSettings;
    private readonly BackupFileJsonContext _jsonContext;

    public BackupSettings BackupSettings { get; }

    public ICommand ToggleBackupPreferencesCommand { get; }
    private void ToggleBackupPreferences() =>
        BackupSettings.BackupPreferences = !BackupSettings.BackupPreferences;

    public ICommand ToggleBackupHistoryCommand { get; }
    private void ToggleBackupHistory() =>
        BackupSettings.BackupHistory = !BackupSettings.BackupHistory;

    public ICommand ToggleBackupCustomModelCommand { get; }
    private void ToggleBackupCustomModel() =>
        BackupSettings.BackupCustomModel = !BackupSettings.BackupCustomModel;

    public ICommand ImportCommand { get; }

    private async void Import()
    {
        try
        {
            var result = await FilePicker.PickAsync();
            if (result is null)
            {
                _userMessageDisplayer.ShowMessage("Backup not selected", null);
                return;
            }

            await using var stream = File.OpenRead(result.FullPath);
            var backup = await JsonSerializer.DeserializeAsync<BackupFile>(
                stream, _jsonContext.BackupFile);
            if (backup is null)
            {
                _userMessageDisplayer.ShowMessage("Backup not found", null);
                return;
            }

            ImportFrom(backup);
            _userMessageDisplayer.ShowMessage("Backup imported", null);
        }
        catch (JsonException)
        {
            _userMessageDisplayer.ShowMessage("Backup has invalid format", null);
        }
        catch (Exception)
        {
            _userMessageDisplayer.ShowMessage("Backup import failed", null);
        }
    }

    private void ImportFrom(BackupFile backup)
    {
        if (BackupSettings.BackupPreferences && backup.Preferences is { } preferences)
        {
            BackupSettings.Preferences.Save(preferences);
        }
        if (BackupSettings.BackupCustomModel && backup.CustomGridViewModel is { } customModel)
        {
            _modelStorage.Save(customModel);
        }
        if (BackupSettings.BackupHistory && backup.HistoryItems is { } historyItems)
        {
            _historyStorage.Save(historyItems);
        }
        if (BackupSettings.BackupHistory && backup.ProgrammerHistoryItems is { } programmerHistoryItems)
        {
            _programmerHistoryStorage.Save(programmerHistoryItems);
        }

        foreach (var service in _reloadableSettings)
        {
            service.Reload();
        }
    }

    public ICommand ExportCommand { get; }

    private async void Export()
    {
        try
        {
            if (BackupSettings.BackupPreferences)
            {
                _appearanceSettings.EnsureColorRolesLoaded();
            }

            var backupFile = new BackupFile(
                Preferences: BackupSettings.BackupPreferences ?
                    BackupSettings.Preferences.Get() : null,
                CustomGridViewModel: BackupSettings.BackupCustomModel ?
                    _modelStorage.Get() : null,
                HistoryItems: BackupSettings.BackupHistory ?
                    _historyStorage.Get() : null,
                ProgrammerHistoryItems: BackupSettings.BackupHistory ?
                    _programmerHistoryStorage.Get() : null
            );

            await using var stream = File.Create(BackupSettings.BackupCachedPath);
            await JsonSerializer.SerializeAsync(stream,
                backupFile, _jsonContext.BackupFile);
            stream.Position = 0;
            var result = await FileSaver.SaveAsync(BackupSettings.BackupName, stream);
            string message = result switch
            {
                { IsSuccessful: true } => "Backup exported",
                { Exception: OperationCanceledException } => "Backup location not selected",
                _ => "Backup export failed",
            };
            _userMessageDisplayer.ShowMessage(message, null);
        }
        catch (Exception)
        {
            _userMessageDisplayer.ShowMessage("Backup export failed", null);
        }
    }

    public BackupViewModel(IUserMessageDisplayer userMessageDisplayer,
        [FromKeyedServices(nameof(CalculatorPageViewModel))] HistoryStorage historyStorage,
        [FromKeyedServices(nameof(ProgrammerPageViewModel))] HistoryStorage programmerHistoryStorage,
        CustomModelStorage modelStorage,
        AppearanceSettings appearanceSettings,
        IReadOnlyList<IReload> reloadableSettings,
        BackupSettings backupSettings)
    {
        _userMessageDisplayer = userMessageDisplayer;
        _historyStorage = historyStorage;
        _programmerHistoryStorage = programmerHistoryStorage;
        _modelStorage = modelStorage;
        _appearanceSettings = appearanceSettings;
        _reloadableSettings = reloadableSettings;
        _jsonContext = new BackupFileJsonContext(new JsonSerializerOptions
        {
            Converters =
            {
                new GridPartJsonConverter(modelStorage.Pool),
            },
        });
        BackupSettings = backupSettings;

        ImportCommand = new Command(Import);
        ExportCommand = new Command(Export);
        ToggleBackupPreferencesCommand = new Command(ToggleBackupPreferences);
        ToggleBackupHistoryCommand = new Command(ToggleBackupHistory);
        ToggleBackupCustomModelCommand = new Command(ToggleBackupCustomModel);
    }
}
