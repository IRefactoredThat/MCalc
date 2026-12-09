using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Typography;

namespace CalculatorApp.Pages.Settings.FontSize;

public partial class DialogAndCellEditorFontSizeSettingsPage
{
    public DialogAndCellEditorFontSizeSettingsPage(TypographySettings typographySettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = typographySettings;
    }
}
