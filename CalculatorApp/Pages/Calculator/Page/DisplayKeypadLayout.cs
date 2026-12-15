using CalculatorApp.PlatformShared.Visuals.ContentButton;

namespace CalculatorApp.Pages.Calculator.Page;

public static class DisplayKeypadLayout
{
    private const double LandscapeDisplayWidth = 0.4;
    private const double DisplayCornerRadius = 40;

    public static bool TryApply(
        Grid root,
        ContentButton display,
        View keypad,
        View? overlay,
        bool isLandscape,
        double width,
        double height)
    {
        if (width <= 0 || height <= 0)
        {
            return isLandscape;
        }

        var landscape = DeviceDisplay.Current.MainDisplayInfo.Orientation == DisplayOrientation.Landscape;
        if (isLandscape == landscape)
        {
            return isLandscape;
        }

        Apply(root, display, keypad, overlay, landscape);
        return landscape;
    }

    private static void Apply(Grid root, ContentButton display, View keypad, View? overlay, bool isLandscape)
    {
        root.RowDefinitions.Clear();
        root.ColumnDefinitions.Clear();

        display.CornerRadius = isLandscape
            ? new CornerRadius(0)
            : new CornerRadius(0, 0, DisplayCornerRadius, DisplayCornerRadius);

        if (isLandscape)
        {
            root.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(LandscapeDisplayWidth, GridUnitType.Star)));
            root.ColumnDefinitions.Add(new ColumnDefinition(new GridLength(1 - LandscapeDisplayWidth, GridUnitType.Star)));
            root.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            SetPosition(display, row: 0, column: 0);
            SetPosition(keypad, row: 0, column: 1);
            if (overlay is not null)
            {
                ApplyOverlay(overlay, isLandscape);
            }

            keypad.Margin = new Thickness(5, 0, 0, 0);
            return;
        }

        root.RowDefinitions.Add(new RowDefinition(new GridLength(0.25, GridUnitType.Star)));
        root.RowDefinitions.Add(new RowDefinition(new GridLength(0.75, GridUnitType.Star)));
        root.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

        SetPosition(display, row: 0, column: 0);
        SetPosition(keypad, row: 1, column: 0);
        if (overlay is not null)
        {
            ApplyOverlay(overlay, isLandscape);
        }

        keypad.Margin = new Thickness(0, 10, 0, 0);
    }

    public static void ApplyOverlay(View overlay, bool isLandscape)
    {
        if (isLandscape)
        {
            SetPosition(overlay, row: 0, column: 1);
        }
        else
        {
            SetPosition(overlay, row: 1, column: 0);
        }
    }

    private static void SetPosition(View view, int row, int column)
    {
        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
        Grid.SetRowSpan(view, 1);
        Grid.SetColumnSpan(view, 1);
    }
}
