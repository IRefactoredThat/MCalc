using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Keypad.Cells;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Keypad.Parts;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.Pages.Settings.Typography;
using Microsoft.Maui.Graphics;
using GraphicsFont = Microsoft.Maui.Graphics.Font;

namespace CalculatorApp.Pages.Shared.Keypad.Display;

public sealed class CalculatorLayoutPreview : GraphicsView
{
    public CalculatorLayoutPreview()
    {
        var drawable = new LayoutPreviewDrawable(this);
        Drawable = drawable;
        BackgroundColor = Colors.Transparent;
    }

    public static readonly BindableProperty GridViewModelProperty =
        BindableProperty.Create(
            nameof(GridViewModel),
            typeof(IGridViewModel),
            typeof(CalculatorLayoutPreview),
            propertyChanged: OnGridViewModelChanged);

    public IGridViewModel? GridViewModel
    {
        get => (IGridViewModel?)GetValue(GridViewModelProperty);
        set => SetValue(GridViewModelProperty, value);
    }

    public static readonly BindableProperty ButtonSpacingProperty =
        BindableProperty.Create(
            nameof(ButtonSpacing),
            typeof(double),
            typeof(CalculatorLayoutPreview),
            LayoutSettings.DefaultButtonSpacing,
            propertyChanged: OnButtonSpacingChanged);

    public double ButtonSpacing
    {
        get => (double)GetValue(ButtonSpacingProperty);
        set => SetValue(ButtonSpacingProperty, value);
    }

    public static readonly BindableProperty RoundnessProperty =
        BindableProperty.Create(
            nameof(Roundness),
            typeof(double),
            typeof(CalculatorLayoutPreview),
            LayoutSettings.DefaultRoundness,
            propertyChanged: OnRoundnessChanged);

    public double Roundness
    {
        get => (double)GetValue(RoundnessProperty);
        set => SetValue(RoundnessProperty, value);
    }

    public static readonly BindableProperty ShowCellColorsProperty =
        BindableProperty.Create(
            nameof(ShowCellColors),
            typeof(bool),
            typeof(CalculatorLayoutPreview),
            false,
            propertyChanged: OnShowCellColorsChanged);

    public bool ShowCellColors
    {
        get => (bool)GetValue(ShowCellColorsProperty);
        set => SetValue(ShowCellColorsProperty, value);
    }

    public static readonly BindableProperty FontFamilyProperty =
        BindableProperty.Create(
            nameof(FontFamily),
            typeof(string),
            typeof(CalculatorLayoutPreview),
            propertyChanged: OnFontFamilyChanged);

    public string? FontFamily
    {
        get => (string?)GetValue(FontFamilyProperty);
        set => SetValue(FontFamilyProperty, value);
    }

    private static void OnGridViewModelChanged(BindableObject bindable, object oldValue, object newValue)
    {
        if (bindable is not CalculatorLayoutPreview preview)
        {
            return;
        }

        if (oldValue is IGridViewModel oldModel)
        {
            oldModel.PartChanged -= preview.OnPartChanged;
        }

        if (newValue is IGridViewModel newModel)
        {
            newModel.PartChanged += preview.OnPartChanged;
        }

        preview.Invalidate();
    }

    private static void OnButtonSpacingChanged(
        BindableObject bindable, object oldValue, object newValue) => InvalidatePreview(bindable);

    private static void OnRoundnessChanged(
        BindableObject bindable, object oldValue, object newValue) => InvalidatePreview(bindable);

    private static void OnShowCellColorsChanged(
        BindableObject bindable, object oldValue, object newValue) => InvalidatePreview(bindable);

    private static void OnFontFamilyChanged(
        BindableObject bindable, object oldValue, object newValue) => InvalidatePreview(bindable);

    private static void InvalidatePreview(BindableObject bindable)
    {
        if (bindable is CalculatorLayoutPreview preview)
        {
            preview.Invalidate();
        }
    }

