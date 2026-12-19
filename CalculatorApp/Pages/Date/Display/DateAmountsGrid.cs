using CalculatorApp.Pages.Date.Fields;
using Essentials.Dates;

namespace CalculatorApp.Pages.Date.Display;

/// <summary>
/// Arranges the cells of the visible units in one or two rows that fill the grid.
/// </summary>
public class DateAmountsGrid : Grid
{
    private const int MaxCellsPerRow = 3;
    private const int OuterRadius = 20;
    private const int InnerRadius = 8;
    private const int ColumnCount = 6;

    public DateAmountsGrid()
    {
        for (var i = 0; i < ColumnCount; i++)
        {
            ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
        }

        RowDefinitions.Add(new RowDefinition(GridLength.Star));
        RowDefinitions.Add(new RowDefinition(GridLength.Star));
    }

    public static readonly BindableProperty VisibleUnitsProperty =
        BindableProperty.Create(
            nameof(VisibleUnits),
            typeof(DateUnits),
            typeof(DateAmountsGrid),
            defaultValue: DateUnits.None,
            propertyChanged: OnVisibleUnitsChanged);

    public DateUnits VisibleUnits
    {
        get => (DateUnits)GetValue(VisibleUnitsProperty);
        set => SetValue(VisibleUnitsProperty, value);
    }

    private static void OnVisibleUnitsChanged(BindableObject bindable,
        object oldValue, object newValue) => ((DateAmountsGrid)bindable).UpdateCells();

    private void UpdateCells()
    {
        var visibleCells = new List<DateCell>();

        foreach (var cell in Children.OfType<DateCell>())
        {
            cell.IsVisible = VisibleUnits.HasFlag(cell.Field.Unit);

            if (cell.IsVisible)
            {
                visibleCells.Add(cell);
            }
        }

        var rowCount = visibleCells.Count > MaxCellsPerRow ? 2 : 1;
        var firstRowCellCount = (visibleCells.Count + rowCount - 1) / rowCount;

        for (var i = 0; i < visibleCells.Count; i++)
        {
            var row = i / firstRowCellCount;
            var column = i % firstRowCellCount;
            var rowCellCount = row == 0 ? firstRowCellCount : visibleCells.Count - firstRowCellCount;

            UpdateCell(visibleCells[i], row, rowCount, column, rowCellCount);
        }
    }

    private static void UpdateCell(DateCell cell, int row, int rowCount, int column, int rowCellCount)
    {
        var columnSpan = ColumnCount / rowCellCount;
        var isTop = row == 0;
        var isBottom = row == rowCount - 1;
        var isLeft = column == 0;
        var isRight = column == rowCellCount - 1;

        SetRow(cell, row);
        SetRowSpan(cell, rowCount == 1 ? 2 : 1);
        SetColumn(cell, column * columnSpan);
        SetColumnSpan(cell, columnSpan);

        cell.CornerRadius = new CornerRadius(
            GetRadius(isTop && isLeft),
            GetRadius(isTop && isRight),
            GetRadius(isBottom && isLeft),
            GetRadius(isBottom && isRight));
    }

    private static double GetRadius(bool isOuterCorner) => isOuterCorner ? OuterRadius : InnerRadius;
}
