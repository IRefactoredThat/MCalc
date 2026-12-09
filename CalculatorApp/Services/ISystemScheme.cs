using CalculatorApp.SettingsPage.Appearance;

namespace CalculatorApp.Services;

public interface ISystemScheme
{
    MaterialScheme? ToScheme(bool isDark);
    void UpdatePalettes();
}

