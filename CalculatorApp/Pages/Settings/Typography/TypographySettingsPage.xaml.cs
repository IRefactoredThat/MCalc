using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Typography;

public partial class TypographySettingsPage
{
    public TypographySettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
