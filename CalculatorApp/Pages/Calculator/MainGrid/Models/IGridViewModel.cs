using CalculatorApp.Pages.Calculator.MainGrid.Cells;
using CalculatorApp.Pages.Calculator.MainGrid.Parts;

namespace CalculatorApp.Pages.Calculator.MainGrid.Models;

public interface IGridViewModel
{
    int UnitHeight { get; }
    int UnitWidth { get; }
    IReadOnlyDictionary<CellRange, GridViewModelPart> Parts { get; }
    void Update(bool includeClearButton);
    event EventHandler<PartChangedEventArgs>? PartChanged;
}
