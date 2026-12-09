using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Typography;

namespace CalculatorApp.Pages.Settings.FontSize;

public partial class CalculatorFontSizeSettingsPage
{
    public CalculatorFontSizeSettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
