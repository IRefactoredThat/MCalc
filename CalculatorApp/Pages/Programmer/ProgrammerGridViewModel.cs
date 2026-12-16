using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Keypad.Cells;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Keypad.Parts;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Programmer;

public class ProgrammerGridViewModel(DecimalSeparatorButtonViewModel decimalSeparator) : IGridViewModel
{
    public int UnitHeight => 9;
    public int UnitWidth => 4;
    public IReadOnlyDictionary<CellRange, GridViewModelPart> Parts { get; } = new Dictionary<CellRange, GridViewModelPart>
    {
        [new CellRange(0, 0, 1, 4)] =
        [
            with(SubgridLayoutMode.Grid),
            new NumberButtonViewModel(NumberToken.Ten),
            new NumberButtonViewModel(NumberToken.Eleven),
            new NumberButtonViewModel(NumberToken.Twelve),
            new ClearButtonViewModel(),
        ],
        [new CellRange(1, 0, 1, 4)] =
        [
            with(SubgridLayoutMode.Grid),
            new NumberButtonViewModel(NumberToken.Thirteen),
            new NumberButtonViewModel(NumberToken.Fourteen),
            new NumberButtonViewModel(NumberToken.Fifteen),
            new CycleBaseViewModel(),
        ],
        [new CellRange(2, 0, 1, 4)] =
        [
            with(SubgridLayoutMode.Grid),
            new PrimaryButtonViewModel(NotToken.Instance),
            new PrimaryButtonViewModel(AndToken.Instance),
            new PrimaryButtonViewModel(OrToken.Instance),
            new PrimaryButtonViewModel(XorToken.Instance),
        ],
        [new CellRange(3, 0, 1, 4)] =
        [
            with(SubgridLayoutMode.Grid),
            new PrimaryButtonViewModel(NandToken.Instance),
            new PrimaryButtonViewModel(NorToken.Instance),
            new PrimaryButtonViewModel(XnorToken.Instance),
            new PrimaryButtonViewModel(PercentToken.Instance),
        ],
        [new CellRange(4, 0, 1, 4)] =
        [
            with(SubgridLayoutMode.Grid),
            new PrimaryButtonViewModel(LshToken.Instance),
            new PrimaryButtonViewModel(RshToken.Instance),
            new PrimaryButtonViewModel(OpenBracketToken.Instance),
            new PrimaryButtonViewModel(ClosedBracketToken.Instance),
        ],
        [new CellRange(5, 0, 4, 4)] =
        [
            with(SubgridLayoutMode.Grid),
            new NumberButtonViewModel(NumberToken.Seven),
            new NumberButtonViewModel(NumberToken.Eight),
            new NumberButtonViewModel(NumberToken.Nine),
            new PrimaryButtonViewModel(DivToken.Instance),

            new NumberButtonViewModel(NumberToken.Four),
            new NumberButtonViewModel(NumberToken.Five),
            new NumberButtonViewModel(NumberToken.Six),
            new PrimaryButtonViewModel(TimesToken.Instance),

            new NumberButtonViewModel(NumberToken.One),
            new NumberButtonViewModel(NumberToken.Two),
            new NumberButtonViewModel(NumberToken.Three),
            new PrimaryButtonViewModel(MinusToken.Instance),

            decimalSeparator,
            new NumberButtonViewModel(NumberToken.Zero),
            new BackspaceButtonViewModel(),
            new EqualButtonViewModel(),
        ],
    };

    public void Update(bool includeClearButton) { }

    #pragma warning disable CS0067
    public event EventHandler<PartChangedEventArgs>? PartChanged;
    #pragma warning restore CS0067
}
