using CalculatorApp.CalculatorPage.Buttons;
using CalculatorApp.CalculatorPage.MainGrid.Cells;
using CalculatorApp.CalculatorPage.MainGrid.Models;
using CalculatorApp.CalculatorPage.MainGrid.Parts;

namespace CalculatorApp.CalculatorPage.MainGrid.Display;

public class CalculatorLayout : Grid
{
    public static readonly BindableProperty SelectorProperty =
        BindableProperty.Create(
            nameof(Selector),
            typeof(DataTemplateSelector),
            typeof(CalculatorLayout));

    public DataTemplateSelector Selector
    {
        get => (DataTemplateSelector)GetValue(SelectorProperty);
        set => SetValue(SelectorProperty, value);
    }

    public static readonly BindableProperty ButtonSpacingProperty =
        BindableProperty.Create(
            nameof(ButtonSpacing),
            typeof(double),
            typeof(CalculatorLayout),
            propertyChanged: OnButtonSpacingChanged);

    public double ButtonSpacing
    {
        get => (double)GetValue(ButtonSpacingProperty);
        set => SetValue(ButtonSpacingProperty, value);
    }

    private static void OnButtonSpacingChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not CalculatorLayout layout ||
            newValue is not double spacing)
        {
            return;
        }

        layout.Padding = new Thickness(spacing);
        layout.ColumnSpacing = spacing;
        layout.RowSpacing = spacing;
    }

    public static readonly BindableProperty EnableCarouselTapsProperty =
        BindableProperty.Create(
            nameof(EnableCarouselTaps),
            typeof(bool),
            typeof(CalculatorLayout),
            defaultValue: false);

    public bool EnableCarouselTaps
    {
        get => (bool)GetValue(EnableCarouselTapsProperty);
        set => SetValue(EnableCarouselTapsProperty, value);
    }

    private bool _isLandscape;
    private bool _hasBuilt;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        EnsureLayout(width, height);
    }

    private void EnsureLayout(double width, double height)
    {
        if (width <= 0 || height <= 0 || GridViewModel is not { } model)
            return;

        var isLandscape = width > height;

        if (_hasBuilt && _isLandscape == isLandscape)
            return;

        _isLandscape = isLandscape;
        _hasBuilt = true;
        UpdateLayout(model);
    }

    public event EventHandler<CellRange>? CarouselTapped;

    private void UpdateRows(int newRows)
    {
        while (RowDefinitions.Count > newRows)
        {
            RowDefinitions.RemoveAt(RowDefinitions.Count - 1);
        }

        while (RowDefinitions.Count < newRows)
        {
            RowDefinitions.Add(new RowDefinition());
        }
    }

    private void UpdateColumns(int newColumns)
    {
        while (ColumnDefinitions.Count > newColumns)
        {
            ColumnDefinitions.RemoveAt(ColumnDefinitions.Count - 1);
        }

        while (ColumnDefinitions.Count < newColumns)
        {
            ColumnDefinitions.Add(new ColumnDefinition());
        }
    }

    public static readonly BindableProperty GridViewModelProperty =
        BindableProperty.Create(
            nameof(GridViewModel),
            typeof(IGridViewModel),
            typeof(CalculatorLayout),
            propertyChanged: OnGridViewModelChanged);

    public IGridViewModel GridViewModel
    {
        get => (IGridViewModel)GetValue(GridViewModelProperty);
        set => SetValue(GridViewModelProperty, value);
    }

    private static void OnGridViewModelChanged(BindableObject bindable,
        object oldValue, object newValue)
    {
        if (bindable is not CalculatorLayout layout ||
            newValue is not IGridViewModel newModel)
        {
            return;
        }

        if (oldValue is IGridViewModel oldModel)
            oldModel.PartChanged -= layout.OnPartChanged;
        newModel.PartChanged += layout.OnPartChanged;

        // Force a rebuild for the new model, but only once we have a size
        layout._hasBuilt = false;
        layout.EnsureLayout(layout.Width, layout.Height);
    }

    protected override void OnHandlerChanged()
    {
        if (Handler is null && GridViewModel is CustomGridViewModel model)
        {
            model.PartChanged -= OnPartChanged;
        }
        base.OnHandlerChanged();
    }

    private void UpdateLayout(IGridViewModel model)
    {
        UpdateRows(_isLandscape ? model.UnitWidth : model.UnitHeight);
        UpdateColumns(_isLandscape ? model.UnitHeight : model.UnitWidth);

        _rangeToView.Clear();
        Children.Clear();

        foreach (var (cell, part) in model.Parts)
        {
            UpdateView(part, cell);
        }
    }

    private readonly Dictionary<CellRange, View> _rangeToView = [];

    private void OnPartChanged(object? sender, PartChangedEventArgs e)
    {
        UpdateRows(_isLandscape ? GridViewModel.UnitWidth : GridViewModel.UnitHeight);
        UpdateColumns(_isLandscape ? GridViewModel.UnitHeight : GridViewModel.UnitWidth);

        var cell = e.AffectedCell;
        if (e.Action is PartChangedAction.Add)
        {
            var model = e.AffectedPart?.FirstOrDefault() ??
                throw new ArgumentException("Add invoked with more that one model");
            _rangeToView.Add(cell, AddButton(model, cell));
            return;
        }

        if (e.Action is PartChangedAction.Clear)
        {
            _rangeToView.Clear();
            Clear();
            return;
        }

        var affectedView = _rangeToView.GetValueOrDefault(cell);
        if (e.Action is PartChangedAction.Remove)
        {
            Children.Remove(affectedView);
            _rangeToView.Remove(cell);
            return;
        }

        if (e.Action is PartChangedAction.Update && e.AffectedPart is { } affectedPart)
        {
            Children.Remove(affectedView);
            UpdateView(affectedPart, cell);
        }
    }

    private void UpdateView(GridViewModelPart affectedPart, CellRange cell)
    {
        var view = affectedPart.CanBeShownAsSingleButton(out var model) ?
            AddButton(model, cell) : AddView(cell, affectedPart);
        _rangeToView[cell] = view;
    }

    private View AddButton(IBaseButtonViewModel model, CellRange range)
    {
        var cell = ProjectOuter(range);
        return AddButton(this, model, cell.Row, cell.Column,
            cell.RowSpan, cell.ColumnSpan);
    }

    private CellRange ProjectOuter(CellRange range) =>
        _isLandscape
            ? new CellRange(range.Column, range.Row,
                range.ColumnSpan, range.RowSpan)
            : range;

    private (int Rows, int Columns) ProjectInner(
        CellRange range, GridViewModelPart part)
    {
        var rows = range.RowSpan + part.RowSpanExtension;
        var columns = range.ColumnSpan + part.ColumnSpanExtension;
        return _isLandscape ? (columns, rows) : (rows, columns);
    }

    private View AddButton(Grid target, IBaseButtonViewModel model,
        int row, int column, int rowSpan, int columnSpan)
    {
        if (Selector.SelectTemplate(model, target)?.
                CreateContent() is not View view)
        {
            throw new InvalidOperationException(
                "Button template must create a View.");
        }

        Grid.SetRow(view, row);
        Grid.SetColumn(view, column);
        Grid.SetRowSpan(view, rowSpan);
        Grid.SetColumnSpan(view, columnSpan);

        view.BindingContext = model;

        target.Children.Add(view);
        return view;
    }

    private View AddView(CellRange range, GridViewModelPart part)
    {
        if (part.LayoutMode is SubgridLayoutMode.Carousel)
        {
            return AddCarousel(range, part);
        }

        var cell = ProjectOuter(range);
        var (rows, columns) = ProjectInner(range, part);
        var grid = CreateGrid(rows, columns);
        FillGrid(grid, part, columns);

        Grid.SetRow(grid, cell.Row);
        Grid.SetColumn(grid, cell.Column);
        Grid.SetRowSpan(grid, cell.RowSpan);
        Grid.SetColumnSpan(grid, cell.ColumnSpan);

        Children.Add(grid);
        return grid;
    }

    private CarouselView AddCarousel(CellRange range, GridViewModelPart part)
    {
        var cell = ProjectOuter(range);
        var (rows, columns) = ProjectInner(range, part);
        var carouselSize = Math.Max(1, rows * columns);
        var carouselView = new CarouselView()
        {
            ItemsSource = part.Chunk(carouselSize),

            HorizontalScrollBarVisibility = ScrollBarVisibility.Never,

            ItemsLayout = new LinearItemsLayout(
                orientation: ItemsLayoutOrientation.Horizontal)
            {
                SnapPointsType = SnapPointsType.MandatorySingle,
                SnapPointsAlignment = SnapPointsAlignment.Center
            },

            ItemTemplate = new DataTemplate(() =>
            {
                var grid = CreateGrid(rows, columns);

                grid.BindingContextChanged += (_, _) =>
                {
                    if (grid.BindingContext
                        is not IEnumerable<IBaseButtonViewModel> items)
                    {
                        return;
                    }

                    FillGrid(grid, items, columns);
                };

                return grid;
            })
        };

        if (EnableCarouselTaps)
        {
            var tapGesture = new TapGestureRecognizer();
            tapGesture.Tapped += (_, _) => CarouselTapped?.Invoke(this, range);
            carouselView.GestureRecognizers.Add(tapGesture);
        }
        else
        {
            carouselView.Loaded += OnCarouselLoaded;
        }

        Grid.SetRow(carouselView, cell.Row);
        Grid.SetColumn(carouselView, cell.Column);
        Grid.SetRowSpan(carouselView, cell.RowSpan);
        Grid.SetColumnSpan(carouselView, cell.ColumnSpan);

        Children.Add(carouselView);
        return carouselView;
    }

    private void OnCarouselLoaded(object? sender, EventArgs e)
    {
        if (sender is not CarouselView carousel)
        {
            return;
        }

        carousel.ScrollTo(index: 0,
            position: ScrollToPosition.Center, animate: false);
        carousel.Loaded -= OnCarouselLoaded;
    }

    private Grid CreateGrid(int rows, int columns)
    {
        var grid = new Grid();
        grid.SetBinding(ColumnSpacingProperty,
            new Binding(nameof(ButtonSpacing), source: this));
        grid.SetBinding(RowSpacingProperty,
            new Binding(nameof(ButtonSpacing), source: this));

        for (var row = 0; row < rows; row++)
        {
            grid.RowDefinitions.Add(new RowDefinition());
        }

        for (var column = 0; column < columns; column++)
        {
            grid.ColumnDefinitions.Add(new ColumnDefinition());
        }

        return grid;
    }

    private void FillGrid(Grid grid,
        IEnumerable<IBaseButtonViewModel> models, int columns)
    {
        grid.Children.Clear();
        var i = 0;

        foreach (var button in models)
        {
            var row = i / columns;
            var column = i % columns;

            AddButton(grid, button, row, column, 1, 1);
            i++;
        }
    }
}
