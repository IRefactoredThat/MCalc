using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.Colors;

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
