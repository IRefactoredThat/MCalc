using CalculatorApp.PlatformShared.Services;
using CalculatorApp.SettingsPage.Appearance;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.Platforms.Android.Popups.Messages;

public sealed class AndroidUserMessageDisplayer(
    AppearanceSettings appearanceSettings,
    TypographySettings typographySettings,
    IFontManager fontManager) : IUserMessageDisplayer
{
    private const int MessageVisibilityDuration = 2500;

    public void ShowMessage(string message, Action? onConfirmed) =>
        UserMessageDisplayer.ShowAndroidMessage(
            fontManager,
            appearanceSettings,
            typographySettings,
            message,
            onConfirmed,
            MessageVisibilityDuration);
}
