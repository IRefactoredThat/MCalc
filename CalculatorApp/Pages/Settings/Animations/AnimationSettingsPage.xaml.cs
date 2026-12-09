namespace CalculatorApp.Pages.Settings.Animations;

public partial class AnimationSettingsPage
{
    public AnimationSettingsPage(AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = animationSettings;
    }
}
