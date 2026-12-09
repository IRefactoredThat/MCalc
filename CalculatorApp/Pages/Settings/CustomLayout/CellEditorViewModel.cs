using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatorApp.Pages.Calculator.Buttons;
using CalculatorApp.Pages.Calculator.MainGrid.Cells;
using CalculatorApp.Pages.Calculator.MainGrid.Parts;

namespace CalculatorApp.Pages.Settings.CustomLayout;

public enum CellChangeKind
{
    Range,
    Items,
    Layout,
}

public class CellEditorViewModel : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;
    public event EventHandler<CellChangeKind>? Changed;

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    private void OnChanged(CellChangeKind kind) => Changed?.Invoke(this, kind);

    private readonly CustomLayoutViewModel _owner;

    public ObservableCollection<IBaseButtonViewModel> Items { get; } = [];

    public string Title => $"Cell (R{Row}, C{Column}, {RowSpan}x{ColumnSpan})";
    public string Summary => $"{LayoutMode} with {Items.Count} {(Items.Count == 1 ? "item" : "items")}";

    public Color DisplayColor
    {
        get;
        internal set
        {
            if (Equals(field, value))
            {
                return;
            }

            field = value;
            OnPropertyChanged();
        }
    } = Microsoft.Maui.Graphics.Colors.Transparent;

    public IReadOnlyList<int> RowOptions =>
        [.. Enumerable.Range(0, Math.Max(1, _owner.UnitHeight))];
    public IReadOnlyList<int> ColumnOptions =>
        [.. Enumerable.Range(0, Math.Max(1, _owner.UnitWidth))];
    public IReadOnlyList<int> RowSpanOptions =>
        [.. Enumerable.Range(1, Math.Max(1, _owner.UnitHeight - Row + 1))];
    public IReadOnlyList<int> ColumnSpanOptions =>
        [.. Enumerable.Range(1, Math.Max(1, _owner.UnitWidth - Column + 1))];

    private bool EnsureNonOverlapping()
    {
        if (!_owner.OverlapsAny(Row, Column, RowSpan, ColumnSpan, this))
        {
            return false;
        }

        var (freeRow, freeColumn) = _owner.FindFreePosition(RowSpan, ColumnSpan, this);
        if (freeRow == Row && freeColumn == Column)
        {
            return false;
        }

        _fieldRow = freeRow;
        _fieldColumn = freeColumn;

        if (RowSpan > _owner.UnitHeight - _fieldRow)
        {
            RowSpan = Math.Max(1, _owner.UnitHeight - _fieldRow);
        }

        if (ColumnSpan > _owner.UnitWidth - _fieldColumn)
        {
            ColumnSpan = Math.Max(1, _owner.UnitWidth - _fieldColumn);
        }

        OnPropertyChanged(nameof(Row));
        OnPropertyChanged(nameof(Column));
        OnPropertyChanged(nameof(RowSpanOptions));
        OnPropertyChanged(nameof(ColumnSpanOptions));
        OnPropertyChanged(nameof(Title));
        return true;
    }

    private int _fieldRow;
    private int _fieldColumn;

    public int Row
    {
        get => _fieldRow;
        set
        {
            var clamped = Math.Clamp(value, 0, Math.Max(0, _owner.UnitHeight - 1));
            _fieldRow = clamped;
            if (RowSpan > _owner.UnitHeight - clamped)
            {
                RowSpan = Math.Max(1, _owner.UnitHeight - clamped);
            }

            EnsureNonOverlapping();
            OnPropertyChanged();
            OnPropertyChanged(nameof(RowSpanOptions));
            OnPropertyChanged(nameof(Title));
            OnChanged(CellChangeKind.Range);
        }
    }

    public int Column
    {
        get => _fieldColumn;
        set
        {
            var clamped = Math.Clamp(value, 0, Math.Max(0, _owner.UnitWidth - 1));
            _fieldColumn = clamped;
            if (ColumnSpan > _owner.UnitWidth - clamped)
            {
                ColumnSpan = Math.Max(1, _owner.UnitWidth - clamped);
            }

            EnsureNonOverlapping();
            OnPropertyChanged();
            OnPropertyChanged(nameof(ColumnSpanOptions));
            OnPropertyChanged(nameof(Title));
            OnChanged(CellChangeKind.Range);
        }
    }

    private int _rowSpan;

    public int RowSpan
    {
        get => _rowSpan;
        set
        {
            var next = Math.Clamp(value, 1, Math.Max(1, _owner.UnitHeight - Row));
            var changed = _rowSpan != next;
            if (changed)
            {
                _rowSpan = next;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Title));
            }

            var moved = EnsureNonOverlapping();
            if (changed || moved)
            {
                OnChanged(CellChangeKind.Range);
            }
        }
    }

    internal bool EnsureRowSpanFits()
    {
        if (Items.Count == 0)
        {
            return false;
        }

        var columnCount = Math.Max(1, ColumnSpan);
        var required = (int)Math.Ceiling(Items.Count / (double)columnCount);
        var maxRowSpan = Math.Max(1, _owner.UnitHeight - Row);
        var next = Math.Clamp(required, 1, maxRowSpan);
        if (_rowSpan == next)
        {
            return false;
        }

        _rowSpan = next;
        OnPropertyChanged(nameof(RowSpan));
        OnPropertyChanged(nameof(Title));
        return true;
    }

    public int ColumnSpan
    {
        get;
        set
        {
            var next = Math.Clamp(value, 1, Math.Max(1, _owner.UnitWidth - Column));
            var changed = field != next;
            if (changed)
            {
                field = next;
                OnPropertyChanged();
                OnPropertyChanged(nameof(Title));
            }

            var refit = EnsureRowSpanFits();
            var moved = EnsureNonOverlapping();
            if (changed || refit || moved)
            {
                OnChanged(CellChangeKind.Range);
            }
        }
    }

    public bool IsCarousel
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
            OnPropertyChanged(nameof(LayoutModeLabel));
            OnPropertyChanged(nameof(LayoutMode));
            OnPropertyChanged(nameof(Summary));
            OnChanged(CellChangeKind.Layout);
        }
    }

    public string LayoutModeLabel => IsCarousel ? "Carousel" : "Subgrid";

    public SubgridLayoutMode LayoutMode
    {
        get => IsCarousel ? SubgridLayoutMode.Carousel : SubgridLayoutMode.Grid;
        set => IsCarousel = value == SubgridLayoutMode.Carousel;
    }

    public ICommand RemoveItemCommand { get; }
    public ICommand MoveUpCommand { get; }
    public ICommand MoveDownCommand { get; }

    public CellEditorViewModel(CustomLayoutViewModel owner, CellRange range, GridViewModelPart part)
    {
        _owner = owner;
        _fieldRow = Math.Clamp(range.Row, 0, Math.Max(0, owner.UnitHeight - 1));
        _fieldColumn = Math.Clamp(range.Column, 0, Math.Max(0, owner.UnitWidth - 1));
        RowSpan = Math.Max(1, range.RowSpan);
        ColumnSpan = Math.Max(1, range.ColumnSpan);
        IsCarousel = part.LayoutMode == SubgridLayoutMode.Carousel;
        foreach (var item in part)
        {
            if (!Items.Contains(item))
            {
                Items.Add(item);
            }
        }

        Items.CollectionChanged += (_, _) =>
        {
            OnPropertyChanged(nameof(Summary));
            OnChanged(CellChangeKind.Items);
        };

        RemoveItemCommand = new Command<IBaseButtonViewModel>(RemoveItem);
        MoveUpCommand = new Command<IBaseButtonViewModel>(MoveUp);
        MoveDownCommand = new Command<IBaseButtonViewModel>(MoveDown);
    }

    private void RemoveItem(IBaseButtonViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        if (Items.Remove(item))
        {
            _owner.ReturnItem(item);
        }
    }

    private void MoveUp(IBaseButtonViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var index = Items.IndexOf(item);
        if (index > 0)
        {
            Items.Move(index, index - 1);
        }
    }

    private void MoveDown(IBaseButtonViewModel? item)
    {
        if (item is null)
        {
            return;
        }

        var index = Items.IndexOf(item);
        if (index >= 0 && index < Items.Count - 1)
        {
            Items.Move(index, index + 1);
        }
    }

    public void RefreshOptions()
    {
        OnPropertyChanged(nameof(RowOptions));
        OnPropertyChanged(nameof(ColumnOptions));
        EnsureRowSpanFits();
        OnPropertyChanged(nameof(RowSpanOptions));
        OnPropertyChanged(nameof(ColumnSpanOptions));
        OnPropertyChanged(nameof(Title));
    }
}
