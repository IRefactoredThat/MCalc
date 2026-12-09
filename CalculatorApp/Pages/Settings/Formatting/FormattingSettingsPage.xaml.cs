using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Formatting;

public partial class FormattingSettingsPage
{
    public FormattingSettingsPage(FormattingSettings formattingSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = formattingSettings;
    }
}
