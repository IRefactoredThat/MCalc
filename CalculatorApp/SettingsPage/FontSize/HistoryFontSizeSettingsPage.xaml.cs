using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.SettingsPage.FontSize;

public partial class HistoryFontSizeSettingsPage
{
    public HistoryFontSizeSettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
