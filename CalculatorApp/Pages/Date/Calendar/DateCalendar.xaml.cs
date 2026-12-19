using System.Globalization;
using CalculatorApp.PlatformShared.Visuals.TextButton;
using Essentials.Dates;
using Essentials.ResultType;

namespace CalculatorApp.Pages.Date.Calendar;

/// <summary>
/// A month calendar view for picking a date. Tapping the title switches to a list of years.
/// </summary>
public partial class DateCalendar
{
    private const int DaysPerWeek = 7;
    private const int WeekRowCount = 6;
    private const int YearRowCount = 5;
    private const int YearColumnCount = 4;
    private const int YearsPerPage = YearRowCount * YearColumnCount;

    private static readonly DayOfWeek FirstDayOfWeek =
        CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;

    private readonly List<TextButton> _dayButtons;
    private readonly List<TextButton> _yearButtons;
    private DateOnly _displayedMonth;

    public DateOnly SelectedDate { get; private set; }

    public DateCalendar(DateOnly selectedDate)
    {
        SelectedDate = selectedDate;
        _displayedMonth = GetFirstDayOfMonth(selectedDate);
        InitializeComponent();

        AddWeekdays();
        _dayButtons = CreateButtons(DaysGrid, WeekRowCount, DaysPerWeek, firstRow: 1, OnDayClicked);
        _yearButtons = CreateButtons(YearsGrid, YearRowCount, YearColumnCount, firstRow: 0, OnYearClicked);
        UpdateContent();
    }

    private void AddWeekdays()
    {
        for (var column = 0; column < DaysPerWeek; column++)
        {
            var dayOfWeek = (DayOfWeek)(((int)FirstDayOfWeek + column) % DaysPerWeek);

            DaysGrid.Add(new Label
            {
                Style = (Style)Resources["CalendarWeekday"],
                Text = CultureInfo.InvariantCulture.DateTimeFormat.GetShortestDayName(dayOfWeek)
            }, column);
        }
    }

    private List<TextButton> CreateButtons(Grid grid, int rowCount, int columnCount,
        int firstRow, EventHandler onClicked)
    {
        var buttons = new List<TextButton>();

        for (var i = 0; i < rowCount * columnCount; i++)
        {
            var button = new TextButton { Style = (Style)Resources["CalendarOption"] };
            button.Clicked += onClicked;
            grid.Add(button, i % columnCount, firstRow + i / columnCount);
            buttons.Add(button);
        }

        return buttons;
    }

    private void OnTitleClicked(object? sender, EventArgs e)
    {
        YearsGrid.IsVisible = !YearsGrid.IsVisible;
        DaysGrid.IsVisible = !YearsGrid.IsVisible;
        UpdateContent();
    }

    private void OnPreviousClicked(object? sender, EventArgs e) => ShowPage(-1);

    private void OnNextClicked(object? sender, EventArgs e) => ShowPage(1);

    private void OnDayClicked(object? sender, EventArgs e)
    {
        if (sender is TextButton { CommandParameter: int day })
        {
            SelectedDate = _displayedMonth.AddDays(day - 1);
            UpdateContent();
        }
    }

    private void OnYearClicked(object? sender, EventArgs e)
    {
        if (sender is TextButton { CommandParameter: int year })
        {
            _displayedMonth = new DateOnly(year, _displayedMonth.Month, 1);
            YearsGrid.IsVisible = false;
            DaysGrid.IsVisible = true;
            UpdateContent();
        }
    }

    private void ShowPage(int direction)
    {
        var monthCount = YearsGrid.IsVisible
            ? YearsPerPage * DateCalculator.MonthsPerYear
            : 1;

        // The calendar stays where it is at the first and last supported year.
        DateCalculator.Add(_displayedMonth.ToDateTime(TimeOnly.MinValue),
                new DatePeriod(Years: 0, monthCount, Weeks: 0, Days: 0,
                    Operation: direction < 0 ? PeriodOperation.Subtract : PeriodOperation.Add))
            .Switch(month => _displayedMonth = DateOnly.FromDateTime(month), _ => { });
        UpdateContent();
    }

    private void UpdateContent()
    {
        if (YearsGrid.IsVisible)
        {
            UpdateYears();
        }
        else
        {
            UpdateDays();
        }
    }

    private void UpdateDays()
    {
        var dayCount = DateTime.DaysInMonth(_displayedMonth.Year, _displayedMonth.Month);
        var leadingCellCount =
            ((int)_displayedMonth.DayOfWeek - (int)FirstDayOfWeek + DaysPerWeek) % DaysPerWeek;
        var selectedDay = GetFirstDayOfMonth(SelectedDate) == _displayedMonth ? SelectedDate.Day : 0;

        Title.Text = _displayedMonth.ToString("MMMM yyyy", CultureInfo.InvariantCulture);

        for (var i = 0; i < _dayButtons.Count; i++)
        {
            var day = i - leadingCellCount + 1;
            UpdateButton(_dayButtons[i], day, day >= 1 && day <= dayCount, day == selectedDay);
        }
    }

    private void UpdateYears()
    {
        var firstYear = _displayedMonth.Year / YearsPerPage * YearsPerPage;

        Title.Text = $"{Math.Max(firstYear, DateOnly.MinValue.Year)} – {firstYear + YearsPerPage - 1}";

        for (var i = 0; i < _yearButtons.Count; i++)
        {
            var year = firstYear + i;
            UpdateButton(_yearButtons[i], year, year >= DateOnly.MinValue.Year,
                year == SelectedDate.Year);
        }
    }

    private static void UpdateButton(TextButton button, int value, bool isVisible, bool isChecked)
    {
        button.CommandParameter = value;
        button.Text = value.ToString(CultureInfo.InvariantCulture);
        button.IsVisible = isVisible;
        button.IsChecked = isVisible && isChecked;
    }

    private static DateOnly GetFirstDayOfMonth(DateOnly date) => new(date.Year, date.Month, 1);
}
