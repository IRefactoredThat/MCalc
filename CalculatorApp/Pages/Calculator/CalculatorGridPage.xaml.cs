using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.Pages.Shared.Display;
using CalculatorApp.Pages.Shared.History;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Calculator;

public partial class CalculatorGridPage : IDisplayKeypadPage
{
    private const string FirstLaunchKey = "FirstLaunch";

    private readonly Action _clearAction;
    private readonly IChangeLogDialog _changeLogDialog;
    private readonly IPreferences _preferences;
    private readonly HistorySheet _historySheet;
    private bool _isLandscape;

    public CalculatorGridPage(
        CalculatorPageViewModel pageViewModel,
        TypographySettings typographySettings,
        ITextExtensions textExtensions,
        IClearHistoryDialog clearHistoryDialog,
        IChangeLogDialog changeLogDialog,
        IPreferences preferences)
    {
        InitializeComponent();

        BindingContext = pageViewModel;
        _clearAction = () => clearHistoryDialog.ShowClearHistoryConfirmation(
            () => pageViewModel.HistoryViewModel.DeleteAllCommand.Execute(null));
        _changeLogDialog = changeLogDialog;
        _preferences = preferences;
        _historySheet = new HistorySheet(RootGrid, pageViewModel);
        InputOutput.Initialize(typographySettings, textExtensions);
        ApplyOrientation();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var version = AppInfo.Current.VersionString;
        if (_preferences.Get(FirstLaunchKey, string.Empty) == version)
        {
            return;
        }

        if (await _changeLogDialog.ShowReleaseForVersion(version))
        {
            _preferences.Set(FirstLaunchKey, version);
        }
    }

    View IDisplayKeypadPage.DisplayView => InputOutput;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        ApplyOrientation();
    }

    private void ApplyOrientation() =>
        _isLandscape = DisplayKeypadLayout.TryApply(
            RootGrid, InputOutput, CalculatorGridView, _historySheet.Sheet, _isLandscape);

    private void OnHistoryButtonClicked(object? sender, EventArgs e) =>
        _historySheet.Toggle(_isLandscape);

    private void OnClearHistoryClicked(object? sender, EventArgs e) =>
        _clearAction.Invoke();
}
