using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Typography;

public partial class TypographySettingsPage
{
    public TypographySettingsPage(TypographyViewModel typographyViewModel,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographyViewModel;
    }
}
