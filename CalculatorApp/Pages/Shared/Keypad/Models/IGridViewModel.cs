using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Keypad.Cells;
using CalculatorApp.Pages.Shared.Keypad.Parts;

namespace CalculatorApp.Pages.Shared.Keypad.Models;

public interface IGridViewModel
{
    int UnitHeight { get; }
    int UnitWidth { get; }
    IReadOnlyDictionary<CellRange, GridViewModelPart> Parts { get; }

    bool IsInvertible => Parts.Values.Any(part => part.OfType<InverseButtonViewModel>().Any());

    void Update(bool includeClearButton);
    event EventHandler<PartChangedEventArgs>? PartChanged;
}
