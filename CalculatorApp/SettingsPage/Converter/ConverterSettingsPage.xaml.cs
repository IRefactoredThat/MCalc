using CalculatorApp.SettingsPage.Animations;

namespace CalculatorApp.SettingsPage.Converter;

public partial class ConverterSettingsPage
{
    public ConverterSettingsPage(ConverterSettings converterSettings,
        AnimationSettings animationSettings) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = converterSettings;
    }
}
