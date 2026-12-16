using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Shared.Display;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Programmer;

public partial class ProgrammerPage : IDisplayKeypadPage
{
    private readonly Action _clearAction;
    private readonly HistorySheet _historySheet;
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
        _historySheet = new HistorySheet(RootGrid, pageViewModel);
    }

    View IDisplayKeypadPage.DisplayView => Display;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        _isLandscape = DisplayKeypadLayout.TryApply(
            RootGrid, Display, Keypad, _historySheet.Sheet, _isLandscape, width, height);
    }

    private void OnHistoryButtonClicked(object? sender, EventArgs e) =>
        _historySheet.Toggle(_isLandscape);

    private void OnClearHistoryClicked(object? sender, EventArgs e) =>
        _clearAction.Invoke();
}
