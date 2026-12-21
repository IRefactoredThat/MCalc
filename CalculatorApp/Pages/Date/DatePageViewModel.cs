using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using CalculatorApp.Pages.Date.Fields;
using CalculatorApp.Pages.Settings.Animations;
using CalculatorApp.Pages.Settings.Backup;
using CalculatorApp.Pages.Settings.Date;
using CalculatorApp.Pages.Settings.Layout;
using CalculatorApp.PlatformShared.Services;
using Essentials.Dates;

namespace CalculatorApp.Pages.Date;

public class DatePageViewModel : INotifyPropertyChanged, IReload
{
    private const int MaxAmount = 9_999;
    private const int MaxShortUnitAmount = 99_999;
    private const int MaxDaysPerMonth = 31;
    private const int MaxHour = 23;
    private const int MaxMinute = 59;
    private const int PaddedLength = 2;
    private const int PaddedYearLength = 4;
    private const bool DefaultIncludeTime = false;
    private const string EmptyText = "–";

    private readonly IPreferences _preferences;
    private readonly IDatePickerDialog _datePickerDialog;
    private readonly ITimePickerDialog _timePickerDialog;
    private readonly ICalendarEventCreator _calendarEventCreator;
    private readonly IPopupMenu _popupMenu;
    private DateTime _startDate = DateTime.Today;
    private DatePeriod _period;

    private DateTime? _fixedEndDate = DateTime.Today;
    private DateTime? _endDate;
    private string? _currentFieldText;
    private DateTime _dateBeforeTyping;

    public event PropertyChangedEventHandler? PropertyChanged;

    public AnimationSettings AnimationSettings { get; }
    public LayoutSettings LayoutSettings { get; }
    public DateSettings DateSettings { get; }

    public bool IncludeTimeUnits
    {
        get;
        set
        {
            if (field == value)
            {
                return;
            }

            field = value;
            _preferences.Set(nameof(IncludeTimeUnits), value);

            if (!value)
            {
                RemoveTime();
            }

            ApplyVisibleUnits();
            OnPropertyChanged();
        }
    }

    public DateUnits VisibleUnits
    {
        get
        {
            var units = IncludeTimeUnits
                ? DateSettings.AmountUnits
                : DateSettings.AmountUnits & ~DateUnits.Time;

            return units is DateUnits.None ? DateUnits.Days : units;
        }
    }

    public DateTexts StartTexts => GetDateTexts(DateSection.Start);
    public DateTexts EndTexts => GetDateTexts(DateSection.End);
    public bool HasEndDate => _endDate is not null;

    public DateField SelectedField { get; private set; } = DateField.PeriodDays;
    public bool IsStartSelected => SelectedField.Section is DateSection.Start;
    public bool IsEndSelected => SelectedField.Section is DateSection.End;
    public bool IsPeriodSelected => SelectedField.Section is DateSection.Period;

    public string PeriodOperationText => _period.Operation is PeriodOperation.Subtract ? "SUBTRACT" : "ADD";
    public string EndTitle => _endDate is null ? "TO: OUT OF RANGE" : "TO";
    public string PeriodYearsText => FormatAmount(_period.Years, "year");
    public string PeriodMonthsText => FormatAmount(_period.Months, "month");
    public string PeriodWeeksText => FormatAmount(_period.Weeks, "week");
    public string PeriodDaysText => FormatAmount(_period.Days, "day");
    public string PeriodHoursText => FormatAmount(_period.Hours, "hour");
    public string PeriodMinutesText => FormatAmount(_period.Minutes, "minute");

    public ICommand PickDateCommand { get; }
    public ICommand PickTimeCommand { get; }
    public ICommand ToggleTimeCommand { get; }
    public ICommand ShowPeriodOperationsCommand { get; }
    public ICommand CreateEventCommand { get; }
    public ICommand SelectFieldCommand { get; }
    public ICommand SelectPreviousFieldCommand { get; }
    public ICommand SelectNextFieldCommand { get; }
    public ICommand AppendDigitCommand { get; }
    public ICommand DeleteDigitCommand { get; }
    public ICommand ClearInputCommand { get; }

