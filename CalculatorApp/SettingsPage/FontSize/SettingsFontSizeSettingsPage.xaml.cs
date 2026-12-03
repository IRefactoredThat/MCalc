using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.SettingsPage.FontSize;

public partial class SettingsFontSizeSettingsPage
{
    public SettingsFontSizeSettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
