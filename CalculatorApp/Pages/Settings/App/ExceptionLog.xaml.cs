using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.App;

public partial class ExceptionLog
{
    public ExceptionLog() => InitializeComponent();

    public static readonly BindableProperty ExceptionLogDialogProperty =
        BindableProperty.Create(
            nameof(ExceptionLogDialog),
            typeof(IExceptionLogDialog),
            typeof(ExceptionLog));

    public IExceptionLogDialog ExceptionLogDialog
    {
        get => (IExceptionLogDialog)GetValue(ExceptionLogDialogProperty);
        set => SetValue(ExceptionLogDialogProperty, value);
    }

    private void OnClicked(object? sender, EventArgs e)
    {
        ExceptionLogDialog.ShowExceptionLog();
    }
}
