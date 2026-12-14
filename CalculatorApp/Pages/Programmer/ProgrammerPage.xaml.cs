using CalculatorApp.Pages.Calculator.Page;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Programmer;

public partial class ProgrammerPage
{
    private readonly Action _clearAction;
    private bool _isLandscape;

    public ProgrammerPage(
        ProgrammerPageViewModel pageViewModel,
        IClearHistoryDialog clearHistoryDialog,
        TypographySettings typographySettings,
        ITextExtensions textExtensions)
    {
        InitializeComponent();
        BindingContext = pageViewModel;

        _clearAction = () => clearHistoryDialog.ShowClearHistoryConfirmation(
            () => pageViewModel.HistoryViewModel.DeleteAllCommand.Execute(null));
        Display.Initialize(typographySettings, textExtensions);
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        _isLandscape = DisplayKeypadLayout.TryApply(
            RootGrid, Display, Keypad, BottomSheet, _isLandscape, width, height);
    }

    private void OnHistoryButtonClicked(object? sender, EventArgs e) =>
        BottomSheet.IsOpen = !BottomSheet.IsOpen;

    private void OnClearHistoryClicked(object? sender, EventArgs e) =>
        _clearAction.Invoke();
}
