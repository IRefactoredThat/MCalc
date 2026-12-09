using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Layout;

public partial class LayoutSettingsPage
{
    public LayoutSettingsPage(LayoutSettings layoutSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = layoutSettings;
    }
}
