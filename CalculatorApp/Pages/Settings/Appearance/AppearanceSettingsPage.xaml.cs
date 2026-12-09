using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Appearance;

public partial class AppearanceSettingsPage
{
    public AppearanceSettingsPage(AppearanceSettings appearanceSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = appearanceSettings;
    }
}
