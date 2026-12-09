using CalculatorApp.SettingsPage.Appearance;
using CalculatorApp.SettingsPage.Typography;

namespace CalculatorApp.CalculatorPage.Page;

public class UserMessageDisplayer(
    AppearanceSettings appearanceSettings,
    TypographySettings typographySettings,
    IFontManager fontManager)
{
    private const int MessageVisibilityDuration = 2500;

    public void ShowMessage(string message, Action? onConfirmed)
    {
        Platforms.Android.Popups.Messages.UserMessageDisplayer.ShowAndroidMessage(
            fontManager,
            appearanceSettings,
            typographySettings,
            message,
            onConfirmed,
            MessageVisibilityDuration);
    }
}
