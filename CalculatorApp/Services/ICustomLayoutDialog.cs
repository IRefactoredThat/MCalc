using CalculatorApp.SettingsPage.CustomLayout;

namespace CalculatorApp.Services;

public interface ICustomLayoutDialog
{
    void ShowPreview(CustomLayoutViewModel viewModel);
}
