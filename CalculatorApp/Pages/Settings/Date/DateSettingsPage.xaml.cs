using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Date;

public partial class DateSettingsPage
{
    public DateSettingsPage(DateSettings dateSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = dateSettings;
    }
}
