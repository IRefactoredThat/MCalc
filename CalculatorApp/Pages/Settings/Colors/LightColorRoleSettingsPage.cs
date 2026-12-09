using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Settings.Colors;

public sealed class LightColorRoleSettingsPage(
    AppearanceSettings appearanceSettings,
    AnimationSettings animationSettings,
    IColorWheelDialog colorWheelDialog)
    : ColorRoleSettingsPage(appearanceSettings, animationSettings, colorWheelDialog,
        appearanceSettings.LightColorRoles, false);
