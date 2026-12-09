using CalculatorApp.PlatformShared.Services;
using CalculatorApp.SettingsPage.Animations;
using CalculatorApp.SettingsPage.Appearance;

namespace CalculatorApp.SettingsPage.Colors;

public partial class ColorSettingsPage
{
    public ColorSettingsPage(AppearanceSettings appearanceSettings,
        AnimationSettings animationSettings, IColorWheelDialog colorWheelDialog) : base(animationSettings)
    {
        InitializeComponent();
        BindingContext = appearanceSettings;
        HexColorSetting.ColorWheelDialog = colorWheelDialog;
    }
}
