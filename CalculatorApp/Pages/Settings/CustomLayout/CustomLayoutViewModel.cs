using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatorApp.Pages.Shared.Buttons;
using CalculatorApp.Pages.Shared.Keypad.Cells;
using CalculatorApp.Pages.Shared.Keypad.Models;
using CalculatorApp.Pages.Shared.Keypad.Parts;
using CalculatorApp.Pages.Settings.Appearance;
using CalculatorApp.Pages.Settings.Layout;

namespace CalculatorApp.Pages.Settings.CustomLayout;

public class CustomLayoutViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private readonly CustomModelStorage _customModelStorage;
    private readonly AppearanceSettings _appearanceSettings;
    public LayoutSettings LayoutSettings { get; }
    public CustomGridViewModel CustomGridViewModel { get; }

    public ObservableCollection<CellEditorViewModel> Cells { get; } = [];

    public static IReadOnlyList<int> WidthOptions =>
        [.. Enumerable.Range(1, LayoutSettings.MaxUnitWidth)];
    public static IReadOnlyList<int> HeightOptions =>
        [.. Enumerable.Range(1, LayoutSettings.MaxUnitHeight)];

    private readonly HashSet<IBaseButtonViewModel> _availableItems = [];

    public IReadOnlyList<IBaseButtonViewModel> Pool => _customModelStorage.Pool;

    private CellEditorViewModel? SelectedEditorCell
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    }

    private int _unitWidth;
    private int _unitHeight;

    public int UnitWidth
    {
        get => _unitWidth;
        set
        {
            var clamped = Math.Clamp(value, 1, LayoutSettings.MaxUnitWidth);
            if (_unitWidth == clamped && CustomGridViewModel.UnitWidth == clamped)
            {
                return;
            }

            _unitWidth = clamped;
            CustomGridViewModel.UnitWidth = clamped;
            OnPropertyChanged();

            foreach (var cell in Cells)
            {
                cell.RefreshOptions();
            }

            SaveModel();
            RecomputeCellColors();
        }
    }

    public int UnitHeight
    {
        get => _unitHeight;
        set
        {
            var clamped = Math.Clamp(value, 1, LayoutSettings.MaxUnitHeight);
            if (_unitHeight == clamped && CustomGridViewModel.UnitHeight == clamped)
            {
                return;
            }

            _unitHeight = clamped;
            CustomGridViewModel.UnitHeight = clamped;
            OnPropertyChanged();
            foreach (var cell in Cells)
            {
                cell.RefreshOptions();
            }

            SaveModel();
            RecomputeCellColors();
        }
    }

    public ICommand RemoveCellCommand { get; }
    public ICommand ClearAllCommand { get; }

    public CustomLayoutViewModel(LayoutSettings layoutSettings,
        CustomModelStorage customModelStorage, AppearanceSettings appearanceSettings)
    {
        LayoutSettings = layoutSettings;
        _customModelStorage = customModelStorage;
        _appearanceSettings = appearanceSettings;
        CustomGridViewModel = layoutSettings.CustomGridViewModel;
        _unitWidth = CustomGridViewModel.UnitWidth is >= 1 and <= LayoutSettings.MaxUnitWidth
            ? CustomGridViewModel.UnitWidth
            : LayoutSettings.DefaultUnitWidth;
        _unitHeight = CustomGridViewModel.UnitHeight is >= 1 and <= LayoutSettings.MaxUnitHeight
            ? CustomGridViewModel.UnitHeight
            : LayoutSettings.DefaultUnitHeight;
        CustomGridViewModel.UnitWidth = _unitWidth;
        CustomGridViewModel.UnitHeight = _unitHeight;

        RemoveCellCommand = new Command<CellEditorViewModel>(RemoveCell);
        ClearAllCommand = new Command(ClearAll);

        LoadFromModel();
        Cells.CollectionChanged += OnCellsCollectionChanged;
    }

    private void OnCellsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        if (e.NewItems != null)
        {
            foreach (CellEditorViewModel cell in e.NewItems)
            {
                cell.Changed += OnCellChanged;
            }
        }

        if (e.OldItems != null)
        {
            foreach (CellEditorViewModel cell in e.OldItems)
            {
                cell.Changed -= OnCellChanged;
            }
        }

        if (SelectedEditorCell is not null && !Cells.Contains(SelectedEditorCell))
        {
            SelectedEditorCell = Cells.FirstOrDefault();
        }

        SyncModel();
        RecomputeCellColors();
    }

    private void OnCellChanged(object? sender, CellChangeKind kind)
    {
        // Item moves and layout-mode changes do not affect cell ranges, so they are
        // applied once when the editor closes instead of on every notification.
        if (kind != CellChangeKind.Range)
        {
            return;
        }

        SyncModel();
        RecomputeCellColors();
    }

    private void RecomputeCellColors()
    {
        var items = Cells
            .Select(cell => (Range: new CellRange(cell.Row, cell.Column, cell.RowSpan, cell.ColumnSpan), Cell: cell))
            .ToList();
        var keys = items
            .Select(item => item.Range)
            .Distinct()
            .ToArray();
        var neighbors = keys.ToDictionary(cell => cell, _ => new List<CellRange>());
        for (var i = 0; i < keys.Length; i++)
        {
            for (var j = i + 1; j < keys.Length; j++)
            {
                if (!IsAdjacent(keys[i], keys[j]))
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

        foreach (var (range, cell) in items)
        {
            cell.DisplayColor = GetAreaColor(areaColors.GetValueOrDefault(range, 0));
        }
    }

    private static bool IsAdjacent(CellRange a, CellRange b) =>
        a.Row <= b.Row + b.RowSpan && a.Row + a.RowSpan >= b.Row &&
        a.Column <= b.Column + b.ColumnSpan && a.Column + a.ColumnSpan >= b.Column &&
        !(a.Row < b.Row + b.RowSpan && a.Row + a.RowSpan > b.Row &&
          a.Column < b.Column + b.ColumnSpan && a.Column + a.ColumnSpan > b.Column);

    private Color GetAreaColor(int index)
    {
        var key = index switch
        {
            0 => nameof(MaterialScheme.PrimaryContainer),
            1 => nameof(MaterialScheme.SecondaryContainer),
            2 => nameof(MaterialScheme.TertiaryContainer),
            _ => nameof(MaterialScheme.InversePrimary),
        };
        return _appearanceSettings.GetColorByName(key);
    }

    private void LoadFromModel()
    {
        Cells.Clear();
        _availableItems.Clear();
        _availableItems.UnionWith(Pool);

        foreach (var (range, part) in CustomGridViewModel.Parts)
        {
            var cell = new CellEditorViewModel(this, range, part);
            Cells.Add(cell);

            foreach (var item in cell.Items)
            {
                _availableItems.Remove(item);
            }
        }

        SelectedEditorCell = Cells.FirstOrDefault();
        RecomputeCellColors();
    }

    public CellEditorViewModel CreateCell()
    {
        var (row, column) = FindFreePosition(1, 1, null);
        var range = new CellRange(row, column, 1, 1);
        var part = new GridViewModelPart(SubgridLayoutMode.Grid);
        var cell = new CellEditorViewModel(this, range, part);
        Cells.Add(cell);
        SelectedEditorCell = cell;
        return cell;
    }

    internal (int Row, int Column) FindFreePosition(int rowSpan, int columnSpan, CellEditorViewModel? ignore)
    {
        rowSpan = Math.Clamp(rowSpan, 1, Math.Max(1, UnitHeight));
        columnSpan = Math.Clamp(columnSpan, 1, Math.Max(1, UnitWidth));

        for (var row = 0; row <= UnitHeight - rowSpan; row++)
        {
            for (var column = 0; column <= UnitWidth - columnSpan; column++)
            {
                if (!OverlapsAny(row, column, rowSpan, columnSpan, ignore))
                {
                    return (row, column);
                }
            }
        }

        return (0, 0);
    }

    internal bool OverlapsAny(int row, int column, int rowSpan, int columnSpan, CellEditorViewModel? ignore)
    {
        var candidate = new CellRange(row, column, rowSpan, columnSpan);
        foreach (var cell in Cells)
        {
            if (ReferenceEquals(cell, ignore))
            {
                continue;
            }

            var other = new CellRange(cell.Row, cell.Column, cell.RowSpan, cell.ColumnSpan);
            if (RangesOverlap(candidate, other))
            {
                return true;
            }
        }

        return false;
    }

    private static bool RangesOverlap(CellRange a, CellRange b) =>
        a.Row < b.Row + b.RowSpan && a.Row + a.RowSpan > b.Row &&
        a.Column < b.Column + b.ColumnSpan && a.Column + a.ColumnSpan > b.Column;

    private void RemoveCell(CellEditorViewModel? cell)
    {
        if (cell is null)
        {
            return;
        }

        foreach (var item in cell.Items)
        {
            _availableItems.Add(item);
        }

        Cells.Remove(cell);
        SelectedEditorCell ??= Cells.FirstOrDefault();
        SaveModel();
        RecomputeCellColors();
    }

    public void FinalizeCell(CellEditorViewModel cell)
    {
        if (Cells.Contains(cell) && cell.Items.Count == 0)
        {
            RemoveCell(cell);
            return;
        }

        SaveModel();
        RecomputeCellColors();
    }

    private void ClearAll()
    {
        foreach (var cell in Cells)
        {
            foreach (var item in cell.Items)
            {
                _availableItems.Add(item);
            }
        }

        Cells.Clear();
        SelectedEditorCell = null;
        CustomGridViewModel.Clear();
        _customModelStorage.Delete();
    }

    internal void SyncModel()
    {
        foreach (var cell in Cells)
        {
            cell.EnsureRowSpanFits();
        }

        CustomGridViewModel.UnitWidth = UnitWidth;
        CustomGridViewModel.UnitHeight = UnitHeight;
        CustomGridViewModel.Clear();

        foreach (var cell in Cells)
        {
            if (cell.Items.Count == 0)
            {
                continue;
            }

            var range = new CellRange(cell.Row, cell.Column, cell.RowSpan, cell.ColumnSpan);
            if (range.Row + range.RowSpan > UnitHeight ||
                range.Column + range.ColumnSpan > UnitWidth ||
                CustomGridViewModel.OverlapsWithExistingCells(range))
            {
                continue;
            }

            var part = new GridViewModelPart(cell.IsCarousel ?
                SubgridLayoutMode.Carousel : SubgridLayoutMode.Grid);
            foreach (var item in cell.Items)
            {
                part.Add(item);
            }

            CustomGridViewModel.Add(range, part);
        }
    }

    private void SaveModel()
    {
        SyncModel();
        _customModelStorage.Save(CustomGridViewModel);
    }

    public bool IsAvailable(IBaseButtonViewModel item) => _availableItems.Contains(item);

    internal bool TakeItem(IBaseButtonViewModel item) => _availableItems.Remove(item);

    internal void ReturnItem(IBaseButtonViewModel item) => _availableItems.Add(item);
}
