using CalculatorApp.Pages.Shared.Display;

namespace CalculatorApp.Pages.Converter;

public partial class ConverterPage : IDisplayKeypadPage
{
    private bool _isLandscape;

    public ConverterPage(ConverterPageViewModel pageViewModel)
    {
        InitializeComponent();
        BindingContext = pageViewModel;
        ApplyOrientation();
    }

    View IDisplayKeypadPage.DisplayView => Display;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        ApplyOrientation();
    }

    private void ApplyOrientation() =>
        _isLandscape = DisplayKeypadLayout.TryApply(
            RootGrid, Display, Keypad, null, _isLandscape);
}
