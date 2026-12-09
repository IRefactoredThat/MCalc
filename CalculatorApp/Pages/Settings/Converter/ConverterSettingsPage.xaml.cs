using CalculatorApp.Pages.Settings.Animations;

namespace CalculatorApp.Pages.Settings.Converter;

public partial class ConverterSettingsPage
{
    public ConverterSettingsPage(ConverterSettings converterSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = converterSettings;
    }
}