    public DatePageViewModel(AnimationSettings animationSettings, LayoutSettings layoutSettings,
        DateSettings dateSettings, IDatePickerDialog datePickerDialog,
        ITimePickerDialog timePickerDialog, ICalendarEventCreator calendarEventCreator,
        IPopupMenu popupMenu, IPreferences preferences)
    {
        AnimationSettings = animationSettings;
        LayoutSettings = layoutSettings;
        DateSettings = dateSettings;
        _datePickerDialog = datePickerDialog;
        _timePickerDialog = timePickerDialog;
        _calendarEventCreator = calendarEventCreator;
        _popupMenu = popupMenu;
        _preferences = preferences;

        PickDateCommand = new Command<DateSection>(PickDate);
        PickTimeCommand = new Command<DateSection>(PickTime);
        ToggleTimeCommand = new Command(ToggleTime);
        ShowPeriodOperationsCommand = new Command<VisualElement>(ShowPeriodOperations);
        CreateEventCommand = new Command(CreateEvent);
        SelectFieldCommand = new Command<DateField>(SelectField);
        SelectPreviousFieldCommand = new Command(SelectPreviousField);
        SelectNextFieldCommand = new Command(SelectNextField);
        AppendDigitCommand = new Command<string>(AppendDigit);
        DeleteDigitCommand = new Command(DeleteDigit);
        ClearInputCommand = new Command(ClearInput);

        UpdateDates();
        dateSettings.PropertyChanged += OnDateSettingsChanged;
    }

