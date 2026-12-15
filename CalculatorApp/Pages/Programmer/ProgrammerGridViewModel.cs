using CalculatorApp.Pages.Calculator.Buttons;
using CalculatorApp.Pages.Calculator.MainGrid.Cells;
using CalculatorApp.Pages.Calculator.MainGrid.Models;
using CalculatorApp.Pages.Calculator.MainGrid.Parts;
using Essentials.Calculator;

namespace CalculatorApp.Pages.Programmer;

public class ProgrammerGridViewModel(DecimalSeparatorButtonViewModel decimalSeparator) : IGridViewModel
{
    public int UnitHeight => 9;
    public int UnitWidth => 4;
    public IReadOnlyDictionary<CellRange, GridViewModelPart> Parts { get; } = new Dictionary<CellRange, GridViewModelPart>
    {
        [new CellRange(0, 0, 9, 4)] =
        [
            with(SubgridLayoutMode.Grid),

            new NumberButtonViewModel(NumberToken.Ten),
            new NumberButtonViewModel(NumberToken.Eleven),
            new NumberButtonViewModel(NumberToken.Twelve),
            new ClearButtonViewModel(),

            new NumberButtonViewModel(NumberToken.Thirteen),
            new NumberButtonViewModel(NumberToken.Fourteen),
            new NumberButtonViewModel(NumberToken.Fifteen),
            new CycleBaseViewModel(),

            new PrimaryButtonViewModel(NotToken.Instance),
            new PrimaryButtonViewModel(AndToken.Instance),
            new PrimaryButtonViewModel(OrToken.Instance),
            new PrimaryButtonViewModel(XorToken.Instance),

            new PrimaryButtonViewModel(NandToken.Instance),
            new PrimaryButtonViewModel(NorToken.Instance),
            new PrimaryButtonViewModel(XnorToken.Instance),
            new PrimaryButtonViewModel(PercentToken.Instance),

            new PrimaryButtonViewModel(LshToken.Instance),
            new PrimaryButtonViewModel(RshToken.Instance),
            new PrimaryButtonViewModel(OpenBracketToken.Instance),
            new PrimaryButtonViewModel(ClosedBracketToken.Instance),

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
            new EqualButtonViewModel()
        ]
    };

    public void Update(bool includeClearButton) { }

    #pragma warning disable CS0067
    public event EventHandler<PartChangedEventArgs>? PartChanged;
    #pragma warning restore CS0067
}
