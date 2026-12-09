using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Typography;

namespace CalculatorApp.Pages.Settings.FontSize;

public partial class FontSizeSettingsPage
{
    public FontSizeSettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
