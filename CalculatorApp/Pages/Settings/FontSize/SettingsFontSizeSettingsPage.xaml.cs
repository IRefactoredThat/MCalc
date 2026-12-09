using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Typography;

namespace CalculatorApp.Pages.Settings.FontSize;

public partial class SettingsFontSizeSettingsPage
{
    public SettingsFontSizeSettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
