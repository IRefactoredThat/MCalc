using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.App;

public partial class AppSettingsPage
{
    public AppSettingsPage(AnimationSettings animationSettings,
        AppSettings exceptionHandler,
        IExceptionLogDialog exceptionLogDialog,
        IChangeLogDialog changeLogDialog) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = exceptionHandler;
        ExceptionLogView.ExceptionLogDialog = exceptionLogDialog;
        ChangeLogView.ChangeLogDialog = changeLogDialog;
    }
}
