using CalculatorApp.Pages.Shared.History;
using CalculatorApp.Pages.Settings.Typography;
using CalculatorApp.PlatformShared.Services;

namespace CalculatorApp.Pages.Programmer;

public partial class ProgrammerPage
{
    private readonly Action _clearAction;
    private readonly HistorySheet _historySheet;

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
        InitializeLayout(RootGrid, Display, Keypad);
    }

    protected override View? Overlay => _historySheet.Sheet;

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        _historySheet.Close();
    }

    private void OnHistoryButtonClicked(object? sender, EventArgs e) =>
        _historySheet.Toggle(IsLandscape);

    private void OnClearHistoryClicked(object? sender, EventArgs e) =>
        _clearAction.Invoke();
}
