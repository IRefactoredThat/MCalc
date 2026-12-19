using CalculatorApp.Pages.Date.Fields;

namespace CalculatorApp.Pages.Date.Display;

/// <summary>
/// The date and time of the start or the end, with a button that opens the picker of each.
/// </summary>
public partial class DateTimeBox
{
    public DateTimeBox()
    {
        InitializeComponent();
        UpdateFields();
    }

    public static readonly BindableProperty SectionProperty =
        BindableProperty.Create(
            nameof(Section),
            typeof(DateSection),
            typeof(DateTimeBox),
            defaultValue: DateSection.Start,
            propertyChanged: OnSectionChanged);

    public DateSection Section
    {
        get => (DateSection)GetValue(SectionProperty);
        set => SetValue(SectionProperty, value);
    }

    private static void OnSectionChanged(BindableObject bindable,
        object oldValue, object newValue) => ((DateTimeBox)bindable).UpdateFields();

    public static readonly BindableProperty TextsProperty =
        BindableProperty.Create(
            nameof(Texts),
            typeof(DateTexts),
            typeof(DateTimeBox));

    public DateTexts? Texts
    {
        get => (DateTexts?)GetValue(TextsProperty);
        set => SetValue(TextsProperty, value);
    }

    private void UpdateFields()
    {
        var isStart = Section is DateSection.Start;

        YearCell.Field = isStart ? DateField.StartYear : DateField.EndYear;
        MonthCell.Field = isStart ? DateField.StartMonth : DateField.EndMonth;
        DayCell.Field = isStart ? DateField.StartDay : DateField.EndDay;
        HourCell.Field = isStart ? DateField.StartHour : DateField.EndHour;
        MinuteCell.Field = isStart ? DateField.StartMinute : DateField.EndMinute;
    }
}