    private void OnDateSettingsChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName is nameof(DateSettings.AmountUnits))
        {
            ApplyVisibleUnits();
        }
        else
        {
            NotifyFields();
        }
    }

    private void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));

    public void Reload() =>
        IncludeTimeUnits = _preferences.Get(nameof(IncludeTimeUnits), DefaultIncludeTime);

    private void ToggleTime() => IncludeTimeUnits = !IncludeTimeUnits;

    private void ApplyVisibleUnits()
    {
        // A typed amount that is now hidden moves to the visible units; the dates stay.
        if (_fixedEndDate is null && GetFields(DateSection.Period).Any(field =>
                !VisibleUnits.HasFlag(field.Unit) && GetAmount(field) != 0))
        {
            _fixedEndDate = _endDate ?? _startDate;
        }

        if (!GetVisibleFields(SelectedField.Section).Contains(SelectedField))
        {
            SelectField(GetVisibleFields(DateSection.Period)[^1]);
        }

        OnPropertyChanged(nameof(VisibleUnits));
        UpdateDates();
    }

    private static IEnumerable<DateField> GetFields(DateSection section) =>
        Enum.GetValues<DateField>().Where(field => field.Section == section);

    private DateField[] GetVisibleFields(DateSection section) =>
    [
        .. GetFields(section)
            .Where(field => section is DateSection.Period
                ? VisibleUnits.HasFlag(field.Unit)
                : IncludeTimeUnits || !field.IsTime)
            .OrderBy(field => field.GetPosition(DateSettings.DateOrder))
    ];

    private void RemoveTime()
    {
        _currentFieldText = null;
        _startDate = _startDate.Date;
        _fixedEndDate = _fixedEndDate?.Date;
        _period = _period with { Hours = 0, Minutes = 0 };
    }

    private void PickDate(DateSection section)
    {
        var initialDate = GetDate(section) ?? _startDate;

        _datePickerDialog.ShowDatePicker(DateOnly.FromDateTime(initialDate), date =>
        {
            _currentFieldText = null;
            SetDate(section, date.ToDateTime(TimeOnly.FromDateTime(initialDate)));
        });
    }

    private void PickTime(DateSection section)
    {
        var initialDate = GetDate(section) ?? _startDate;

        _timePickerDialog.ShowTimePicker(TimeOnly.FromDateTime(initialDate), time =>
        {
            _currentFieldText = null;
            SetDate(section, initialDate.Date + time.ToTimeSpan());
        });
    }

    private DateTime? GetDate(DateSection section) =>
        section is DateSection.Start ? _startDate : _endDate;

    private void SetDate(DateSection section, DateTime date)
    {
        if (section is DateSection.Start)
        {
            _startDate = date;
        }
        else
        {
            _fixedEndDate = date;
        }

        UpdateDates();
    }

    private void SetPeriod(DatePeriod period)
    {
        _fixedEndDate = null;
        _period = period;
        UpdateDates();
    }

    private void ShowPeriodOperations(VisualElement anchor) =>
        _popupMenu.TryShow(anchor, Enum.GetValues<PeriodOperation>(), SelectPeriodOperation);

    private void SelectPeriodOperation(PeriodOperation operation)
    {
        _currentFieldText = null;
        SetPeriod(_period with { Operation = operation });
    }

    private void CreateEvent()
    {
        if (_endDate is not { } endDate)
        {
            return;
        }

        if (IncludeTimeUnits)
        {
            _calendarEventCreator.CreateEvent(endDate);
        }
        else
        {
            _calendarEventCreator.CreateAllDayEvent(DateOnly.FromDateTime(endDate));
        }
    }

    private void SelectField(DateField field)
    {
        _currentFieldText = null;
        SelectedField = field;
        NotifyFields();
    }

    private void AppendDigit(string digitText)
    {
        var text = $"{_currentFieldText}{digitText}";

        if (ParseAmount(text) > GetMaxAmount(SelectedField))
        {
            return;
        }

        ApplyTypedText(text);

        var isLastField = GetVisibleFields(SelectedField.Section)[^1] == SelectedField;

        // Typing stops after the period and after the end date.
        if (IsComplete(text) && (IsStartSelected || !isLastField))
        {
            SelectNextField();
        }
    }

    private void SelectPreviousField() => MoveSelection(-1);

    private void SelectNextField() => MoveSelection(1);

    // Goes around all visible fields. The end date is the result, so it is skipped unless the
    // user has selected it.
    private void MoveSelection(int step)
    {
        DateField[] fields =
        [
            .. GetVisibleFields(DateSection.Start),
            .. IsEndSelected ? GetVisibleFields(DateSection.End) : [],
            .. GetVisibleFields(DateSection.Period)
        ];
        var fieldIndex = Array.IndexOf(fields, SelectedField) + step;

        SelectField(fields[(fieldIndex + fields.Length) % fields.Length]);
    }

    // Whether another digit can't follow, e.g. after month 5 or day 31.
    private bool IsComplete(string text)
    {
        var maxAmount = GetMaxAmount(SelectedField);

        return text.Length == maxAmount.ToString(CultureInfo.InvariantCulture).Length ||
            ParseAmount(text) * 10 > maxAmount;
    }

    private static int GetMaxAmount(DateField field) => (field.Section, field.Unit) switch
    {
        (DateSection.Period, DateUnits.Days or DateUnits.Hours or DateUnits.Minutes) => MaxShortUnitAmount,
        (DateSection.Period, _) => MaxAmount,
        (_, DateUnits.Years) => DateTime.MaxValue.Year,
        (_, DateUnits.Months) => DateCalculator.MonthsPerYear,
        (_, DateUnits.Days) => MaxDaysPerMonth,
        (_, DateUnits.Hours) => MaxHour,
        _ => MaxMinute
    };

    private void DeleteDigit()
    {
        var text = _currentFieldText ??
            GetAmount(SelectedField)?.ToString(CultureInfo.InvariantCulture) ?? string.Empty;

        if (text.Length > 0)
        {
            ApplyTypedText(text[..^1]);
        }
    }

    private void ClearInput()
    {
        _currentFieldText = null;
        _startDate = DateTime.Today;
        SetDate(DateSection.End, DateTime.Today);
    }

    private void ApplyTypedText(string text)
    {
        var amount = ParseAmount(text);

        if (IsPeriodSelected)
        {
            _currentFieldText = text;
            SetPeriod(SelectedField.Unit switch
            {
                DateUnits.Years => _period with { Years = amount },
                DateUnits.Months => _period with { Months = amount },
                DateUnits.Weeks => _period with { Weeks = amount },
                DateUnits.Days => _period with { Days = amount },
                DateUnits.Hours => _period with { Hours = amount },
                _ => _period with { Minutes = amount }
            });
            return;
        }

        if (_currentFieldText is null)
        {
            _dateBeforeTyping = GetDate(SelectedField.Section) ?? _startDate;
        }

        _currentFieldText = text;

        // There is no year, month or day 0, so the date waits for the next digit.
        var date = amount == 0 && !SelectedField.IsTime
            ? _dateBeforeTyping
            : ReplaceUnit(_dateBeforeTyping, SelectedField.Unit, amount);

        SetDate(SelectedField.Section, date);
    }

    // A day that the month doesn't have becomes its last day.
    private static DateTime ReplaceUnit(DateTime date, DateUnits unit, int amount)
    {
        var year = unit is DateUnits.Years ? amount : date.Year;
        var month = unit is DateUnits.Months ? amount : date.Month;
        var day = unit is DateUnits.Days ? amount : date.Day;
        var hour = unit is DateUnits.Hours ? amount : date.Hour;
        var minute = unit is DateUnits.Minutes ? amount : date.Minute;

        return new DateTime(year, month, Math.Min(day, DateTime.DaysInMonth(year, month)),
            hour, minute, second: 0);
    }

    private long? GetAmount(DateField field)
    {
        if (field.Section is DateSection.Period)
        {
            return field.Unit switch
            {
                DateUnits.Years => _period.Years,
                DateUnits.Months => _period.Months,
                DateUnits.Weeks => _period.Weeks,
                DateUnits.Days => _period.Days,
                DateUnits.Hours => _period.Hours,
                _ => _period.Minutes
            };
        }

        var date = GetDate(field.Section);

        return field.Unit switch
        {
            DateUnits.Years => date?.Year,
            DateUnits.Months => date?.Month,
            DateUnits.Days => date?.Day,
            DateUnits.Hours => date?.Hour,
            _ => date?.Minute
        };
    }

    private static int ParseAmount(string text) =>
        text.Length == 0 ? 0 : int.Parse(text, CultureInfo.InvariantCulture);

    private void UpdateDates()
    {
        if (_fixedEndDate is { } fixedEndDate)
        {
            _period = DateCalculator.GetPeriod(_startDate, fixedEndDate, VisibleUnits);
            // The period doesn't reach it when the smaller units are hidden.
            _endDate = fixedEndDate;
        }
        else
        {
            _endDate = DateCalculator.Add(_startDate, _period) is DateTime endDate ? endDate : null;
        }

        OnPropertyChanged(nameof(HasEndDate));
        OnPropertyChanged(nameof(PeriodOperationText));
        OnPropertyChanged(nameof(EndTitle));
        NotifyFields();
    }

    private void NotifyFields()
    {
        OnPropertyChanged(nameof(SelectedField));
        OnPropertyChanged(nameof(IsStartSelected));
        OnPropertyChanged(nameof(IsEndSelected));
        OnPropertyChanged(nameof(IsPeriodSelected));
        OnPropertyChanged(nameof(StartTexts));
        OnPropertyChanged(nameof(EndTexts));
        OnPropertyChanged(nameof(PeriodYearsText));
        OnPropertyChanged(nameof(PeriodMonthsText));
        OnPropertyChanged(nameof(PeriodWeeksText));
        OnPropertyChanged(nameof(PeriodDaysText));
        OnPropertyChanged(nameof(PeriodHoursText));
        OnPropertyChanged(nameof(PeriodMinutesText));
    }

    private DateTexts GetDateTexts(DateSection section)
    {
        string[] texts = [.. GetFields(section).Select(GetDateText)];

        return new DateTexts(texts[0], texts[1], texts[2], texts[3], texts[4]);
    }

    private string GetDateText(DateField field)
    {
        if (field == SelectedField && _currentFieldText is not null)
        {
            return _currentFieldText.Length == 0
                ? EmptyText
                : FormatNumber(ParseAmount(_currentFieldText), GetMinDigitCount(field));
        }

        return GetAmount(field) is { } amount
            ? FormatNumber(amount, GetMinDigitCount(field))
            : EmptyText;
    }

    private static int GetMinDigitCount(DateField field) =>
        field.Unit is DateUnits.Years ? PaddedYearLength : PaddedLength;

    private string FormatAmount(long amount, string unitName) =>
        $"{FormatNumber(amount, PaddedLength)} {unitName}{(amount == 1 ? string.Empty : "s")}";

    private string FormatNumber(long number, int minDigitCount) =>
        number.ToString(DateSettings.PadWithZeros ? $"D{minDigitCount}" : "D",
            CultureInfo.InvariantCulture);
}
