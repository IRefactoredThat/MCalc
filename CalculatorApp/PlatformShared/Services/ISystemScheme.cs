using CalculatorApp.Pages.Settings.Appearance;

namespace CalculatorApp.PlatformShared.Services;

public interface ISystemScheme
{
    MaterialScheme? ToScheme(bool isDark);
    void UpdatePalettes();
}

