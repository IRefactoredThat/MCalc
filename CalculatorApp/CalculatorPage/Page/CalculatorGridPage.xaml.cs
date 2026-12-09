using CalculatorApp.Platforms.Android.Extensions;
using CalculatorApp.Platforms.Android.Popups.ChangeLog;
using CalculatorApp.Platforms.Android.Popups.History;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.CalculatorPage.Page;

public partial class CalculatorGridPage
{
    private const string FirstLaunchKey = "FirstLaunch";
    private const double LandscapeInputOutputWidth = 0.4;
    private const double InputOutputCornerRadius = 40;

    private readonly Action _clearAction;
    private readonly ChangeLogDialog _changeLogDialog;
    private readonly IPreferences _preferences;
    private bool _isLandscape;

    public CalculatorGridPage(CalculatorPageViewModel pageViewModel,
        TypographySettings typographySettings,
        TextExtensions textExtensions,
        ClearHistoryDialog clearHistoryDialog,
        ChangeLogDialog changeLogDialog,
        IPreferences preferences)
    {
        InitializeComponent();

        BindingContext = pageViewModel;
        _clearAction = () => clearHistoryDialog.ShowClearHistoryConfirmation(
            () => pageViewModel.HistoryViewModel.DeleteAllCommand.Execute(null));
        _changeLogDialog = changeLogDialog;
        _preferences = preferences;
        InputOutput.Initialize(typographySettings, textExtensions);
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

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width <= 0 || height <= 0)
        {
            return;
        }

        var displayOrientation = DeviceDisplay.Current.MainDisplayInfo.Orientation;
        var isLandscape = displayOrientation == DisplayOrientation.Landscape;

        if (_isLandscape == isLandscape)
        {
            return;
        }

        _isLandscape = isLandscape;
        ApplyOrientation(isLandscape);
    }

    private void ApplyOrientation(bool isLandscape)
    {
        RootGrid.RowDefinitions.Clear();
        RootGrid.ColumnDefinitions.Clear();

        InputOutput.CornerRadius = isLandscape
            ? new CornerRadius(0)
            : new CornerRadius(0, 0,
                InputOutputCornerRadius, InputOutputCornerRadius);

        if (isLandscape)
        {
            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition(new GridLength(LandscapeInputOutputWidth, GridUnitType.Star)));
            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition(new GridLength(1 - LandscapeInputOutputWidth, GridUnitType.Star)));
            RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            SetPosition(InputOutput, row: 0, column: 0);
            SetPosition(CalculatorGridView, row: 0, column: 1);
            SetPosition(BottomSheet, row: 0, column: 1);

            CalculatorGridView.Margin = new Thickness(5, 0, 0, 0);
        }
        else
        {
            RootGrid.RowDefinitions.Add(
                new RowDefinition(new GridLength(0.25, GridUnitType.Star)));
            RootGrid.RowDefinitions.Add(
                new RowDefinition(new GridLength(0.75, GridUnitType.Star)));
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            SetPosition(InputOutput, row: 0, column: 0);
            SetPosition(CalculatorGridView, row: 1, column: 0);
            SetPosition(BottomSheet, row: 1, column: 0);

            CalculatorGridView.Margin = new Thickness(0, 10, 0, 0);
        }
    }

    private static void SetPosition(View view, int row, int column)
    {
        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
        Grid.SetRowSpan(view, 1);
        Grid.SetColumnSpan(view, 1);
    }

    private void OnHistoryButtonClicked(object? sender, EventArgs e)
    {
        BottomSheet.IsOpen = !BottomSheet.IsOpen;
    }

    private void OnClearHistoryClicked(object? sender, EventArgs e)
    {
        _clearAction.Invoke();
    }
}
