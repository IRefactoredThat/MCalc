using CalculatorApp.Pages.Calculator.Buttons;
using CalculatorApp.Pages.Calculator.MainGrid.Cells;
using CalculatorApp.Pages.Calculator.MainGrid.Models;
using CalculatorApp.Pages.Calculator.MainGrid.Parts;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Layout;

namespace CalculatorApp.Pages.Calculator.MainGrid.Display;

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

    public static readonly BindableProperty ClickAnimationProperty =
        BindableProperty.Create(
            nameof(ClickAnimation),
            typeof(ClickAnimation),
            typeof(CalculatorLayout),
            defaultValue: ClickAnimation.None,
            propertyChanged: OnClickAnimationChanged);

    public ClickAnimation ClickAnimation
    {
        get => (ClickAnimation)GetValue(ClickAnimationProperty);
        set => SetValue(ClickAnimationProperty, value);
    }

    private static void OnClickAnimationChanged(BindableObject bindable,
        object oldValue, object newValue) => ((CalculatorLayout)bindable).ApplyButtonSettings();

    public static readonly BindableProperty TransitionAnimationProperty =
        BindableProperty.Create(
            nameof(TransitionAnimation),
            typeof(TransitionAnimation),
            typeof(CalculatorLayout),
            defaultValue: TransitionAnimation.None,
            propertyChanged: OnTransitionAnimationChanged);

    public TransitionAnimation TransitionAnimation
    {
        get => (TransitionAnimation)GetValue(TransitionAnimationProperty);
        set => SetValue(TransitionAnimationProperty, value);
    }

    private static void OnTransitionAnimationChanged(BindableObject bindable,
        object oldValue, object newValue) => ((CalculatorLayout)bindable).ApplyButtonSettings();

    public static readonly BindableProperty RoundnessProperty =
        BindableProperty.Create(
            nameof(Roundness),
            typeof(double),
            typeof(CalculatorLayout),
            defaultValue: LayoutSettings.DefaultRoundness,
            propertyChanged: OnRoundnessChanged);

    public double Roundness
    {
        get => (double)GetValue(RoundnessProperty);
        set => SetValue(RoundnessProperty, value);
    }

    private static void OnRoundnessChanged(BindableObject bindable,
        object oldValue, object newValue) => ((CalculatorLayout)bindable).ApplyButtonSettings();

    private void ApplyButtonSettings()
    {
        foreach (var button in this.GetVisualTreeDescendants().OfType<CalculatorButton>())
        {
            ApplyButtonSettings(button);
        }
    }

    private void ApplyButtonSettings(CalculatorButton button)
    {
        button.ClickAnimation = ClickAnimation;
        button.TransitionAnimation = TransitionAnimation;
        button.Roundness = Roundness;
    }

    public static readonly BindableProperty ShowCellColorsProperty =
        BindableProperty.Create(
            nameof(ShowCellColors),
            typeof(bool),
            typeof(CalculatorLayout),
            false,
            propertyChanged: OnShowCellColorsChanged);

    private static void OnShowCellColorsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is CalculatorLayout layout)
        {
            layout.RebuildLayout();
        }
    }

    public bool ShowCellColors
    {
        get => (bool)GetValue(ShowCellColorsProperty);
        set => SetValue(ShowCellColorsProperty, value);
    }

    private bool _isLandscape;
    private bool _hasBuilt;

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);

        if (width > 0 && height > 0)
        {
            EnsureLayout(width, height);
        }
    }

    private void EnsureLayout(double width, double height)
    {
        if (width <= 0 || height <= 0 || GridViewModel is not { } model)
        {
            return;
        }

        var isLandscape = width > height;

        if (_hasBuilt && _isLandscape == isLandscape)
        {
            return;
        }

        _isLandscape = isLandscape;
        _hasBuilt = true;
        UpdateLayout(model);
    }

    private void RebuildLayout()
    {
        _hasBuilt = false;
        EnsureLayout(Width, Height);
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

    private readonly Dictionary<CellRange, int> _areaColors = [];

    private void UpdateLayout(IGridViewModel model)
    {
        UpdateRows(_isLandscape ? model.UnitWidth : model.UnitHeight);
        UpdateColumns(_isLandscape ? model.UnitHeight : model.UnitWidth);

        _rangeToViews.Clear();
        Children.Clear();
        RecolorAll(model);

        foreach (var (cell, part) in model.Parts)
        {
            var views = new List<View>();
            AddBackgroundIfNeeded(cell, views);
            var content = part.CanBeShownAsSingleButton(out var single)
                ? AddButton(single, cell)
                : AddView(cell, part);
            views.Add(content);
            _rangeToViews[cell] = views;
        }
    }

    private void AddBackgroundIfNeeded(CellRange range, List<View> views)
    {
        if (!ShowCellColors) return;
        var cell = ProjectOuter(range);
        var bg = new Border
        {
            StrokeThickness = 0,
            StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 8 },
            BackgroundColor = GetAreaColor(range),
            Opacity = 0.35,
            InputTransparent = true
        };
        Grid.SetRow(bg, cell.Row);
        Grid.SetColumn(bg, cell.Column);
        Grid.SetRowSpan(bg, cell.RowSpan);
        Grid.SetColumnSpan(bg, cell.ColumnSpan);
        Children.Add(bg);
        views.Add(bg);
    }

    private void RecolorAll(IGridViewModel model)
    {
        var keys = model.Parts.Keys.ToArray();
        var neighbors = keys.ToDictionary(cell => cell, _ => new List<CellRange>());
        for (var i = 0; i < keys.Length; i++)
            for (var j = i + 1; j < keys.Length; j++)
                if (keys[i].IsAdjacentTo(keys[j]))
                { neighbors[keys[i]].Add(keys[j]); neighbors[keys[j]].Add(keys[i]); }

        _areaColors.Clear();
        var uncolored = new HashSet<CellRange>(keys);
        while (uncolored.Count > 0)
        {
            var area = uncolored
                .OrderByDescending(cell => neighbors[cell].Where(_areaColors.ContainsKey).Select(n => _areaColors[n]).Distinct().Count())
                .ThenByDescending(cell => neighbors[cell].Count)
                .First();
            var usedColors = neighbors[area].Where(_areaColors.ContainsKey).Select(n => _areaColors[n]).ToHashSet();
            var color = 0;
            while (usedColors.Contains(color)) color++;
            _areaColors[area] = color;
            uncolored.Remove(area);
        }
    }

    private Color GetAreaColor(CellRange area)
    {
        var index = _areaColors.GetValueOrDefault(area, 0);
        var key = index switch
        {
            0 => nameof(MaterialScheme.PrimaryContainer),
            1 => nameof(MaterialScheme.SecondaryContainer),
            2 => nameof(MaterialScheme.TertiaryContainer),
            _ => nameof(MaterialScheme.InversePrimary)
        };
        return Application.Current?.Resources[key] as Color ?? throw new KeyNotFoundException(key);
    }

    private readonly Dictionary<CellRange, List<View>> _rangeToViews = [];

    private void OnPartChanged(object? sender, PartChangedEventArgs e)
    {
        UpdateRows(_isLandscape ? GridViewModel.UnitWidth : GridViewModel.UnitHeight);
        UpdateColumns(_isLandscape ? GridViewModel.UnitHeight : GridViewModel.UnitWidth);
        RecolorAll(GridViewModel);

        var cell = e.AffectedCell;
        if (e.Action is PartChangedAction.Add && e.AffectedPart is { } addedPart)
        {
            _rangeToViews[cell] = addedPart.CanBeShownAsSingleButton(out var model)
                ? AddTopView(model, cell)
                : AddTopSubgridView(cell, addedPart);
            return;
        }

        if (e.Action is PartChangedAction.Clear)
        {
            _rangeToViews.Clear();
            Clear();
            return;
        }

        if (_rangeToViews.TryGetValue(cell, out var affectedViews))
        {
            foreach (var v in affectedViews) Children.Remove(v);
        }
        if (e.Action is PartChangedAction.Remove)
        {
            _rangeToViews.Remove(cell);
            return;
        }

        if (e.Action is PartChangedAction.Update && e.AffectedPart is { } affectedPart)
        {
            _rangeToViews[cell] = affectedPart.CanBeShownAsSingleButton(out var model)
                ? AddTopView(model, cell)
                : AddTopSubgridView(cell, affectedPart);
        }
    }

    private List<View> AddTopView(IBaseButtonViewModel model, CellRange cell)
    {
        var views = new List<View>();
        AddBackgroundIfNeeded(cell, views);
        views.Add(AddButton(model, cell));
        return views;
    }

    private List<View> AddTopSubgridView(CellRange cell, GridViewModelPart part)
    {
        var views = new List<View>();
        AddBackgroundIfNeeded(cell, views);
        views.Add(AddView(cell, part));
        return views;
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

        if (view is CalculatorButton button)
        {
            ApplyButtonSettings(button);
        }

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
