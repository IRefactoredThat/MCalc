using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Services;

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
