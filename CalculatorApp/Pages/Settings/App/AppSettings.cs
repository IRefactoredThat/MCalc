using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows.Input;
using Android.Runtime;
using CalculatorApp.PlatformShared.Services;
using CommunityToolkit.Maui.Core.Extensions;

namespace CalculatorApp.Pages.Settings.App;

using Shell = Microsoft.Maui.Controls.Shell;

public record CapturedException(DateTimeOffset Time, string Message, string StackTrace)
{
    public static CapturedException From(Exception exception) =>
        new(
            Time: DateTimeOffset.Now,
            Message: exception.Message,
            StackTrace: exception.StackTrace ?? string.Empty
        );
}

[JsonSerializable(typeof(CapturedException))]
internal sealed partial class AppSettingsJsonContext : JsonSerializerContext { }

public class AppSettings
{
    private const string ExceptionMessage = "Exception occurred. Check logs in settings";
    private const int MaxExceptionCount = 50;
    public static readonly Uri RepositoryUrl =
        new("https://github.com/IRefactoredThat/MCalc");
    public static readonly Uri AuthorUrl =
        new("https://github.com/IRefactoredThat");
    private static readonly string Errors = Path.Combine(
        FileSystem.AppDataDirectory, "errors.json");

    private bool _handlingException;
    public IUserMessageDisplayer UserMessageDisplayer { get; }
    public ObservableCollection<CapturedException> Exceptions => field ??= CreateExceptionLog();
    public ICommand CopyErrorsCommand { get; }
    public ICommand ClearErrorsCommand { get; }

    public AppSettings(IUserMessageDisplayer userMessageDisplayer)
    {
        UserMessageDisplayer = userMessageDisplayer;
        CopyErrorsCommand = new Command(CopyErrors);
        ClearErrorsCommand = new Command(ClearErrors);
    }

    private ObservableCollection<CapturedException> CreateExceptionLog()
    {
        ObservableCollection<CapturedException> exceptions = LoadExceptions();
        exceptions.CollectionChanged += OnLogsChanged;
        return exceptions;
    }

    private static ObservableCollection<CapturedException> LoadExceptions()
    {
        if (!File.Exists(Errors))
        {
            return [];
        }

        try
        {
            return File.ReadLines(Errors)
                .TakeLast(MaxExceptionCount)
                .Select(TryParseException)
                .OfType<CapturedException>()
                .ToObservableCollection();
        }
        catch (IOException)
        {
            return [];
        }
    }

    private static CapturedException? TryParseException(string line)
    {
        try
        {
            return JsonSerializer.Deserialize(line,
                AppSettingsJsonContext.Default.CapturedException);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private string GetLogText() =>
        string.Join(Environment.NewLine, Exceptions.Select(x =>
            JsonSerializer.Serialize(x, AppSettingsJsonContext.Default.CapturedException)));

    private async void CopyErrors()
    {
        await Clipboard.SetTextAsync(GetLogText());
    }

    private void ClearErrors() => Exceptions.Clear();

    public void Initialize()
    {
        AndroidEnvironment.UnhandledExceptionRaiser += OnAndroidExceptionOccurred;
    }

    private void OnLogsChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (Exceptions.Count > MaxExceptionCount)
        {
            Exceptions.RemoveAt(0);
            return;
        }
        Persist();
    }

    private void Persist()
    {
        try
        {
            File.WriteAllText(Errors, GetLogText());
        }
        catch (IOException)
        {

        }
    }

    private void Log(Exception exception)
    {
        var captured = CapturedException.From(exception);
        Exceptions.Add(captured);
        UserMessageDisplayer.ShowMessage(ExceptionMessage, () =>
            Shell.Current.GoToAsync(nameof(AppSettingsPage)));
    }

    private void OnAndroidExceptionOccurred(object? sender, RaiseThrowableEventArgs e)
    {
        if (_handlingException)
        {
            return;
        }

        e.Handled = true;
        try
        {
            _handlingException = true;
            Log(e.Exception);
        }
        finally
        {
            _handlingException = false;
        }
    }
}
