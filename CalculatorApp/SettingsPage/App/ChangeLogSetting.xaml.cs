using CalculatorApp.Platforms.Android.Popups.ChangeLog;

namespace CalculatorApp.SettingsPage.App;

public partial class ChangeLogSetting
{
    public ChangeLogSetting() => InitializeComponent();

    public static readonly BindableProperty ChangeLogDialogProperty =
        BindableProperty.Create(
            nameof(ChangeLogDialog),
            typeof(ChangeLogDialog),
            typeof(ChangeLogSetting));

    public ChangeLogDialog ChangeLogDialog
    {
        get => (ChangeLogDialog)GetValue(ChangeLogDialogProperty);
        set => SetValue(ChangeLogDialogProperty, value);
    }

    private void OnClicked(object? sender, EventArgs e) =>
        ChangeLogDialog.ShowChangeLogs();
}
