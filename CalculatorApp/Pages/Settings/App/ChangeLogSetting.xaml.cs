using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.App;

public partial class ChangeLogSetting
{
    public ChangeLogSetting() => InitializeComponent();

    public static readonly BindableProperty ChangeLogDialogProperty =
        BindableProperty.Create(
            nameof(ChangeLogDialog),
            typeof(IChangeLogDialog),
            typeof(ChangeLogSetting));

    public IChangeLogDialog ChangeLogDialog
    {
        get => (IChangeLogDialog)GetValue(ChangeLogDialogProperty);
        set => SetValue(ChangeLogDialogProperty, value);
    }

    private void OnClicked(object? sender, EventArgs e) =>
        ChangeLogDialog.ShowChangeLogs();
}
