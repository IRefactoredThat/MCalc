namespace CalculatorApp.Pages.Converter;

public partial class ConverterPage
{
    private const double LandscapeDisplayWidth = 0.4;
    private const double DisplayCornerRadius = 24;
    private bool _isLandscape;

    public ConverterPage(ConverterPageViewModel pageViewModel)
    {
        InitializeComponent();
        BindingContext = pageViewModel;
    }

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width <= 0 || height <= 0)
        {
            return;
        }

        var displayOrientation = DeviceDisplay.Current.MainDisplayInfo.Orientation;
        var isLandscape = displayOrientation == DisplayOrientation.Landscape;

        if (_isLandscape == isLandscape)
        {
            return;
        }

        _isLandscape = isLandscape;
        ApplyOrientation(isLandscape);
    }

    private void ApplyOrientation(bool isLandscape)
    {
        RootGrid.RowDefinitions.Clear();
        RootGrid.ColumnDefinitions.Clear();

        Display.CornerRadius = isLandscape
            ? new CornerRadius(0)
            : new CornerRadius(0, 0, DisplayCornerRadius, DisplayCornerRadius);

        if (isLandscape)
        {
            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition(new GridLength(LandscapeDisplayWidth, GridUnitType.Star)));
            RootGrid.ColumnDefinitions.Add(
                new ColumnDefinition(new GridLength(1 - LandscapeDisplayWidth, GridUnitType.Star)));
            RootGrid.RowDefinitions.Add(new RowDefinition(GridLength.Star));

            SetPosition(Display, row: 0, column: 0);
            SetPosition(Keypad, row: 0, column: 1);

            Keypad.Margin = new Thickness(5, 0, 0, 0);
        }
        else
        {
            RootGrid.RowDefinitions.Add(
                new RowDefinition(new GridLength(0.25, GridUnitType.Star)));
            RootGrid.RowDefinitions.Add(
                new RowDefinition(new GridLength(0.75, GridUnitType.Star)));
            RootGrid.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));

            SetPosition(Display, row: 0, column: 0);
            SetPosition(Keypad, row: 1, column: 0);

            Keypad.Margin = new Thickness(0, 10, 0, 0);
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
