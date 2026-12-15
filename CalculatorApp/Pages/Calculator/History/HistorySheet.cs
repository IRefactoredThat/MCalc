using CalculatorApp.Pages.Calculator.Page;
using CalculatorApp.PlatformShared.Visuals.BottomSheet;

namespace CalculatorApp.Pages.Calculator.History;

/// <summary>
/// Owns the history bottom sheet of a calculator-style page and creates it
/// the first time it is opened, so pages start without it.
/// </summary>
public sealed class HistorySheet(Grid root, CalculatorPageViewModelBase pageViewModel)
{
    public BottomSheet? Sheet { get; private set; }

    public void Toggle(bool isLandscape)
    {
        if (Sheet is { } sheet)
        {
            sheet.IsOpen = !sheet.IsOpen;
            return;
        }

        Sheet = Create();
        DisplayKeypadLayout.ApplyOverlay(Sheet, isLandscape);
        root.Children.Add(Sheet);
    }

    private BottomSheet Create() => new()
    {
        IsOpen = true,
        Content = new HistoryView { PageViewModel = pageViewModel }
    };
}
