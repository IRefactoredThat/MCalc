using CalculatorApp.Platforms.Android.Popups.ChangeLog;
using CalculatorApp.Platforms.Android.Popups.ExceptionLog;
using CalculatorApp.SettingsPage.Animations;

namespace CalculatorApp.SettingsPage.App;

public partial class AppSettingsPage
{
    public AppSettingsPage(AnimationSettings animationSettings,
        AppSettings exceptionHandler,
        ExceptionLogDialog exceptionLogDialog,
        ChangeLogDialog changeLogDialog) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = exceptionHandler;
        ExceptionLogView.ExceptionLogDialog = exceptionLogDialog;
        ChangeLogView.ChangeLogDialog = changeLogDialog;
    }
}
