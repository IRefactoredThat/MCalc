using CalculatorApp.Pages.Shared.Display;
using CalculatorApp.PlatformShared.Visuals.BottomSheet;

namespace CalculatorApp.Pages.Shared.History;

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

    public void Close()
    {
        if (Sheet is { } sheet)
        {
            root.Children.Remove(sheet);
            Sheet = null;
        }
    }

    private BottomSheet Create() => new()
    {
        IsOpen = true,
        Content = new HistoryView { PageViewModel = pageViewModel }
    };
}
