using CalculatorApp.Platforms.Android.Popups.ExceptionLog;
using CalculatorApp.Services;
using CalculatorApp.SettingsPage.Animations;

namespace CalculatorApp.SettingsPage.App;

public partial class AppSettingsPage
{
    public AppSettingsPage(AnimationSettings animationSettings,
        AppSettings exceptionHandler,
        ExceptionLogDialog exceptionLogDialog,
        IChangeLogDialog changeLogDialog) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = exceptionHandler;
        ExceptionLogView.ExceptionLogDialog = exceptionLogDialog;
        ChangeLogView.ChangeLogDialog = changeLogDialog;
    }
}