    private void OnPartChanged(object? sender, PartChangedEventArgs e) => Invalidate();

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        Invalidate();
    }

    protected override void OnHandlerChanged()
    {
        if (Handler is null && GridViewModel is { } model)
        {
            model.PartChanged -= OnPartChanged;
        }
        base.OnHandlerChanged();
    }

    private sealed class LayoutPreviewDrawable(CalculatorLayoutPreview owner) : IDrawable
    {
        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            var model = owner.GridViewModel;
            if (model is null || dirtyRect.Width <= 0 || dirtyRect.Height <= 0)
            {
                return;
            }

            var spacing = (float)Math.Max(0, owner.ButtonSpacing);
            var isLandscape = dirtyRect.Width > dirtyRect.Height;
            var rows = isLandscape ? model.UnitWidth : model.UnitHeight;
            var columns = isLandscape ? model.UnitHeight : model.UnitWidth;
            if (rows <= 0 || columns <= 0)
            {
                return;
            }

            var totalSpacingX = spacing * (columns + 1);
            var totalSpacingY = spacing * (rows + 1);
            var cellWidth = (dirtyRect.Width - totalSpacingX) / columns;
            var cellHeight = (dirtyRect.Height - totalSpacingY) / rows;
            if (cellWidth <= 0 || cellHeight <= 0)
            {
                return;
            }

            var colors = PreviewColors.Resolve();
            var areaColors = owner.ShowCellColors ? BuildAreaColors(model) : null;
            var font = ResolveFont(owner.FontFamily);

            foreach (var (range, part) in model.Parts)
            {
                var projected = isLandscape
                    ? new CellRange(range.Column, range.Row, range.ColumnSpan, range.RowSpan)
                    : range;

                var x = dirtyRect.X + spacing + projected.Column * (cellWidth + spacing);
                var y = dirtyRect.Y + spacing + projected.Row * (cellHeight + spacing);
                var width = projected.ColumnSpan * cellWidth + (projected.ColumnSpan - 1) * spacing;
                var height = projected.RowSpan * cellHeight + (projected.RowSpan - 1) * spacing;
                var cellRect = new RectF(x, y, width, height);

                if (owner.ShowCellColors)
                {
                    var bg = GetAreaColor(areaColors, range);
                    canvas.FillColor = bg.WithAlpha(0.35f);
                    canvas.FillRoundedRectangle(cellRect, 8);
                }

                DrawPart(canvas, cellRect, part, range, isLandscape, spacing,
                    owner.Roundness, colors, font);
            }
        }

        private static void DrawPart(ICanvas canvas, RectF rect, GridViewModelPart part,
            CellRange range, bool isLandscape, float spacing, double roundness,
            PreviewColors colors, IFont font)
        {
            if (part.CanBeShownAsSingleButton(out var single))
            {
                DrawButton(canvas, rect, single, roundness, colors, font);
                return;
            }

            var rows = range.RowSpan + part.RowSpanExtension;
            var columns = range.ColumnSpan + part.ColumnSpanExtension;
            if (isLandscape)
            {
                (rows, columns) = (columns, rows);
            }

            rows = Math.Max(1, rows);
            columns = Math.Max(1, columns);

            var items = part.LayoutMode == SubgridLayoutMode.Carousel
                ? part.Take(rows * columns).ToList()
                : part.ToList();

            var itemWidth = (rect.Width - spacing * (columns - 1)) / columns;
            var itemHeight = (rect.Height - spacing * (rows - 1)) / rows;
            if (itemWidth <= 0 || itemHeight <= 0)
            {
                return;
            }

            for (var i = 0; i < items.Count && i < rows * columns; i++)
            {
                var row = i / columns;
                var column = i % columns;
                var itemRect = new RectF(
                    rect.X + column * (itemWidth + spacing),
                    rect.Y + row * (itemHeight + spacing),
                    itemWidth,
                    itemHeight);
                DrawButton(canvas, itemRect, items[i], roundness, colors, font);
            }
        }

        private static void DrawButton(ICanvas canvas, RectF rect, IBaseButtonViewModel model,
            double roundness, PreviewColors colors, IFont font)
        {
            var (background, foreground) = ResolveButtonColors(model, colors);
            var radius = GetCornerRadius(rect, roundness);

            canvas.FillColor = background;
            canvas.FillRoundedRectangle(rect, radius);

            var text = model.Text;
            if (text.Length == 0)
            {
                return;
            }

            var fontSize = (float)CalculatorButton.GetFontSize(rect.Width, rect.Height, text);
            canvas.FontColor = foreground;
            canvas.Font = font;
            canvas.FontSize = fontSize;
            canvas.DrawString(text, rect.X, rect.Y, rect.Width, rect.Height,
                HorizontalAlignment.Center, VerticalAlignment.Center);
        }

        private static IFont ResolveFont(string? fontFamily)
        {
            if (string.IsNullOrWhiteSpace(fontFamily) ||
                string.Equals(fontFamily, "System", StringComparison.OrdinalIgnoreCase))
            {
                return GraphicsFont.Default;
            }

            return Enum.TryParse<CustomFonts>(fontFamily,
                ignoreCase: true, out var customFont) ?
                new GraphicsFont($"{customFont}.ttf") :
                new GraphicsFont(fontFamily);
        }

        private static float GetCornerRadius(RectF rect, double roundness)
        {
            var maxRadius = Math.Min(rect.Width, rect.Height) / 2f;
            return (float)Math.Clamp(roundness,
                LayoutSettings.MinRoundness, LayoutSettings.MaxRoundness) * maxRadius;
        }

        private static (Color Background, Color Foreground) ResolveButtonColors(
            IBaseButtonViewModel model, PreviewColors colors)
        {
            return model switch
            {
                EqualButtonViewModel => (colors.Primary, colors.OnPrimary),
                ClearButtonViewModel => (colors.Error, colors.OnError),
                PrimaryButtonViewModel => (colors.SecondaryContainer, colors.OnSecondaryContainer),
                BackspaceButtonViewModel => (colors.SurfaceContainer, colors.OnSurface),
                NumberButtonViewModel => (colors.SurfaceContainer, colors.OnSurface),
                DecimalSeparatorButtonViewModel => (colors.SurfaceContainer, colors.OnSurface),
                AngleModeButtonViewModel => (colors.SurfaceContainerLow, colors.OnSurface),
                InverseButtonViewModel => (colors.SurfaceContainerLow, colors.OnSurface),
                SecondaryButtonViewModel => (colors.SurfaceContainerLow, colors.OnSurface),
                AlternateButtonViewModel alternate => alternate.Category == LayoutItemCategory.Primary
                    ? (colors.SecondaryContainer, colors.OnSecondaryContainer)
                    : (colors.SurfaceContainerLow, colors.OnSurface),
                _ => model.Category switch
                {
                    LayoutItemCategory.Numbers => (colors.SurfaceContainer, colors.OnSurface),
                    LayoutItemCategory.Primary => (colors.SecondaryContainer, colors.OnSecondaryContainer),
                    _ => (colors.SurfaceContainerLow, colors.OnSurface),
                }
            };
        }

        private static Dictionary<CellRange, int> BuildAreaColors(IGridViewModel model)
        {
            var keys = model.Parts.Keys.ToArray();
            var neighbors = keys.ToDictionary(cell => cell, _ => new List<CellRange>());
            for (var i = 0; i < keys.Length; i++)
            {
                for (var j = i + 1; j < keys.Length; j++)
                {
                    if (!keys[i].IsAdjacentTo(keys[j]))
                    {
                        continue;
                    }

                    neighbors[keys[i]].Add(keys[j]);
                    neighbors[keys[j]].Add(keys[i]);
                }
            }

            var areaColors = new Dictionary<CellRange, int>();
            var uncolored = new HashSet<CellRange>(keys);
            while (uncolored.Count > 0)
            {
                var area = uncolored
                    .OrderByDescending(cell => neighbors[cell]
                        .Where(areaColors.ContainsKey)
                        .Select(neighbor => areaColors[neighbor])
                        .Distinct()
                        .Count())
                    .ThenByDescending(cell => neighbors[cell].Count)
                    .First();

                var usedColors = neighbors[area]
                    .Where(areaColors.ContainsKey)
                    .Select(neighbor => areaColors[neighbor])
                    .ToHashSet();

                var colorIndex = 0;
                while (usedColors.Contains(colorIndex))
                {
                    colorIndex++;
                }

                areaColors[area] = colorIndex;
                uncolored.Remove(area);
            }

            return areaColors;
        }

        private static Color GetAreaColor(Dictionary<CellRange, int>? areaColors, CellRange range)
        {
            var index = areaColors is not null && areaColors.TryGetValue(range, out var value) ? value : 0;
            var key = index switch
            {
                0 => nameof(MaterialScheme.PrimaryContainer),
                1 => nameof(MaterialScheme.SecondaryContainer),
                2 => nameof(MaterialScheme.TertiaryContainer),
                _ => nameof(MaterialScheme.InversePrimary),
            };

            return GetResourceColor(key, Colors.Gray);
        }

        private static Color GetResourceColor(string key, Color fallback) =>
            Application.Current?.Resources[key] as Color ?? fallback;
    }

    private readonly record struct PreviewColors(
        Color Primary,
        Color OnPrimary,
        Color SecondaryContainer,
        Color OnSecondaryContainer,
        Color SurfaceContainerLow,
        Color SurfaceContainer,
        Color OnSurface,
        Color Error,
        Color OnError)
    {
        public static PreviewColors Resolve() => new(
            Get(nameof(MaterialScheme.Primary), Colors.CornflowerBlue),
            Get(nameof(MaterialScheme.OnPrimary), Colors.White),
            Get(nameof(MaterialScheme.SecondaryContainer), Colors.LightGray),
            Get(nameof(MaterialScheme.OnSecondaryContainer), Colors.Black),
            Get(nameof(MaterialScheme.SurfaceContainerLow), Colors.Gainsboro),
            Get(nameof(MaterialScheme.SurfaceContainer), Colors.LightGray),
            Get(nameof(MaterialScheme.OnSurface), Colors.Black),
            Get(nameof(MaterialScheme.Error), Colors.IndianRed),
            Get(nameof(MaterialScheme.OnError), Colors.White));

        private static Color Get(string key, Color fallback) =>
            Application.Current?.Resources[key] as Color ?? fallback;
    }
}
