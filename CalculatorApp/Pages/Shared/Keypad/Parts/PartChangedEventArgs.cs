using CalculatorApp.Pages.Shared.Keypad.Cells;

namespace CalculatorApp.Pages.Shared.Keypad.Parts;

public enum PartChangedAction { Add, Remove, Update, Clear }

public class PartChangedEventArgs(
    CellRange affectedCell,
    PartChangedAction action,
    GridViewModelPart? affectedPart = null) : EventArgs
{
    public CellRange AffectedCell { get; } = affectedCell;
    public PartChangedAction Action { get; } = action;
    public GridViewModelPart? AffectedPart { get; } = affectedPart;
}
