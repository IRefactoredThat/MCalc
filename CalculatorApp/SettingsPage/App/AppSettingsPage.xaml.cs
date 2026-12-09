using CalculatorApp.PlatformShared.Services;
using CalculatorApp.SettingsPage.Animations;

namespace CalculatorApp.SettingsPage.App;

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
