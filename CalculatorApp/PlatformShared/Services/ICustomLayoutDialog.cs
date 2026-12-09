using CalculatorApp.Pages.Settings.CustomLayout;

namespace CalculatorApp.PlatformShared.Services;

public interface ICustomLayoutDialog
{
    void ShowPreview(CustomLayoutViewModel viewModel);
}
